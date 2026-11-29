using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_FaceRecognition;

/// <summary>Uygulamanın koyu tema renk paleti.</summary>
internal static class Theme
{
    public static readonly Color Background = Color.FromArgb(14, 16, 22);
    public static readonly Color Sidebar = Color.FromArgb(21, 24, 33);
    public static readonly Color Surface = Color.FromArgb(27, 31, 42);
    public static readonly Color SurfaceAlt = Color.FromArgb(36, 41, 55);
    public static readonly Color Border = Color.FromArgb(48, 54, 71);
    public static readonly Color Text = Color.FromArgb(232, 236, 245);
    public static readonly Color Muted = Color.FromArgb(139, 148, 170);

    public static readonly Color Teal = Color.FromArgb(20, 184, 166);
    public static readonly Color Indigo = Color.FromArgb(99, 102, 241);
    public static readonly Color Violet = Color.FromArgb(139, 92, 246);
    public static readonly Color Success = Color.FromArgb(52, 211, 153);
    public static readonly Color Warning = Color.FromArgb(251, 191, 36);
    public static readonly Color Danger = Color.FromArgb(244, 63, 94);

    /// <summary>Windows'un simge yazı tipi (Windows 10/11'de yüklü gelir).</summary>
    public const string IconFont = "Segoe MDL2 Assets";

    public static GraphicsPath RoundedRect(RectangleF r, float radius)
    {
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Color Lighten(Color c, float amount) => Color.FromArgb(c.A,
        (int)(c.R + (255 - c.R) * amount), (int)(c.G + (255 - c.G) * amount), (int)(c.B + (255 - c.B) * amount));

    /// <summary>Benzerlik yüzdesine göre renk: yüksek yeşil, orta sarı, düşük kırmızı.</summary>
    public static Color ForSimilarity(double value) =>
        value >= 70 ? Success : value >= 50 ? Warning : Danger;
}

/// <summary>Yuvarlatılmış köşeli, simgeli, üzerine gelince parlayan düz buton.</summary>
public class ModernButton : Button
{
    private bool _hover;
    private bool _pressed;
    private Color _fill = Theme.SurfaceAlt;

    public ModernButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        ForeColor = Theme.Text;
        Font = new Font("Segoe UI Semibold", 10f);
        Cursor = Cursors.Hand;
        Height = 40;
    }

    /// <summary>Butonun dolgu rengi.</summary>
    public Color FillColor
    {
        get => _fill;
        set { _fill = value; Invalidate(); }
    }

    /// <summary>Segoe MDL2 Assets simge karakteri (ör. "" kamera).</summary>
    public string Icon { get; set; } = string.Empty;

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? Theme.Background);

        Color fill = !Enabled ? Color.FromArgb(60, _fill)
            : _pressed ? Color.FromArgb(_fill.A, _fill.R * 85 / 100, _fill.G * 85 / 100, _fill.B * 85 / 100)
            : _hover ? Theme.Lighten(_fill, 0.12f)
            : _fill;
        using (var path = Theme.RoundedRect(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 10))
        using (var brush = new SolidBrush(fill))
        {
            g.FillPath(brush, path);
        }

        Color textColor = Enabled ? ForeColor : Color.FromArgb(120, ForeColor);
        using var textBrush = new SolidBrush(textColor);
        SizeF textSize = g.MeasureString(Text, Font);
        float iconWidth = 0;
        using var iconFont = new Font(Theme.IconFont, Font.Size + 1);
        if (Icon.Length > 0)
        {
            iconWidth = g.MeasureString(Icon, iconFont).Width + 4;
        }

        float x = (Width - textSize.Width - iconWidth) / 2f;
        if (Icon.Length > 0)
        {
            SizeF iconSize = g.MeasureString(Icon, iconFont);
            g.DrawString(Icon, iconFont, textBrush, x, (Height - iconSize.Height) / 2f + 1);
        }
        g.DrawString(Text, Font, textBrush, x + iconWidth, (Height - textSize.Height) / 2f);

        if (Focused && ShowFocusCues)
        {
            using var focus = new Pen(Color.FromArgb(140, Color.White), 1.5f);
            using var path = Theme.RoundedRect(new RectangleF(2, 2, Width - 5, Height - 5), 8);
            g.DrawPath(focus, path);
        }
    }
}

/// <summary>Başlıklı, yuvarlatılmış köşeli koyu kart paneli.</summary>
public class CardPanel : Panel
{
    public CardPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
        Padding = new Padding(16, 42, 16, 16);
    }

    public string Title { get; set; } = string.Empty;

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? Theme.Background);

        using (var path = Theme.RoundedRect(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 14))
        using (var fill = new SolidBrush(BackColor))
        using (var border = new Pen(Theme.Border))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }

        using var titleFont = new Font("Segoe UI Semibold", 8.5f);
        using var titleBrush = new SolidBrush(Theme.Muted);
        g.DrawString(Title.ToUpperInvariant(), titleFont, titleBrush, 16, 14);
    }
}

