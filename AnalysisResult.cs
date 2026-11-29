namespace YMH219_FaceRecognition;

/// <summary>Bir karenin/görüntünün analiz sonucunu taşıyan basit veri nesnesi.</summary>
public sealed class AnalysisResult
{
    /// <summary>Analiz edilen görüntü (tanınmayan yüzler istenirse bulanıklaştırılmış).</summary>
    public System.Drawing.Bitmap Image { get; }

    /// <summary>Algılanan yüzler, büyükten küçüğe sıralı.</summary>
    public IReadOnlyList<FaceMatch> Matches { get; }

    public int FaceCount => Matches.Count;

    /// <summary>En büyük (kameraya en yakın) yüz; yüz yoksa <c>null</c>.</summary>
    public FaceMatch? Primary => Matches.Count > 0 ? Matches[0] : null;

    public AnalysisResult(System.Drawing.Bitmap image, IReadOnlyList<FaceMatch> matches)
    {
        Image = image;
        Matches = matches;
    }
}

/// <summary>Eğitim işleminin sonucu.</summary>
public sealed class TrainResult
{
    public int SampleCount { get; }
    public int PersonCount { get; }
    public string PersonNames { get; }

    public TrainResult(int sampleCount, int personCount, string personNames)
    {
        SampleCount = sampleCount;
        PersonCount = personCount;
        PersonNames = personNames;
    }
}
