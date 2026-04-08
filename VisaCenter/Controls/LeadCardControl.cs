using System;
using System.Drawing;
using System.Windows.Forms;
using VisaCenter.Models;
using VisaCenter.Styling;

namespace VisaCenter.Controls
{
    public sealed class LeadCardControl : Panel
    {
        private readonly Label _nameLabel;
        private readonly Label _phoneLabel;
        private readonly Label _metaLabel;
        private Lead _lead;

        public LeadCardControl()
        {
            Width = 170;
            Height = 118;
            Margin = new Padding(8, 0, 8, 10);
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Cursor = Cursors.Hand;

            _nameLabel = new Label { Left = 12, Top = 12, Width = 142, Height = 24, Font = AppTheme.SectionFont, ForeColor = AppTheme.Text };
            _phoneLabel = new Label { Left = 12, Top = 41, Width = 142, Height = 20, Font = AppTheme.NormalFont, ForeColor = AppTheme.Text };
            _metaLabel = new Label { Left = 12, Top = 68, Width = 142, Height = 36, Font = AppTheme.SmallFont, ForeColor = AppTheme.MutedText };

            Controls.Add(_nameLabel);
            Controls.Add(_phoneLabel);
            Controls.Add(_metaLabel);

            MouseDown += StartDrag;
            DoubleClick += RaiseOpenRequested;
            foreach (Control child in Controls)
            {
                child.MouseDown += StartDrag;
                child.DoubleClick += RaiseOpenRequested;
            }
        }

        public event EventHandler OpenRequested;

        public Lead Lead
        {
            get { return _lead; }
            set
            {
                _lead = value;
                BindLead();
            }
        }

        private void BindLead()
        {
            if (_lead == null)
            {
                return;
            }

            _nameLabel.Text = _lead.FullName;
            _phoneLabel.Text = _lead.PhoneNumber;
            _metaLabel.Text = string.Format("{0} / {1}\r\n{2}", _lead.VisaType, _lead.Country, _lead.ManagerName);
        }

        private void StartDrag(object sender, MouseEventArgs e)
        {
            if (_lead != null && e.Button == MouseButtons.Left)
            {
                DoDragDrop(_lead, DragDropEffects.Move);
            }
        }

        private void RaiseOpenRequested(object sender, EventArgs e)
        {
            if (OpenRequested != null)
            {
                OpenRequested(this, EventArgs.Empty);
            }
        }
    }
}
