using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YMH219_FaceRecognition;

/// <summary>
/// Yüz algılama ve tanıma uygulamasının ana formu.
/// Solda kaynak / kayıt / model işlemleri, ortada görüntü, sağda tanıma sonucu ve kişi listesi bulunur.
///
/// KAPSAM VE GÜVENLİK SINIRI: Bu çalışma yalnızca ders kapsamında yerel ve
/// gönüllü örneklerle yapılmalıdır. Kamuya açık alanlarda izinsiz kimlik takibi,
/// gizli görüntü toplama veya kişileri uzaktan izleme amacıyla kullanılmamalıdır.
/// </summary>
public partial class MainForm : Form
{
    private const int MaxHistory = 50;

    private readonly FaceVisionService? _vision;
    private readonly bool _ready;
    private readonly string _detectedFacesPath;

    /// <summary>Son açılan fotoğraf; eşik veya gizlilik ayarı değişince yeniden analiz edilir.</summary>
    private string? _lastFile;

    /// <summary>Kamerada aynı sonucun geçmişe art arda eklenmesini önlemek için.</summary>
    private string? _lastHistoryKey;
    private DateTime _lastHistoryTime;

    public MainForm()
    {
        InitializeComponent();

        string baseDir = AppContext.BaseDirectory;
        string cascadePath = Path.Combine(baseDir, "models", "haarcascade_frontalface_default.xml");
        string datasetPath = Path.Combine(baseDir, "dataset");
        _detectedFacesPath = Path.Combine(baseDir, "detected_faces");

        try
        {
            _vision = new FaceVisionService(cascadePath, datasetPath);
            _ready = true;
            RefreshPeople();
            TrainSilently();
            SetStatus("Hazır. Fotoğraf açın veya kamerayı başlatın.", StatusKind.Info);
        }
        catch (Exception ex) when (ex is TypeInitializationException or DllNotFoundException or BadImageFormatException)
        {
            // Model dosyası değil, OpenCV'nin yerel (native) kütüphanesi yüklenemedi.
            _ready = false;
            DisableAll();
            SetStatus("OpenCV kütüphanesi yüklenemedi.", StatusKind.Error);
            MessageBox.Show(this,
                "OpenCV yerel kütüphanesi (OpenCvSharpExtern.dll) yüklenemedi.\n\n" +
                $"Ayrıntı: {(ex.InnerException ?? ex).Message}\n\n" +
                "Projenin x64 platformu için derlendiğinden ve sistemde " +
                "\"Microsoft Visual C++ Redistributable (x64)\" paketinin kurulu olduğundan emin olun.",
                "OpenCV Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            _ready = false;
            DisableAll();
            SetStatus("Model dosyası yüklenemedi.", StatusKind.Error);
            MessageBox.Show(this,
                "Yüz algılama model dosyası yüklenemedi.\n\n" +
                $"Beklenen yol: {cascadePath}\n\n" +
                $"Ayrıntı: {ex.Message}\n\n" +
                "models/haarcascade_frontalface_default.xml dosyasının proje ile " +
                "birlikte geldiğinden emin olun.",
                "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        FormClosing += (_, _) =>
        {
            camTimer.Stop();
            _vision?.Dispose();
        };
    }

    // ------------------------------------------------------------------
    // Görüntü kaynağı
    // ------------------------------------------------------------------

    private void btnCamera_Click(object? sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        if (_vision!.IsCameraOpen)
        {
            StopCamera();
            return;
        }

        try
        {
            _vision.StartCamera();
            _lastFile = null;
            camTimer.Start();
            btnCamera.Text = "Kamerayı Durdur";
            btnCamera.Icon = "";
            btnCamera.FillColor = Theme.Danger;
            SetStatus("Kamera çalışıyor…", StatusKind.Active);
        }
        catch (Exception ex)
        {
            SetStatus("Kamera başlatılamadı.", StatusKind.Error);
            MessageBox.Show(this, $"Kamera başlatılamadı:\n{ex.Message}",
                "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void StopCamera()
    {
        camTimer.Stop();
        _vision?.StopCamera();
        btnCamera.Text = "Kamerayı Başlat";
        btnCamera.Icon = "";
        btnCamera.FillColor = Theme.Teal;
        SetStatus("Kamera durduruldu.", StatusKind.Info);
    }

    private void camTimer_Tick(object? sender, EventArgs e)
    {
        try
        {
            AnalysisResult? result = _vision!.CaptureFromCamera();
            if (result is not null)
            {
                ShowResult(result, "Kamera");
            }
        }
        catch (Exception ex)
        {
            StopCamera();
            SetStatus("Kamera okuma hatası.", StatusKind.Error);
            MessageBox.Show(this, $"Kameradan görüntü alınamadı:\n{ex.Message}",
                "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnOpenImage_Click(object? sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }
        if (_vision!.IsCameraOpen)
        {
            StopCamera();
        }

        using var dialog = new OpenFileDialog
        {
            Title = "Analiz edilecek fotoğrafı seçin",
            Filter = "Görüntü dosyaları|*.png;*.jpg;*.jpeg;*.bmp|Tüm dosyalar|*.*"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            AnalyzeFile(dialog.FileName);
        }
    }

    private void AnalyzeFile(string path)
    {
        try
        {
            AnalysisResult result = _vision!.AnalyzeFile(path);
            _lastFile = path;
            ShowResult(result, Path.GetFileName(path));
            SetStatus($"Analiz edildi: {Path.GetFileName(path)}", StatusKind.Info);
        }
        catch (Exception ex)
        {
            SetStatus("Görüntü analiz edilemedi.", StatusKind.Error);
            MessageBox.Show(this, $"Görüntü işlenemedi:\n{ex.Message}",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Ekranda görünen sonucu (çerçeve ve etiketlerle) PNG olarak kaydeder.</summary>
    private void btnSnapshot_Click(object? sender, EventArgs e)
    {
        if (pictureBox.Image is null)
        {
            SetStatus("Kaydedilecek bir görüntü yok.", StatusKind.Error);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Sonucu kaydet",
            Filter = "PNG görüntüsü|*.png",
            FileName = $"facevision_{DateTime.Now:yyyyMMdd_HHmmss}.png"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            pictureBox.Image.Save(dialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
            SetStatus($"Sonuç kaydedildi: {dialog.FileName}", StatusKind.Success);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Dosya kaydedilemedi:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // ------------------------------------------------------------------
    // Kişi kaydı ve model
    // ------------------------------------------------------------------

    private void btnAddSample_Click(object? sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        try
        {
            string name = txtPerson.Text.Trim();
            int saved = _vision!.AddCurrentFaceToDataset(name);
            RefreshPeople();
            SetStatus($"\"{name}\" için {saved} örnek eklendi (orijinal + aynalanmış). Ardından modeli eğitin.",
                StatusKind.Success);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, StatusKind.Error);
            MessageBox.Show(this, ex.Message, "Örnek eklenemedi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnTrain_Click(object? sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            TrainResult result = _vision!.TrainFromDataset();
            UpdateModelState(result);
            SetStatus($"Model eğitildi: {result.PersonCount} kişi, {result.SampleCount} örnek.", StatusKind.Success);
            ReanalyzeLastFile();
        }
        catch (Exception ex)
        {
            SetStatus("Eğitim başarısız.", StatusKind.Error);
            MessageBox.Show(this, ex.Message, "Eğitim Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>Uygulama açılırken veri kümesinde örnek varsa modeli sessizce eğitir.</summary>
    private void TrainSilently()
    {
        if (_vision!.GetPeople().All(p => p.SampleCount == 0))
        {
            return;
        }
        try
        {
            UpdateModelState(_vision.TrainFromDataset());
        }
        catch
        {
            // Açılışta eğitilemezse kullanıcı "Modeli Eğit" ile tekrar deneyebilir.
        }
    }

    private void UpdateModelState(TrainResult result)
    {
        lblModelState.ForeColor = Theme.Success;
        lblModelState.Text = $"● Model hazır\n{result.PersonCount} kişi · {result.SampleCount} örnek";
    }

    private void btnDeletePerson_Click(object? sender, EventArgs e)
    {
        if (lvPeople.SelectedItems.Count == 0)
        {
            SetStatus("Silmek için listeden bir kişi seçin.", StatusKind.Error);
            return;
        }

        string name = lvPeople.SelectedItems[0].Text;
        DialogResult answer = MessageBox.Show(this,
            $"\"{name}\" ve tüm örnekleri silinsin mi?", "Kişiyi Sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _vision!.DeletePerson(name);
            RefreshPeople();
            SetStatus($"\"{name}\" silindi. Değişikliğin tanımaya yansıması için modeli yeniden eğitin.",
                StatusKind.Info);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnOpenFolder_Click(object? sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{_vision!.DatasetPath}\"") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            SetStatus($"Klasör açılamadı: {ex.Message}", StatusKind.Error);
        }
    }

    private void RefreshPeople()
    {
        lvPeople.BeginUpdate();
        lvPeople.Items.Clear();
        foreach ((string name, int count) in _vision!.GetPeople())
        {
            var item = new ListViewItem(name);
            item.SubItems.Add(count.ToString());
            lvPeople.Items.Add(item);
        }
        lvPeople.EndUpdate();
    }

    // ------------------------------------------------------------------
    // Ayarlar
    // ------------------------------------------------------------------

    private void trackThreshold_Scroll(object? sender, EventArgs e)
    {
        lblThreshold.Text = $"Tanıma eşiği: %{trackThreshold.Value}";
        if (_vision != null)
        {
            _vision.MinSimilarity = trackThreshold.Value;
            ReanalyzeLastFile();
        }
    }

    private void chkBlur_CheckedChanged(object? sender, EventArgs e)
    {
        if (_vision != null)
        {
            _vision.BlurUnknown = chkBlur.Checked;
            ReanalyzeLastFile();
        }
    }

    private void ReanalyzeLastFile()
    {
        if (_lastFile != null && !_vision!.IsCameraOpen && File.Exists(_lastFile))
        {
            AnalyzeFile(_lastFile);
        }
    }

    // ------------------------------------------------------------------
    // Algılanan yüzleri kaydetme (isteğe bağlı geliştirme)
    // ------------------------------------------------------------------

    private void btnSaveFaces_Click(object? sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        try
        {
            int count = _vision!.SaveDetectedFaces(_detectedFacesPath);
            SetStatus($"{count} yüz kaydedildi: {_detectedFacesPath}", StatusKind.Success);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, StatusKind.Error);
        }
    }

    // ------------------------------------------------------------------
    // Sonuçların gösterimi
    // ------------------------------------------------------------------

    private void ShowResult(AnalysisResult result, string source)
    {
        FaceOverlay.Draw(result.Image, result.Matches);

        Image? old = pictureBox.Image;
        pictureBox.Image = result.Image;
        old?.Dispose();

        lblFaceCount.Text = $"Yüz: {result.FaceCount}   ·   {(_vision!.IsTrained ? "Model hazır" : "Model yok")}";
        UpdateGauge(result.Primary);
        AddHistory(result, source);
    }

    private void UpdateGauge(FaceMatch? match)
    {
        if (match is null)
        {
            gauge.SetResult(null, "Yüz bulunamadı", "Görüntüde algılanan bir yüz yok.", Theme.Muted);
        }
        else if (!match.Evaluated)
        {
            gauge.SetResult(null, "Yüz algılandı", "Tanıma için kişi ekleyip modeli eğitin.", Theme.Teal);
        }
        else if (match.IsKnown)
        {
            gauge.SetResult(match.Similarity, match.Name!,
                $"LBPH uzaklığı: {match.Distance:F1} (küçük değer = daha iyi)", Theme.ForSimilarity(match.Similarity));
        }
        else
        {
            gauge.SetResult(match.Similarity, "Tanınmadı",
                $"En yakın eşleşme eşiğin altında (eşik %{trackThreshold.Value}).", Theme.Danger);
        }
    }

    private void AddHistory(AnalysisResult result, string source)
    {
        foreach (FaceMatch match in result.Matches.Where(m => m.Evaluated))
        {
            string person = match.IsKnown ? match.Name! : "Tanınmadı";
            string key = $"{source}|{person}";

            // Kamerada aynı kişi her karede tekrar eklenmesin.
            if (key == _lastHistoryKey && (DateTime.Now - _lastHistoryTime).TotalSeconds < 3)
            {
                continue;
            }
            _lastHistoryKey = key;
            _lastHistoryTime = DateTime.Now;

            var item = new ListViewItem(DateTime.Now.ToString("HH:mm:ss"));
            item.SubItems.Add(person);
            var similarity = item.SubItems.Add($"%{match.Similarity:F0}");
            similarity.ForeColor = match.IsKnown ? Theme.ForSimilarity(match.Similarity) : Theme.Danger;
            item.SubItems.Add(source);
            item.UseItemStyleForSubItems = false;
            lvHistory.Items.Insert(0, item);
        }

        while (lvHistory.Items.Count > MaxHistory)
        {
            lvHistory.Items.RemoveAt(lvHistory.Items.Count - 1);
        }
    }

    /// <summary>Görüntü yokken ortada yönlendirici bir boş durum gösterilir.</summary>
    private void pictureBox_Paint(object? sender, PaintEventArgs e)
    {
        if (pictureBox.Image != null)
        {
            return;
        }

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var area = pictureBox.ClientRectangle;

        using (var dash = new Pen(Theme.Border, 2) { DashStyle = DashStyle.Dash })
        using (var path = Theme.RoundedRect(new RectangleF(24, 24, area.Width - 48, area.Height - 48), 16))
        {
            g.DrawPath(dash, path);
        }
        using (var icon = new Font(Theme.IconFont, 40f))
        using (var iconBrush = new SolidBrush(Theme.Border))
        {
            g.DrawString("", icon, iconBrush, new RectangleF(0, area.Height / 2f - 90, area.Width, 80), center);
        }
        using (var title = new Font("Segoe UI Semibold", 13f))
        using (var titleBrush = new SolidBrush(Theme.Text))
        {
            g.DrawString("Görüntü bekleniyor", title, titleBrush, new RectangleF(0, area.Height / 2f, area.Width, 30), center);
        }
        using (var hint = new Font("Segoe UI", 9.5f))
        using (var hintBrush = new SolidBrush(Theme.Muted))
        {
            g.DrawString("Soldan bir fotoğraf açın veya kamerayı başlatın.", hint, hintBrush,
                new RectangleF(0, area.Height / 2f + 30, area.Width, 24), center);
        }
    }

    // ------------------------------------------------------------------
    // Yardımcılar
    // ------------------------------------------------------------------

    private enum StatusKind { Info, Active, Success, Error }

    private void SetStatus(string text, StatusKind kind)
    {
        lblStatus.Text = "●  " + text;
        lblStatus.ForeColor = kind switch
        {
            StatusKind.Active => Theme.Teal,
            StatusKind.Success => Theme.Success,
            StatusKind.Error => Theme.Danger,
            _ => Theme.Muted,
        };
    }

    private void DisableAll()
    {
        btnCamera.Enabled = false;
        btnOpenImage.Enabled = false;
        btnSnapshot.Enabled = false;
        btnAddSample.Enabled = false;
        btnTrain.Enabled = false;
        btnSaveFaces.Enabled = false;
        btnDeletePerson.Enabled = false;
        btnOpenFolder.Enabled = false;
    }
}
