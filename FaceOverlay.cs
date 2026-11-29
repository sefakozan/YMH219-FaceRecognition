using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YMH219_FaceRecognition;

/// <summary>
/// Analiz edilen görüntünün üzerine yüz çerçevelerini ve etiketleri çizer.
/// GDI+ kullanıldığı için Türkçe karakterler doğru görünür ve boyutlar görüntüye göre ölçeklenir.
/// </summary>
public static class FaceOverlay
{
    public static void Draw(Bitmap image, IReadOnlyList<FaceMatch> matches)
    {
        using Graphics g = Graphics.FromImage(image);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        float scale = Math.Max(1f, image.Width / 640f);
        using var labelFont = new Font("Segoe UI Semibold", 15f * scale, GraphicsUnit.Pixel);

        foreach (FaceMatch match in matches)
        {
            Color color = !match.Evaluated ? Theme.Teal : match.IsKnown ? Theme.Success : Theme.Warning;
            Rectangle r = match.Bounds;

            // İnce tam çerçeve + kalın köşe parantezleri
            using (var thin = new Pen(Color.FromArgb(90, color), 1.5f * scale))
            {
                g.DrawRectangle(thin, r);
            }
            DrawCorners(g, r, color, 4f * scale, Math.Min(r.Width, r.Height) * 0.22f);

            string text = !match.Evaluated ? "Yüz algılandı"
                : match.IsKnown ? $"{match.Name}  ·  %{match.Similarity:F0}"
                : $"Tanınmadı  ·  %{match.Similarity:F0}";

            SizeF size = g.MeasureString(text, labelFont);
            float padX = 10 * scale, padY = 4 * scale;
            var chip = new RectangleF(r.X, r.Y - size.Height - padY * 2 - 6 * scale,
                size.Width + padX * 2, size.Height + padY * 2);
            if (chip.Y < 0)
            {
                chip.Y = r.Bottom + 6 * scale; // üstte yer yoksa çerçevenin altına
            }

            using (var path = Theme.RoundedRect(chip, chip.Height / 2f))
            using (var fill = new SolidBrush(Color.FromArgb(235, color)))
            {
                g.FillPath(fill, path);
            }
            using var textBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            g.DrawString(text, labelFont, textBrush, chip.X + padX, chip.Y + padY);
        }
    }

    private static void DrawCorners(Graphics g, Rectangle r, Color color, float width, float length)
    {
        using var pen = new Pen(color, width) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        float l = length;
        // sol üst
        g.DrawLine(pen, r.Left, r.Top, r.Left + l, r.Top);
        g.DrawLine(pen, r.Left, r.Top, r.Left, r.Top + l);
        // sağ üst
        g.DrawLine(pen, r.Right, r.Top, r.Right - l, r.Top);
        g.DrawLine(pen, r.Right, r.Top, r.Right, r.Top + l);
        // sol alt
        g.DrawLine(pen, r.Left, r.Bottom, r.Left + l, r.Bottom);
        g.DrawLine(pen, r.Left, r.Bottom, r.Left, r.Bottom - l);
        // sağ alt
        g.DrawLine(pen, r.Right, r.Bottom, r.Right - l, r.Bottom);
        g.DrawLine(pen, r.Right, r.Bottom, r.Right, r.Bottom - l);
    }
}
