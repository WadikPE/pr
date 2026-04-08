using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VisaCenter.Models;
using VisaCenter.Styling;

namespace VisaCenter.Controls
{
    public sealed class KanbanColumnControl : Panel
    {
        private readonly Label _titleLabel;
        private readonly Label _countLabel;
        private readonly FlowLayoutPanel _itemsPanel;

        public KanbanColumnControl()
        {
            Width = 210;
            Height = 650;
            Padding = new Padding(10);
            Margin = new Padding(0, 0, 18, 0);
            AllowDrop = true;

            _titleLabel = new Label { Left = 14, Top = 16, Width = 160, Height = 28, Font = AppTheme.SectionFont, ForeColor = AppTheme.Text, BackColor = Color.Transparent };
            _countLabel = new Label { Left = 14, Top = 44, Width = 160, Height = 18, Font = AppTheme.SmallFont, ForeColor = AppTheme.MutedText, BackColor = Color.Transparent };
            _itemsPanel = new FlowLayoutPanel
            {
                Left = 8,
                Top = 76,
                Width = 190,
                Height = 560,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            Controls.Add(_titleLabel);
            Controls.Add(_countLabel);
            Controls.Add(_itemsPanel);

            DragEnter += HandleDragEnter;
            DragDrop += HandleDragDrop;
        }

        public event Action<LeadStage, Lead> LeadDropped;

        public LeadStage Stage { get; set; }

        public string ColumnTitle
        {
            get { return _titleLabel.Text; }
            set { _titleLabel.Text = value; }
        }

        public void BindLeads(IEnumerable<Lead> leads, EventHandler openHandler)
        {
            var leadList = leads.ToList();
            _itemsPanel.SuspendLayout();
            _itemsPanel.Controls.Clear();

            foreach (var lead in leadList)
            {
                var card = new LeadCardControl { Lead = lead };
                card.OpenRequested += openHandler;
                _itemsPanel.Controls.Add(card);
            }

            _countLabel.Text = string.Format("{0} лид(ов)", leadList.Count);
            _itemsPanel.ResumeLayout();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(AppTheme.GetStageColor(Stage)))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
            using (var borderPen = new Pen(Color.FromArgb(70, Color.White), 1))
            {
                e.Graphics.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }
        }

        private void HandleDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Lead)))
            {
                e.Effect = DragDropEffects.Move;
            }
        }

        private void HandleDragDrop(object sender, DragEventArgs e)
        {
            var lead = e.Data.GetData(typeof(Lead)) as Lead;
            if (lead != null && LeadDropped != null)
            {
                LeadDropped(Stage, lead);
            }
        }
    }
}
