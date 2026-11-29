namespace YMH219_FaceRecognition;

/// <summary>
/// Yerel yüz veri kümesini yönetir. Beklenen klasör yapısı:
/// <code>
/// dataset/
///   Ali/     img1.png, img2.png ...
///   Veli/    img1.png ...
/// </code>
/// Her alt klasör bir kişiyi (etiketi) temsil eder.
/// </summary>
public sealed class FaceDataset
{
    private static readonly string[] ImageExtensions = { ".png", ".jpg", ".jpeg", ".bmp" };

    private readonly Dictionary<int, string> _labelNames = new();

    public string RootPath { get; }

    public FaceDataset(string rootPath)
    {
        RootPath = rootPath;
        Directory.CreateDirectory(rootPath);
    }

    public IReadOnlyDictionary<int, string> LabelNames => _labelNames;

    /// <summary>Etiket numarasına karşılık gelen kişi adını döndürür.</summary>
    public string GetName(int label) =>
        label >= 0 && _labelNames.TryGetValue(label, out string? name) ? name : "Bilinmiyor";

    /// <summary>
    /// Veri kümesindeki tüm örnekleri (etiket, dosya yolu) olarak numaralandırır
    /// ve etiket→isim eşlemesini günceller.
    /// </summary>
    public List<(int Label, string Path)> Enumerate()
    {
        _labelNames.Clear();
        var entries = new List<(int, string)>();
        int nextLabel = 0;

        foreach (string dir in Directory.GetDirectories(RootPath).OrderBy(d => d))
        {
            string personName = System.IO.Path.GetFileName(dir);
            List<string> images = Directory.GetFiles(dir).Where(IsImage).ToList();
            if (images.Count == 0)
            {
                continue;
            }

            _labelNames[nextLabel] = personName;
            foreach (string image in images)
            {
                entries.Add((nextLabel, image));
            }
            nextLabel++;
        }

        return entries;
    }

    /// <summary>Veri kümesindeki kişileri ve her birinin örnek sayısını ada göre sıralı döndürür.</summary>
    public IReadOnlyList<(string Name, int SampleCount)> GetPeople()
    {
        return Directory.GetDirectories(RootPath)
            .Select(dir => (Name: System.IO.Path.GetFileName(dir),
                            SampleCount: Directory.GetFiles(dir).Count(IsImage)))
            .OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    /// <summary>Kişinin klasörünü ve içindeki tüm örnekleri siler.</summary>
    public void DeletePerson(string personName)
    {
        string path = System.IO.Path.Combine(RootPath, SanitizeName(personName));
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }

    /// <summary>Belirtilen kişi için klasörü oluşturur ve yolunu döndürür.</summary>
    public string EnsurePersonFolder(string personName)
    {
        string safe = SanitizeName(personName);
        string path = System.IO.Path.Combine(RootPath, safe);
        Directory.CreateDirectory(path);
        return path;
    }

    private static bool IsImage(string file) =>
        ImageExtensions.Contains(System.IO.Path.GetExtension(file).ToLowerInvariant());

    private static string SanitizeName(string name)
    {
        foreach (char c in System.IO.Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }
        return name.Trim();
    }
}
