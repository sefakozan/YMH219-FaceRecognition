using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FaceRecognition;

/// <summary>
/// Yüz algılama ve tanıma uygulamasının ana formu.
///
/// KAPSAM VE GÜVENLİK SINIRI: Bu çalışma yalnızca ders kapsamında yerel ve
/// gönüllü örneklerle yapılmalıdır. Kamuya açık alanlarda izinsiz kimlik takibi,
/// gizli görüntü toplama veya kişileri uzaktan izleme amacıyla kullanılmamalıdır.
/// </summary>
public partial class MainForm : Form
{
    private readonly FaceVisionService? _vision;
    private readonly bool _ready;
    private readonly string _detectedFacesPath;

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
            SetStatus($"Hazır. Veri kümesi: {_vision.DatasetPath}", StatusKind.Info);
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

    // --- Kamera ---

    private void btnStartCam_Click(object sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        try
        {
            _vision!.StartCamera();
            camTimer.Start();
            btnStartCam.Enabled = false;
            btnStopCam.Enabled = true;
            SetStatus("Kamera çalışıyor...", StatusKind.Active);
        }
        catch (Exception ex)
        {
            SetStatus("Kamera başlatılamadı.", StatusKind.Error);
            MessageBox.Show(this,
                $"Kamera başlatılamadı:\n{ex.Message}",
                "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnStopCam_Click(object sender, EventArgs e) => StopCamera();

    private void StopCamera()
    {
        camTimer.Stop();
        _vision?.StopCamera();
        btnStartCam.Enabled = _ready;
        btnStopCam.Enabled = false;
        SetStatus("Kamera durduruldu.", StatusKind.Info);
    }

    private void camTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            AnalysisResult? result = _vision!.CaptureFromCamera();
            if (result is not null)
            {
                ShowResult(result);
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

    // --- Dosyadan görüntü ---

    private void btnSelectImage_Click(object sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        StopCamera();

        using var dialog = new OpenFileDialog
        {
            Filter = "Görüntü dosyaları|*.png;*.jpg;*.jpeg;*.bmp|Tüm dosyalar|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            AnalysisResult result = _vision!.AnalyzeFile(dialog.FileName);
            ShowResult(result);
            SetStatus($"Görüntü analiz edildi: {Path.GetFileName(dialog.FileName)}", StatusKind.Info);
        }
        catch (Exception ex)
        {
            SetStatus("Görüntü analiz edilemedi.", StatusKind.Error);
            MessageBox.Show(this, $"Görüntü işlenemedi:\n{ex.Message}",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // --- Veri kümesi / eğitim ---

    private void btnAddSample_Click(object sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        try
        {
            string file = _vision!.AddCurrentFaceToDataset(txtPerson.Text);
            SetStatus("Örnek eklendi. Tanıma için 'Modeli Eğit'e basın.", StatusKind.Info);
            MessageBox.Show(this,
                $"Yüz örneği kaydedildi:\n{file}\n\n" +
                "En az iki kişi için birkaç örnek ekledikten sonra modeli eğitin.",
                "Örnek Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnTrain_Click(object sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        try
        {
            TrainResult result = _vision!.TrainFromDataset();
            SetStatus($"Model eğitildi: {result.PersonCount} kişi, {result.SampleCount} örnek.", StatusKind.Active);
            MessageBox.Show(this,
                $"Model başarıyla eğitildi.\n\n" +
                $"Kişi sayısı : {result.PersonCount}\n" +
                $"Örnek sayısı: {result.SampleCount}\n" +
                $"Kişiler     : {result.PersonNames}",
                "Eğitim Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SetStatus("Eğitim başarısız.", StatusKind.Error);
            MessageBox.Show(this, ex.Message, "Eğitim Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // --- Algılanan yüzleri kaydetme (isteğe bağlı geliştirme) ---

    private void btnSaveFaces_Click(object sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        try
        {
            int count = _vision!.SaveDetectedFaces(_detectedFacesPath);
            SetStatus($"{count} yüz kaydedildi: {_detectedFacesPath}", StatusKind.Info);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // --- Yardımcılar ---

    private void ShowResult(AnalysisResult result)
    {
        Image? old = pictureBox.Image;
        pictureBox.Image = result.Image;
        old?.Dispose();

        lblResult.Text = result.Summary;
    }

    private enum StatusKind { Info, Active, Error }

    private void SetStatus(string text, StatusKind kind)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = Color.White;
        lblStatus.BackColor = kind switch
        {
            StatusKind.Active => Color.FromArgb(21, 101, 192),
            StatusKind.Error => Color.FromArgb(198, 40, 40),
            _ => Color.FromArgb(69, 90, 100),
        };
    }

    private void DisableAll()
    {
        btnStartCam.Enabled = false;
        btnStopCam.Enabled = false;
        btnSelectImage.Enabled = false;
        btnAddSample.Enabled = false;
        btnTrain.Enabled = false;
        btnSaveFaces.Enabled = false;
    }
}
