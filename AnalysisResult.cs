namespace YMH219_FaceRecognition;

/// <summary>Bir karenin/görüntünün analiz sonucunu taşıyan basit veri nesnesi.</summary>
public sealed class AnalysisResult
{
    /// <summary>Üzerine yüz kutuları ve etiketleri çizilmiş görüntü.</summary>
    public System.Drawing.Bitmap Image { get; }

    public int FaceCount { get; }

    /// <summary>Arayüzde gösterilecek özet metin.</summary>
    public string Summary { get; }

    public AnalysisResult(System.Drawing.Bitmap image, int faceCount, string summary)
    {
        Image = image;
        FaceCount = faceCount;
        Summary = summary;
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
