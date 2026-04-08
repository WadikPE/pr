using System.Drawing;
using System.Windows.Forms;
using VisaCenter.Styling;

namespace VisaCenter.Controls
{
    public sealed class SidebarButton : Control
    {
        private bool _isActive;
        private bool _isHovered;

        public SidebarButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true);

            Font = AppTheme.NormalFont;
            ForeColor = AppTheme.Text;
            BackColor = Color.White;
            Cursor = Cursors.Hand;
            Size = new Size(220, 46);
            Margin = Padding.Empty;
            TabStop = false;
        }

        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                _isActive = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var backgroundColor = _isActive
                ? Color.FromArgb(231, 239, 255)
                : _isHovered ? Color.FromArgb(241, 245, 252) : Color.Transparent;

            using (var backgroundBrush = new SolidBrush(backgroundColor))
            {
                e.Graphics.FillRectangle(backgroundBrush, ClientRectangle);
            }

            if (_isActive)
            {
                using (var markerBrush = new SolidBrush(AppTheme.Primary))
                {
                    e.Graphics.FillRectangle(markerBrush, 0, 5, 4, Height - 10);
                }
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                new Rectangle(22, 0, Width - 28, Height),
                ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        protected override void OnMouseEnter(System.EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(System.EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                OnClick(System.EventArgs.Empty);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
        }
    }
}