/// <summary>Benzerlik yüzdesini halka şeklinde gösteren gösterge.</summary>
public class SimilarityGauge : Control
{
    private double? _value;
    private string _title = "Henüz sonuç yok";
    private string _caption = "Fotoğraf açın veya kamerayı başlatın";
    private Color _color = Theme.Muted;

    public SimilarityGauge()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
    }

    /// <summary>Göstergeyi günceller. <paramref name="value"/> null ise yalnızca başlık gösterilir.</summary>
    public void SetResult(double? value, string title, string caption, Color color)
    {
        _value = value;
        _title = title;
        _caption = caption;
        _color = color;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.Clear(BackColor);

        const float thickness = 12;
        float size = Math.Min(Width - 40, 150);
        var ring = new RectangleF((Width - size) / 2f, 6, size, size);

        using (var track = new Pen(Theme.SurfaceAlt, thickness))
        {
            g.DrawEllipse(track, ring);
        }
        if (_value is double v && v > 0)
        {
            using var arc = new Pen(_color, thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(arc, ring, -90, (float)(360 * v / 100.0));
        }

        using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using (var big = new Font("Segoe UI Semibold", 26f))
        using (var bigBrush = new SolidBrush(Theme.Text))
        {
            string text = _value is double value ? $"%{value:F0}" : "—";
            g.DrawString(text, big, bigBrush, new RectangleF(ring.X, ring.Y - 6, ring.Width, ring.Height), center);
        }
        using (var small = new Font("Segoe UI", 8.5f))
        using (var smallBrush = new SolidBrush(Theme.Muted))
        {
            if (_value.HasValue)
            {
                g.DrawString("benzerlik", small, smallBrush,
                    new RectangleF(ring.X, ring.Y + 30, ring.Width, ring.Height), center);
            }
        }

        float y = ring.Bottom + 14;
        using (var titleFont = new Font("Segoe UI Semibold", 14f))
        using (var titleBrush = new SolidBrush(_value.HasValue ? _color : Theme.Text))
        {
            g.DrawString(_title, titleFont, titleBrush, new RectangleF(0, y, Width, 30), center);
        }
        using (var captionFont = new Font("Segoe UI", 9f))
        using (var captionBrush = new SolidBrush(Theme.Muted))
        {
            g.DrawString(_caption, captionFont, captionBrush, new RectangleF(8, y + 28, Width - 16, 36), center);
        }
    }
}

/// <summary>Başlıkları ve satırları koyu temaya uygun çizilen ListView.</summary>
public class DarkListView : ListView
{
    public DarkListView()
    {
        OwnerDraw = true;
        View = View.Details;
        FullRowSelect = true;
        MultiSelect = false;
        HideSelection = false;
        BorderStyle = BorderStyle.None;
        HeaderStyle = ColumnHeaderStyle.Nonclickable;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
        Font = new Font("Segoe UI", 9.5f);
        DoubleBuffered = true;
    }

    protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
    {
        using var bg = new SolidBrush(Theme.SurfaceAlt);
        e.Graphics.FillRectangle(bg, e.Bounds);
        using var font = new Font("Segoe UI Semibold", 8.5f);
        TextRenderer.DrawText(e.Graphics, e.Header?.Text ?? string.Empty, font,
            new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height), Theme.Muted,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    protected override void OnDrawItem(DrawListViewItemEventArgs e)
    {
        // Satırlar alt öğe olayında çizilir.
    }

    protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e)
    {
        bool selected = e.Item?.Selected == true;
        using var bg = new SolidBrush(selected ? Color.FromArgb(70, Theme.Indigo) : BackColor);
        e.Graphics.FillRectangle(bg, e.Bounds);
        Color color = e.SubItem?.ForeColor is { IsEmpty: false } c && c != ForeColor ? c : Theme.Text;
        TextRenderer.DrawText(e.Graphics, e.SubItem?.Text ?? string.Empty, Font,
            new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height), color,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hWnd, string? appName, string? idList);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        // Windows 10/11'in koyu tema kaydırma çubukları (desteklenmiyorsa sessizce yok sayılır)
        try
        {
            SetWindowTheme(Handle, "DarkMode_Explorer", null);
        }
        catch (DllNotFoundException)
        {
        }
        FillLastColumn();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        FillLastColumn();
    }

    /// <summary>Son sütun kalan genişliği doldurur; başlıkta açık renkli boşluk kalmaz.</summary>
    private void FillLastColumn()
    {
        if (Columns.Count > 0)
        {
            Columns[Columns.Count - 1].Width = -2;
        }
    }
}
