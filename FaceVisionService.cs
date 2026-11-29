using OpenCvSharp;
using OpenCvSharp.Extensions;
using Rect = OpenCvSharp.Rect;

namespace YMH219_FaceRecognition;

/// <summary>
/// Kamera, yüz algılama, tanıma ve veri kümesi işlemlerini tek bir arayüz
/// (facade) arkasında toplar. Arayüz katmanı yalnızca bu sınıfla ve
/// <see cref="AnalysisResult"/> gibi sade nesnelerle çalışır; böylece OpenCvSharp
/// tipleri (Mat, Rect) forma sızmaz.
/// </summary>
public sealed class FaceVisionService : IDisposable
{
    private readonly CameraService _camera = new();
    private readonly FaceDetector _detector;
    private readonly FaceRecognizerService _recognizer = new();
    private readonly FaceDataset _dataset;

    // "Yüzü örnek olarak ekle" için son analiz edilen kare.
    private Mat? _lastGray;
    private Rect[] _lastFaces = Array.Empty<Rect>();

    public bool IsCameraOpen => _camera.IsOpen;
    public bool IsTrained => _recognizer.IsTrained;
    public string DatasetPath => _dataset.RootPath;

    /// <summary>Bir yüzün tanınmış sayılması için gereken en düşük benzerlik yüzdesi.</summary>
    public double MinSimilarity { get; set; } = 50;

    /// <summary>Açıksa tanınmayan yüzler gizlilik için bulanıklaştırılır.</summary>
    public bool BlurUnknown { get; set; }

    /// <summary>Veri kümesindeki kişiler ve örnek sayıları.</summary>
    public IReadOnlyList<(string Name, int SampleCount)> GetPeople() => _dataset.GetPeople();

    public void DeletePerson(string name) => _dataset.DeletePerson(name);

    /// <summary>
    /// LBPH uzaklığını 0–100 arası benzerlik yüzdesine çevirir.
    /// Uzaklık 0 iken %100; uzaklık arttıkça üstel olarak azalır (ör. 40 → ~%72, 80 → ~%51).
    /// </summary>
    public static double ToSimilarity(double distance) => Math.Clamp(100.0 * Math.Exp(-distance / 120.0), 0, 100);

    /// <exception cref="FileNotFoundException">Model dosyası yoksa.</exception>
    public FaceVisionService(string cascadePath, string datasetRoot)
    {
        _detector = new FaceDetector(cascadePath);
        _dataset = new FaceDataset(datasetRoot);
    }

    public void StartCamera(int deviceIndex = 0) => _camera.Open(deviceIndex);

    public void StopCamera() => _camera.Close();

    /// <summary>Kameradan bir kare alır ve analiz eder. Kare yoksa <c>null</c> döner.</summary>
    public AnalysisResult? CaptureFromCamera()
    {
        using var frame = new Mat();
        return _camera.Read(frame) ? Analyze(frame) : null;
    }

    /// <summary>Dosyadan seçilen bir görüntüyü analiz eder.</summary>
    public AnalysisResult AnalyzeFile(string path)
    {
        using Mat frame = Cv2.ImRead(path, ImreadModes.Color);
        if (frame.Empty())
        {
            throw new InvalidOperationException($"Görüntü okunamadı: {path}");
        }
        return Analyze(frame);
    }

    private AnalysisResult Analyze(Mat bgr)
    {
        using var gray = new Mat();
        Cv2.CvtColor(bgr, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);

        Rect[] faces = _detector.Detect(gray);
        var matches = new List<FaceMatch>(faces.Length);

        foreach (Rect r in faces)
        {
            var bounds = new System.Drawing.Rectangle(r.X, r.Y, r.Width, r.Height);
            if (!IsTrained)
            {
                matches.Add(FaceMatch.DetectedOnly(bounds));
                continue;
            }

            using Mat face = PrepareFace(gray, r);
            (int label, double distance) = _recognizer.Predict(face);
            double similarity = ToSimilarity(distance);
            string? name = similarity >= MinSimilarity ? _dataset.GetName(label) : null;
            matches.Add(new FaceMatch(bounds, name, similarity, distance, Evaluated: true));

            if (name == null && BlurUnknown)
            {
                // Gizlilik: tanınmayan yüz bölgesi güçlü Gauss bulanıklığıyla örtülür.
                using var roi = new Mat(bgr, r);
                Cv2.GaussianBlur(roi, roi, new OpenCvSharp.Size(0, 0), Math.Max(8, r.Width / 6.0));
            }
        }

        // Örnek ekleme için son kareyi sakla.
        _lastGray?.Dispose();
        _lastGray = gray.Clone();
        _lastFaces = faces;

        return new AnalysisResult(BitmapConverter.ToBitmap(bgr), matches);
    }

