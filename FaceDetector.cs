using OpenCvSharp;
using Size = OpenCvSharp.Size;

namespace YMH219_FaceRecognition;

/// <summary>
/// Haar cascade modeli kullanarak gri tonlamalı bir görüntüde yüz bölgelerini bulur.
/// </summary>
public sealed class FaceDetector : IDisposable
{
    private readonly CascadeClassifier _cascade;

    /// <param name="cascadePath">haarcascade_frontalface_default.xml yolu.</param>
    /// <exception cref="FileNotFoundException">Model dosyası yoksa.</exception>
    public FaceDetector(string cascadePath)
    {
        if (!File.Exists(cascadePath))
        {
            throw new FileNotFoundException(
                "Yüz algılama model dosyası bulunamadı.", cascadePath);
        }

        _cascade = new CascadeClassifier(cascadePath);
        if (_cascade.Empty())
        {
            throw new InvalidOperationException(
                $"Model dosyası yüklenemedi: {cascadePath}");
        }
    }

    /// <summary>
    /// Gri tonlamalı görüntüde algılanan yüzlerin dikdörtgenlerini, büyükten küçüğe sıralı döndürür.
    /// En küçük yüz boyutu görüntünün kısa kenarına göre belirlenir; böylece yüksek çözünürlüklü
    /// fotoğraflarda kıyafet desenleri gibi küçük alanlar yanlışlıkla yüz sayılmaz.
    /// </summary>
    public Rect[] Detect(Mat grayImage)
    {
        int minSide = Math.Max(60, Math.Min(grayImage.Width, grayImage.Height) / 8);
        return _cascade.DetectMultiScale(
                grayImage,
                scaleFactor: 1.1,
                minNeighbors: 6,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new Size(minSide, minSide))
            .OrderByDescending(r => r.Width * r.Height)
            .ToArray();
    }

    public void Dispose() => _cascade.Dispose();
}
