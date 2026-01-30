using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartClinic.Classes
{
    public static class ThemeHelper
    {
        // Color Palette - Premium Blue/Teal
        public static Color PrimaryColor = Color.FromArgb(0, 122, 204);
        public static Color SecondaryColor = Color.FromArgb(45, 45, 48);
        public static Color BackgroundColor = Color.FromArgb(240, 240, 240);
        public static Color AccentColor = Color.FromArgb(28, 151, 234);
        public static Font MainFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static Font HeaderFont = new Font("Segoe UI", 14, FontStyle.Bold);

        public static void ApplyTheme(Form form)
        {
            form.BackColor = BackgroundColor;
            form.Font = MainFont;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MaximizeBox = false;

            foreach (Control c in form.Controls)
            {
                ApplyControlTheme(c);
            }
        }

        private static void ApplyControlTheme(Control c)
        {
            if (c is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = PrimaryColor;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
            else if (c is Label lbl)
            {
                lbl.ForeColor = SecondaryColor;
            }
            else if (c is TextBox txt)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (c is DataGridView dgv)
            {
                dgv.BackgroundColor = Color.White;
                dgv.BorderStyle = BorderStyle.None;
                dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgv.DefaultCellStyle.SelectionBackColor = AccentColor;
                dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = SecondaryColor;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.EnableHeadersVisualStyles = false;
            }
            else if (c is GroupBox gb)
            {
                // Recursive for group box children
                foreach (Control child in gb.Controls)
                {
                    ApplyControlTheme(child);
                }
            }
        }
    }
}
