using SmartClinic.Classes;
using System;
using System.Drawing;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SmartClinic.Forms
{
    public partial class PatientsForm : Form
    {
        // Controls
        private DataGridView dgvPatients;
        private TextBox txtId, txtName, txtSearch;
        private MaskedTextBox txtPhone;
        private DateTimePicker dtpBirth;
        private NumericUpDown numWeight;
        private ComboBox cmbBlood;
        private RadioButton rbMale, rbFemale;
        private CheckBox chkChronic;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;

        public PatientsForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);
            this.Text = "Patients Management";
            this.Size = new Size(1000, 650);
            LoadData();
        }

        private void InitializeComponent()
        {
            // Panels
            GroupBox gbInfo = new GroupBox() { Text = "Patient Info", Location = new Point(20, 20), Size = new Size(350, 550) };
            GroupBox gbList = new GroupBox() { Text = "Patients List", Location = new Point(400, 20), Size = new Size(560, 550) };
            
            // --- Info Controls ---
            int y = 30; int gap = 50;

            // ID (Hidden or Readonly)
            txtId = new TextBox() { Visible = false };

            // Name
            gbInfo.Controls.Add(new Label() { Text = "Full Name:", Location = new Point(20, y) });
            txtName = new TextBox() { Location = new Point(120, y - 3), Size = new Size(200, 25) };
            gbInfo.Controls.Add(txtName);
            y += gap;

            // Phone (Masked)
            gbInfo.Controls.Add(new Label() { Text = "Phone:", Location = new Point(20, y) });
            txtPhone = new MaskedTextBox() { Mask = "000-0000000", Location = new Point(120, y - 3), Size = new Size(200, 25) };
            gbInfo.Controls.Add(txtPhone);
            y += gap;

            // BirthDate (DateTimePicker)
            gbInfo.Controls.Add(new Label() { Text = "Birth Date:", Location = new Point(20, y) });
            dtpBirth = new DateTimePicker() { Format = DateTimePickerFormat.Short, Location = new Point(120, y - 3), Size = new Size(200, 25) };
            gbInfo.Controls.Add(dtpBirth);
            y += gap;

            // Gender (Radio)
            gbInfo.Controls.Add(new Label() { Text = "Gender:", Location = new Point(20, y) });
            rbMale = new RadioButton() { Text = "Male", Location = new Point(120, y), Checked = true, AutoSize = true };
            rbFemale = new RadioButton() { Text = "Female", Location = new Point(200, y), AutoSize = true };
            gbInfo.Controls.Add(rbMale); gbInfo.Controls.Add(rbFemale);
            y += gap;

            // Weight (NumericUpDown)
            gbInfo.Controls.Add(new Label() { Text = "Weight (kg):", Location = new Point(20, y) });
            numWeight = new NumericUpDown() { Location = new Point(120, y - 3), Size = new Size(100, 25), Maximum = 300 };
            gbInfo.Controls.Add(numWeight);
            y += gap;

            // Blood Type (ComboBox)
            gbInfo.Controls.Add(new Label() { Text = "Blood Type:", Location = new Point(20, y) });
            cmbBlood = new ComboBox() { Location = new Point(120, y - 3), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbBlood.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" });
            cmbBlood.SelectedIndex = 0;
            gbInfo.Controls.Add(cmbBlood);
            y += gap;

            // Chronic Disease (CheckBox)
            chkChronic = new CheckBox() { Text = "Has Chronic Disease?", Location = new Point(120, y), AutoSize = true };
            gbInfo.Controls.Add(chkChronic);
            y += gap + 20;

            // Buttons
            btnAdd = new Button() { Text = "Add", Location = new Point(20, y), Size = new Size(80, 35) };
            btnUpdate = new Button() { Text = "Update", Location = new Point(110, y), Size = new Size(80, 35) };
            btnDelete = new Button() { Text = "Delete", Location = new Point(200, y), Size = new Size(80, 35), BackColor = Color.Firebrick };
            btnClear = new Button() { Text = "Clear", Location = new Point(20, y + 45), Size = new Size(260, 35), BackColor = Color.Gray };
            
            // Events
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearForm();

            gbInfo.Controls.Add(btnAdd); gbInfo.Controls.Add(btnUpdate); gbInfo.Controls.Add(btnDelete); gbInfo.Controls.Add(btnClear);

            // --- List Controls ---
            // Search
            gbList.Controls.Add(new Label() { Text = "Search Name:", Location = new Point(20, 30) });
            txtSearch = new TextBox() { Location = new Point(120, 27), Size = new Size(300, 25) };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            gbList.Controls.Add(txtSearch);

            // DataGridView
            dgvPatients = new DataGridView() { Location = new Point(20, 70), Size = new Size(520, 460), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            dgvPatients.CellClick += DgvPatients_CellClick;
            gbList.Controls.Add(dgvPatients);

            this.Controls.Add(gbInfo);
            this.Controls.Add(gbList);
        }

        private void LoadData()
        {
            string query = "SELECT * FROM Patients";
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                query = $"SELECT * FROM Patients WHERE FullName LIKE '%{txtSearch.Text}%'";
            }
            dgvPatients.DataSource = DbHelper.GetData(query);
        }

        private void ClearForm()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            dtpBirth.Value = DateTime.Now;
            numWeight.Value = 0;
            cmbBlood.SelectedIndex = 0;
            chkChronic.Checked = false;
            rbMale.Checked = true;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!txtPhone.MaskCompleted)
            {
                MessageBox.Show("Phone number incomplete!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            string gender = rbMale.Checked ? "Male" : "Female";
            string query = "INSERT INTO Patients (FullName, Gender, Phone, BirthDate, Weight, BloodType, HasChronicDisease) VALUES (@name, @gen, @phone, @dob, @w, @bt, @chr)";
            
            OleDbParameter[] p = {
                new OleDbParameter("@name", txtName.Text),
                new OleDbParameter("@gen", gender),
                new OleDbParameter("@phone", txtPhone.Text),
                new OleDbParameter("@dob", dtpBirth.Value.ToString("d")), // Store as string or date depending on Access setup
                new OleDbParameter("@w", numWeight.Value),
                new OleDbParameter("@bt", cmbBlood.SelectedItem.ToString()),
                new OleDbParameter("@chr", chkChronic.Checked)
            };

            DbHelper.ExecuteNonQuery(query, p);
            MessageBox.Show("Patient Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
            ClearForm();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) { MessageBox.Show("Select a patient first!"); return; }
            if (!ValidateForm()) return;

            string gender = rbMale.Checked ? "Male" : "Female";
            string query = "UPDATE Patients SET FullName=@name, Gender=@gen, Phone=@phone, BirthDate=@dob, Weight=@w, BloodType=@bt, HasChronicDisease=@chr WHERE ID=@id";

            OleDbParameter[] p = {
                new OleDbParameter("@name", txtName.Text),
                new OleDbParameter("@gen", gender),
                new OleDbParameter("@phone", txtPhone.Text),
                new OleDbParameter("@dob", dtpBirth.Value.ToString("d")),
                new OleDbParameter("@w", numWeight.Value),
                new OleDbParameter("@bt", cmbBlood.SelectedItem.ToString()),
                new OleDbParameter("@chr", chkChronic.Checked),
                new OleDbParameter("@id", txtId.Text)
            };

            DbHelper.ExecuteNonQuery(query, p);
            MessageBox.Show("Patient Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
            ClearForm();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) { MessageBox.Show("Select a patient first!"); return; }

            if(MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "DELETE FROM Patients WHERE ID=@id";
                DbHelper.ExecuteNonQuery(query, new OleDbParameter[] { new OleDbParameter("@id", txtId.Text) });
                LoadData();
                ClearForm();
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void DgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPatients.Rows[e.RowIndex];
                txtId.Text = row.Cells["ID"].Value.ToString();
                txtName.Text = row.Cells["FullName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                
                // Safe parsing
                if(DateTime.TryParse(row.Cells["BirthDate"].Value.ToString(), out DateTime dob)) dtpBirth.Value = dob;
                
                numWeight.Value = Convert.ToDecimal(row.Cells["Weight"].Value);
                cmbBlood.SelectedItem = row.Cells["BloodType"].Value.ToString();
                chkChronic.Checked = Convert.ToBoolean(row.Cells["HasChronicDisease"].Value);

                string gender = row.Cells["Gender"].Value.ToString();
                if (gender == "Male") rbMale.Checked = true; else rbFemale.Checked = true;
            }
        }
    }
}
