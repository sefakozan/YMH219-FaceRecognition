using System.Text;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using Point = OpenCvSharp.Point;
using Rect = OpenCvSharp.Rect;

namespace YMH219_FaceRecognition;

/// <summary>
/// Kamera, yüz algılama, tanıma ve veri kümesi işlemlerini tek bir arayüz
/// (facade) arkasında toplar. Arayüz katmanı yalnızca bu sınıfla ve
/// <see cref="AnalysisResult"/> gibi sade nesnelerle çalışır; böylece OpenCvSharp
/// tipleri (Mat, Rect, Point) forma sızmaz.
/// </summary>
public sealed class FaceVisionService : IDisposable
{
    private const double ConfidenceThreshold = 80.0; // LBPH: düşük = daha iyi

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

    /// <summary>
    /// OpenCV'nin yerleşik (Hershey) yazı tipi Türkçe karakterleri çizemez ("?" görünür);
    /// görüntü üzerine yazılan metinde bu karakterler Latin karşılıklarına çevrilir.
    /// </summary>
    private static string ToAscii(string text)
    {
        const string from = "çğıöşüÇĞİÖŞÜ";
        const string to = "cgiosuCGIOSU";
        var chars = text.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            int index = from.IndexOf(chars[i]);
            if (index >= 0)
            {
                chars[i] = to[index];
            }
        }
        return new string(chars);
    }

    private AnalysisResult Analyze(Mat bgr)
    {
        using var gray = new Mat();
        Cv2.CvtColor(bgr, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);

        Rect[] faces = _detector.Detect(gray);

        var summary = new StringBuilder();
        summary.AppendLine($"Algılanan yüz sayısı: {faces.Length}");
        summary.AppendLine(IsTrained ? "Model: eğitildi" : "Model: eğitilmedi");
        summary.AppendLine(new string('-', 28));

        foreach (Rect r in faces)
        {
            Cv2.Rectangle(bgr, r, new Scalar(0, 255, 0), 2);

            string caption = "Yüz";
            if (IsTrained)
            {
                using Mat face = PrepareFace(gray, r);
                (int label, double confidence) = _recognizer.Predict(face);
                string name = confidence <= ConfidenceThreshold ? _dataset.GetName(label) : "Bilinmiyor";
                caption = $"{name} ({confidence:F0})";
                summary.AppendLine($"{name}  ·  güven: {confidence:F1}");
            }

            // Yazı boyutu görüntü genişliğine göre ölçeklenir; büyük fotoğraflarda da okunur kalır.
            double scale = Math.Max(0.6, bgr.Width / 900.0);
            int thickness = Math.Max(2, (int)Math.Round(scale * 2));
            int textY = Math.Max(r.Y - 10, (int)(24 * scale));
            Cv2.PutText(bgr, ToAscii(caption), new Point(r.X, textY),
                HersheyFonts.HersheySimplex, scale, new Scalar(0, 255, 255), thickness);
        }

        // Örnek ekleme için son kareyi sakla.
        _lastGray?.Dispose();
        _lastGray = gray.Clone();
        _lastFaces = faces;

        System.Drawing.Bitmap bmp = BitmapConverter.ToBitmap(bgr);
        return new AnalysisResult(bmp, faces.Length, summary.ToString().TrimEnd());
    }

    /// <summary>
    /// En son algılanan yüzü, belirtilen kişi için veri kümesine örnek olarak kaydeder.
    /// </summary>
    public string AddCurrentFaceToDataset(string personName)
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
        string file = System.IO.Path.Combine(folder, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
        Cv2.ImWrite(file, face);
        return file;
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
