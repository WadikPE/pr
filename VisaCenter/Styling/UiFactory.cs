using System.Drawing;
using System.Windows.Forms;

namespace VisaCenter.Styling
{
    internal static class UiFactory
    {
        public static Button CreatePrimaryButton(string text)
        {
            return new Button
            {
                Text = text,
                BackColor = AppTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.SectionFont,
                Cursor = Cursors.Hand
            };
        }

        public static Button CreateGhostButton(string text)
        {
            return new Button
            {
                Text = text,
                BackColor = Color.White,
                ForeColor = AppTheme.Text,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.NormalFont,
                Cursor = Cursors.Hand
            };
        }

        public static TextBox CreateInput()
        {
            return new TextBox
            {
                Font = AppTheme.NormalFont,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = AppTheme.Text
            };
        }

        public static ComboBox CreateComboBox()
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.NormalFont,
                BackColor = Color.White,
                ForeColor = AppTheme.Text
            };
        }
    }
}
