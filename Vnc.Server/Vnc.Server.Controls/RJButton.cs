using System.Drawing.Drawing2D;

namespace RJCodeAdvance.RJControls;

public sealed class RJButton : Button
{
    public RJButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackgroundColor = BackColor;
        TextColor = ForeColor;
    }

    public Color BackgroundColor { get; set; }

    public Color BorderColor { get; set; }

    public int BorderRadius { get; set; }

    public int BorderSize { get; set; }

    public Color TextColor { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent?.BackColor ?? SystemColors.Control);
        Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        using GraphicsPath path = CreatePath(bounds, BorderRadius);
        using var background = new SolidBrush(BackgroundColor);
        e.Graphics.FillPath(background, path);
        if (BorderSize > 0)
        {
            using var border = new Pen(BorderColor, BorderSize);
            e.Graphics.DrawPath(border, path);
        }

        TextRenderer.DrawText(e.Graphics, Text, Font, bounds, TextColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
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
}
