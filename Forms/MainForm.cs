using SmartClinic.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClinic.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);
            this.Text = "Dashboard - Smart Clinic";
            this.Size = new Size(800, 500);
        }

        private void InitializeComponent()
        {
            Label lblWelcome = new Label();
            lblWelcome.Text = "Welcome, Admin";
            lblWelcome.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblWelcome.ForeColor = ThemeHelper.PrimaryColor;
            lblWelcome.Location = new Point(50, 50);
            lblWelcome.AutoSize = true;

            Button btnPatients = CreateMenuButton("Manage Patients", 150);
            btnPatients.Location = new Point(50, 150);
            btnPatients.Image = SystemIcons.Application.ToBitmap(); // Placeholder for icon
            btnPatients.ImageAlign = ContentAlignment.MiddleLeft;
            btnPatients.Click += (s, e) => {
                PatientsForm pf = new PatientsForm();
                pf.ShowDialog();
            };

            Button btnExit = CreateMenuButton("Logout", 250);
            btnExit.BackColor = Color.Firebrick;
            btnExit.Location = new Point(50, 250);
            btnExit.Click += (s, e) => this.Close();

            this.Controls.Add(lblWelcome);
            this.Controls.Add(btnPatients);
            this.Controls.Add(btnExit);
        }

        private Button CreateMenuButton(string text, int y)
        {
            Button btn = new Button();
            btn.Text = "   " + text; // Spacer
            btn.Size = new Size(300, 60);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = ThemeHelper.PrimaryColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            return btn;
        }
    }
}
