using OpenCvSharp;
using OpenCvSharp.Face;
using Size = OpenCvSharp.Size;

namespace YMH219_FaceRecognition;

/// <summary>
/// LBPH (Local Binary Patterns Histograms) tabanlı yüz tanıyıcıyı sarmalar.
/// LBPH'de düşük güven (confidence) değeri daha iyi eşleşme anlamına gelir.
/// </summary>
public sealed class FaceRecognizerService : IDisposable
{
    private readonly LBPHFaceRecognizer _recognizer = LBPHFaceRecognizer.Create();

    /// <summary>Tanıyıcı için kullanılan standart yüz boyutu.</summary>
    public static Size FaceSize { get; } = new(200, 200);

    public bool IsTrained { get; private set; }

    /// <summary>Verilen yüz örnekleri ve etiketleriyle modeli eğitir.</summary>
    public void Train(IReadOnlyList<Mat> faces, IReadOnlyList<int> labels)
    {
        if (faces.Count == 0 || faces.Count != labels.Count)
        {
            throw new InvalidOperationException("Eğitim için geçerli örnek bulunamadı.");
        }

        _recognizer.Train(faces, labels);
        IsTrained = true;
    }

    /// <summary>
    /// Bir yüzü tahmin eder. Model eğitilmemişse (-1, 0) döner.
    /// </summary>
    public (int Label, double Confidence) Predict(Mat face)
    {
        if (!IsTrained)
        {
            return (-1, 0);
        }

        _recognizer.Predict(face, out int label, out double confidence);
        return (label, confidence);
    }

    public void Dispose() => _recognizer.Dispose();
}
