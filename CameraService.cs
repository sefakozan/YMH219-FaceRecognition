using OpenCvSharp;

namespace YMH219_FaceRecognition;

/// <summary>
/// Kameraya erişimi (<see cref="VideoCapture"/>) sarmalayan servis.
/// </summary>
public sealed class CameraService : IDisposable
{
    private VideoCapture? _capture;

    public bool IsOpen => _capture is { IsDisposed: false } && _capture.IsOpened();

    /// <summary>Belirtilen kamera cihazını açar. Açılamazsa hata fırlatır.</summary>
    public void Open(int deviceIndex = 0)
    {
        Close();
        _capture = new VideoCapture(deviceIndex);
        if (!_capture.IsOpened())
        {
            Close();
            throw new InvalidOperationException(
                $"Kamera açılamadı (cihaz {deviceIndex}). Bir kameranın bağlı olduğundan emin olun.");
        }
    }

    /// <summary>Kameradan bir kare okur. Başarılıysa <c>true</c> döner.</summary>
    public bool Read(Mat frame) =>
        IsOpen && _capture!.Read(frame) && !frame.Empty();

    public void Close()
    {
        _capture?.Release();
        _capture?.Dispose();
        _capture = null;
    }

    public void Dispose() => Close();
}
