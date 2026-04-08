using System.Drawing;
using VisaCenter.Models;

namespace VisaCenter.Styling
{
    internal static class AppTheme
    {
        public static readonly Color Background = Color.FromArgb(245, 247, 251);
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceMuted = Color.FromArgb(235, 240, 248);
        public static readonly Color Primary = Color.FromArgb(26, 115, 232);
        public static readonly Color PrimaryDark = Color.FromArgb(21, 81, 158);
        public static readonly Color Sidebar = Color.FromArgb(247, 249, 252);
        public static readonly Color Border = Color.FromArgb(222, 227, 235);
        public static readonly Color Text = Color.FromArgb(34, 43, 69);
        public static readonly Color MutedText = Color.FromArgb(111, 124, 144);
        public static readonly Font TitleFont = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        public static readonly Font SectionFont = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        public static readonly Font NormalFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font SmallFont = new Font("Segoe UI", 9F, FontStyle.Regular);

        public static Color GetStageColor(LeadStage stage)
        {
            switch (stage)
            {
                case LeadStage.Unsorted:
                    return Color.FromArgb(255, 224, 138);
                case LeadStage.FirstContact:
                    return Color.FromArgb(255, 204, 167);
                case LeadStage.Consultation:
                    return Color.FromArgb(162, 225, 241);
                case LeadStage.Documents:
                    return Color.FromArgb(177, 197, 247);
                case LeadStage.Submission:
                    return Color.FromArgb(207, 180, 248);
                case LeadStage.Won:
                    return Color.FromArgb(168, 229, 180);
                case LeadStage.Lost:
                    return Color.FromArgb(247, 181, 181);
                default:
                    return SurfaceMuted;
            }
        }
    }
}
