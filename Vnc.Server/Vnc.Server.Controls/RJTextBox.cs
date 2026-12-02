using System.Drawing.Drawing2D;

namespace RJCodeAdvance.RJControls;

public sealed class RJTextBox : UserControl
{
    private readonly TextBox _textBox = new();
    private bool _focused;

    public RJTextBox()
    {
        BackColor = SystemColors.Window;
        Padding = new Padding(7, 5, 7, 5);
        _textBox.BorderStyle = BorderStyle.None;
        _textBox.Dock = DockStyle.Fill;
        _textBox.Enter += (_, _) => { _focused = true; Invalidate(); };
        _textBox.Leave += (_, _) => { _focused = false; Invalidate(); };
        _textBox.TextChanged += (_, _) => Invalidate();
        Controls.Add(_textBox);
        BorderColor = Color.MediumSlateBlue;
        BorderFocusColor = Color.HotPink;
        PlaceholderColor = Color.DarkGray;
        BorderSize = 2;
        UpdateColors();
    }

    public string Texts { get => _textBox.Text; set => _textBox.Text = value; }

    public Color BorderColor { get; set; }

    public Color BorderFocusColor { get; set; }

    public int BorderRadius { get; set; }

    public int BorderSize { get; set; }

    public bool Multiline { get => _textBox.Multiline; set => _textBox.Multiline = value; }

    public bool PasswordChar { get => _textBox.UseSystemPasswordChar; set => _textBox.UseSystemPasswordChar = value; }

    public Color PlaceholderColor { get; set; }

    public string? PlaceholderText { get; set; }

    public bool UnderlinedStyle { get; set; }

    public override Color BackColor { get => base.BackColor; set { base.BackColor = value; UpdateColors(); } }

    public override Color ForeColor { get => base.ForeColor; set { base.ForeColor = value; UpdateColors(); } }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        _textBox.Font = Font;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        using GraphicsPath path = CreatePath(bounds, UnderlinedStyle ? 0 : BorderRadius);
        using var border = new Pen(_focused ? BorderFocusColor : BorderColor, Math.Max(1, BorderSize));
        e.Graphics.DrawPath(border, path);
        if (string.IsNullOrEmpty(_textBox.Text) && !string.IsNullOrEmpty(PlaceholderText) && !_focused)
        {
            Rectangle textBounds = Rectangle.Inflate(ClientRectangle, -Padding.Left, -Padding.Top);
            TextRenderer.DrawText(e.Graphics, PlaceholderText, Font, textBounds, PlaceholderColor);
        }
    }

    private static GraphicsPath CreatePath(Rectangle bounds, int radius)
    {
        int diameter = Math.Max(0, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
        var path = new GraphicsPath();
        if (diameter == 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void UpdateColors()
    {
        if (_textBox != null)
        {
            _textBox.BackColor = BackColor;
            _textBox.ForeColor = ForeColor;
        }
    }
}
