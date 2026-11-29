using System.Drawing;

namespace YMH219_FaceRecognition;

/// <summary>
/// Görüntüde bulunan tek bir yüzün sonucu: konumu, tanınan kişi ve benzerlik oranı.
/// </summary>
/// <param name="Bounds">Yüzün görüntüdeki konumu.</param>
/// <param name="Name">Tanınan kişinin adı; tanınmadıysa <c>null</c>.</param>
/// <param name="Similarity">0–100 arası benzerlik yüzdesi (LBPH uzaklığından hesaplanır).</param>
/// <param name="Distance">LBPH uzaklık değeri; küçük değer daha iyi eşleşme demektir.</param>
/// <param name="Evaluated">Model eğitilmiş ve yüz tanıma yapılmışsa <c>true</c>.</param>
public sealed record FaceMatch(Rectangle Bounds, string? Name, double Similarity, double Distance, bool Evaluated)
{
    public bool IsKnown => Name != null;

    /// <summary>Model eğitilmemişken yalnızca algılanan yüz.</summary>
    public static FaceMatch DetectedOnly(Rectangle bounds) => new(bounds, null, 0, 0, false);
}