    /// <summary>
    /// En son algılanan yüzü, belirtilen kişi için veri kümesine örnek olarak kaydeder.
    /// </summary>
    /// <remarks>
    /// Az sayıda fotoğrafla daha iyi tanıma için yüzün yatay aynalanmış kopyası da
    /// ikinci bir örnek olarak kaydedilir (basit veri çoğaltma).
    /// </remarks>
    /// <returns>Kaydedilen örnek sayısı.</returns>
    public int AddCurrentFaceToDataset(string personName)
    {
        if (string.IsNullOrWhiteSpace(personName))
        {
            throw new ArgumentException("Kişi adı boş olamaz.");
        }
        if (_lastGray is null || _lastFaces.Length == 0)
        {
            throw new InvalidOperationException("Önce bir görüntüde yüz algılanmalıdır.");
        }

        string folder = _dataset.EnsurePersonFolder(personName);
        // Yüzler büyükten küçüğe sıralıdır; örnek olarak en büyük (en yakın) yüz alınır.
        using Mat face = PrepareFace(_lastGray, _lastFaces[0]);
        using var mirrored = new Mat();
        Cv2.Flip(face, mirrored, FlipMode.Y);

        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        Cv2.ImWrite(System.IO.Path.Combine(folder, $"{stamp}.png"), face);
        Cv2.ImWrite(System.IO.Path.Combine(folder, $"{stamp}_ayna.png"), mirrored);
        return 2;
    }

    /// <summary>
    /// Son analiz edilen karedeki algılanan tüm yüzleri ayrı dosyalar olarak
    /// belirtilen klasöre kaydeder (isteğe bağlı geliştirme).
    /// </summary>
    /// <returns>Kaydedilen yüz sayısı.</returns>
    public int SaveDetectedFaces(string folder)
    {
        if (_lastGray is null || _lastFaces.Length == 0)
        {
            throw new InvalidOperationException("Kaydedilecek algılanmış bir yüz bulunmuyor.");
        }

        Directory.CreateDirectory(folder);
        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        for (int i = 0; i < _lastFaces.Length; i++)
        {
            using Mat face = PrepareFace(_lastGray, _lastFaces[i]);
            string file = System.IO.Path.Combine(folder, $"yuz_{stamp}_{i + 1}.png");
            Cv2.ImWrite(file, face);
        }
        return _lastFaces.Length;
    }

    /// <summary>Veri kümesindeki örneklerle modeli eğitir.</summary>
    public TrainResult TrainFromDataset()
    {
        List<(int Label, string Path)> entries = _dataset.Enumerate();
        if (entries.Count == 0)
        {
            throw new InvalidOperationException(
                $"Veri kümesinde örnek bulunamadı.\nKlasör: {_dataset.RootPath}\n" +
                "En az iki kişi için alt klasör ve örnek görüntü ekleyin.");
        }

        var faces = new List<Mat>();
        var labels = new List<int>();
        try
        {
            foreach ((int label, string path) in entries)
            {
                using Mat img = Cv2.ImRead(path, ImreadModes.Grayscale);
                if (img.Empty())
                {
                    continue;
                }

                // Uygulamanın kaydettiği örnekler zaten kırpılmış ve histogramı eşitlenmiş yüzlerdir;
                // tanımadaki yüzle birebir aynı işlemden geçtikleri için olduğu gibi kullanılır.
                if (img.Width == FaceRecognizerService.FaceSize.Width &&
                    img.Height == FaceRecognizerService.FaceSize.Height)
                {
                    faces.Add(img.Clone());
                    labels.Add(label);
                    continue;
                }

                Cv2.EqualizeHist(img, img);
                Rect[] detected = _detector.Detect(img);
                Mat prepared;
                if (detected.Length > 0)
                {
                    prepared = PrepareFace(img, detected[0]);
                }
                else
                {
                    // Yüz bulunamazsa görüntünün tamamı ölçeklenerek kullanılır
                    // (önceden kırpılmış örnekler için).
                    prepared = new Mat();
                    Cv2.Resize(img, prepared, FaceRecognizerService.FaceSize);
                }
                faces.Add(prepared);
                labels.Add(label);
            }

            if (faces.Count == 0)
            {
                throw new InvalidOperationException("Geçerli yüz örneği okunamadı.");
            }

            _recognizer.Train(faces, labels);
            return new TrainResult(
                faces.Count,
                _dataset.LabelNames.Count,
                string.Join(", ", _dataset.LabelNames.Values));
        }
        finally
        {
            foreach (Mat f in faces)
            {
                f.Dispose();
            }
        }
    }

    private static Mat PrepareFace(Mat gray, Rect region)
    {
        using var roi = new Mat(gray, region);
        var output = new Mat();
        Cv2.Resize(roi, output, FaceRecognizerService.FaceSize);
        return output;
    }

    public void Dispose()
    {
        _lastGray?.Dispose();
        _camera.Dispose();
        _detector.Dispose();
        _recognizer.Dispose();
    }
}
