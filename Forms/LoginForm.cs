using SmartClinic.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClinic.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTitle;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);
            this.Text = "Login - Smart Clinic";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None; // Custom feel
            
            // Custom Paint for a side banner or header
            this.Paint += (s, e) => {
                e.Graphics.FillRectangle(new SolidBrush(ThemeHelper.PrimaryColor), 0, 0, 400, 150);
            };

            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.lblTitle = new Label();
            this.lblError = new Label();
            this.SuspendLayout();

            // Label Title
            this.lblTitle.Text = "SMART CLINIC";
            this.lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            this.lblTitle.Location = new Point(90, 50);
            this.lblTitle.AutoSize = true;

            // Username
            Label lblUser = new Label() { Text = "Username", Location = new Point(50, 180), AutoSize = true };
            this.txtUsername.Location = new Point(50, 205);
            this.txtUsername.Size = new Size(300, 30);
            this.txtUsername.Font = new Font("Segoe UI", 12);
            
            // Password
            Label lblPass = new Label() { Text = "Password", Location = new Point(50, 250), AutoSize = true };
            this.txtPassword.Location = new Point(50, 275);
            this.txtPassword.Size = new Size(300, 30);
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Font = new Font("Segoe UI", 12);

            // Login Button
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.Location = new Point(50, 340);
            this.btnLogin.Size = new Size(300, 45);
            this.btnLogin.Click += BtnLogin_Click;

            // Exit Label
            Label lblExit = new Label();
            lblExit.Text = "X";
            lblExit.ForeColor = Color.White;
            lblExit.BackColor = ThemeHelper.PrimaryColor; // Match header
            lblExit.Font = new Font("Arial", 14, FontStyle.Bold);
            lblExit.Location = new Point(370, 10);
            lblExit.AutoSize = true;
            lblExit.Cursor = Cursors.Hand;
            lblExit.Click += (s, e) => Application.Exit();


            // Controls
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(lblExit);

            this.ResumeLayout(false);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if(txtUsername.Text == "admin" && txtPassword.Text == "admin")
            {
                MainForm main = new MainForm();
                this.Hide();
                main.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
