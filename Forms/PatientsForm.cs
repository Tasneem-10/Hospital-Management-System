using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

using AutomatedPatientDoctorSystem;
using AutomatedPatientDoctorSystem.Controls;
using AutomatedPatientDoctorSystem.Data;
using AutomatedPatientDoctorSystem.Models;

namespace AutomatedPatientDoctorSystem.Forms
{
    public partial class PatientsForm : Form
    {
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private ComboBox cmbGender;
        private DataGridView gridPatients;
        private Label lblTotal;

        private readonly Color darkColor =
            Color.FromArgb(38, 70, 70);

        private readonly Color accentColor =
            Color.SteelBlue;

        private readonly Color backgroundColor =
            Color.FromArgb(245, 247, 248);

        public PatientsForm()
        {
            InitializeComponent();
            BuildInterface();
            LoadPatients();
        }

        private void BuildInterface()
        {
            this.Controls.Clear();

            this.Text = "Patients";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1050, 700);
            this.BackColor = backgroundColor;

            // MAIN CONTAINER
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = backgroundColor
            };

            root.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 220));

            root.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            this.Controls.Add(root);

            // SIDEBAR
            sidebarControl1.Dock = DockStyle.Fill;
            sidebarControl1.Margin = new Padding(0);

            sidebarControl1.DashboardClicked += (s, e) =>
                OpenForm(new DashboardForm());

            sidebarControl1.DoctorsClicked += (s, e) =>
                OpenForm(new DoctorsForm());

            sidebarControl1.AppointmentsClicked += (s, e) =>
                OpenForm(new AppointmentsForm());

            sidebarControl1.MedicalRecordsClicked += (s, e) =>
                OpenForm(new MedicalRecordsForm());

            sidebarControl1.PaymentsClicked += (s, e) =>
                OpenForm(new PaymentsForm());

            sidebarControl1.ReportsClicked += (s, e) =>
                OpenForm(new ReportsForm());

            root.Controls.Add(sidebarControl1, 0, 0);

            // MAIN PANEL
            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backgroundColor,
                Padding = new Padding(25),
                Margin = new Padding(0)
            };

            root.Controls.Add(mainPanel, 1, 0);

            // MAIN LAYOUT
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = backgroundColor,
                Margin = new Padding(0)
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            mainPanel.Controls.Add(layout);

            // HEADER
            TableLayoutPanel header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = backgroundColor,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            header.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            header.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 25));

            Label lblTitle = new Label
            {
                Text = "Patients Management",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = darkColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            Label lblSubtitle = new Label
            {
                Text = "Manage patient information and medical profiles",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            header.Controls.Add(lblTitle, 0, 0);
            header.Controls.Add(lblSubtitle, 0, 1);

            layout.Controls.Add(header, 0, 0);

            // STATISTICS CARD
            Panel card = new Panel
            {
                Size = new Size(310, 105),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Left
            };

            Label lblCardTitle = new Label
            {
                Text = "Total Patients",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(18, 12),
                AutoSize = true
            };

            lblTotal = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(18, 43),
                AutoSize = true
            };

            card.Controls.Add(lblCardTitle);
            card.Controls.Add(lblTotal);

            Panel cardContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 3, 0, 3)
            };

            cardContainer.Controls.Add(card);
            layout.Controls.Add(cardContainer, 0, 1);

            // PATIENT FORM
            Panel formPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(15)
            };

            layout.Controls.Add(formPanel, 0, 2);

            Label lblFormTitle = new Label
            {
                Text = "Patient Information",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = darkColor,
                Location = new Point(12, 8),
                AutoSize = true
            };

            formPanel.Controls.Add(lblFormTitle);

            FlowLayoutPanel fieldsPanel = new FlowLayoutPanel
            {
                Location = new Point(12, 48),
                Height = 65,
                WrapContents = false,
                AutoScroll = true,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            fieldsPanel.Width = formPanel.ClientSize.Width - 35;

            formPanel.Controls.Add(fieldsPanel);

            txtName = CreateTextBox(165);
            txtAge = CreateTextBox(75);
            txtPhone = CreateTextBox(145);
            txtAddress = CreateTextBox(165);

            cmbGender = new ComboBox
            {
                Width = 110,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            cmbGender.Items.AddRange(new object[]
            {
                "Male",
                "Female"
            });

            cmbGender.SelectedIndex = 0;

            fieldsPanel.Controls.Add(
                CreateField("Full Name", txtName, 180));

            fieldsPanel.Controls.Add(
                CreateField("Age", txtAge, 90));

            fieldsPanel.Controls.Add(
                CreateField("Gender", cmbGender, 125));

            fieldsPanel.Controls.Add(
                CreateField("Phone", txtPhone, 160));

            fieldsPanel.Controls.Add(
                CreateField("Address", txtAddress, 180));

            // BUTTONS
            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel
            {
                Location = new Point(12, 125),
                AutoSize = true,
                WrapContents = false
            };

            Button btnAdd = CreateButton("Add Patient", 130);
            btnAdd.Click += BtnAdd_Click;

            Button btnEdit = CreateButton("Edit Patient", 130);
            btnEdit.BackColor = Color.DarkSlateGray;
            btnEdit.Click += BtnEdit_Click;

            Button btnDelete = CreateButton("Delete Patient", 140);
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.Click += BtnDelete_Click;

            Button btnView = CreateButton("View Details", 125);
            btnView.BackColor = Color.Gray;
            btnView.Click += BtnView_Click;

            Button btnClear = CreateButton("Clear", 90);
            btnClear.BackColor = Color.Gray;
            btnClear.Click += (s, e) => ClearFields();

            buttonsPanel.Controls.Add(btnAdd);
            buttonsPanel.Controls.Add(btnEdit);
            buttonsPanel.Controls.Add(btnDelete);
            buttonsPanel.Controls.Add(btnView);
            buttonsPanel.Controls.Add(btnClear);

            formPanel.Controls.Add(buttonsPanel);

            // SEARCH TITLE
            Label lblSearch = new Label
            {
                Text = "Search Patients",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = darkColor,
                AutoSize = true
            };

            layout.Controls.Add(lblSearch, 0, 3);

            // SEARCH BOX
            txtSearch.Width = 320;
            txtSearch.Font = new Font("Segoe UI", 10);
            txtSearch.Location = new Point(0, 5);

            txtSearch.TextChanged += TxtSearch_TextChanged;

            Panel searchPanel = new Panel
            {
                Dock = DockStyle.Fill
            };

            searchPanel.Controls.Add(txtSearch);
            layout.Controls.Add(searchPanel, 0, 4);

            // PATIENTS TABLE
            gridPatients = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9)
            };
            gridPatients.DefaultCellStyle.ForeColor = Color.Black;

            gridPatients.DefaultCellStyle.SelectionForeColor = Color.White;

            gridPatients.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;

            gridPatients.RowsDefaultCellStyle.BackColor = Color.White;

            gridPatients.RowTemplate.Height = 38;

            gridPatients.ColumnHeadersDefaultCellStyle.BackColor = darkColor;
            gridPatients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            gridPatients.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            gridPatients.Columns.Add("ID", "Patient ID");
            gridPatients.Columns.Add("Name", "Full Name");
            gridPatients.Columns.Add("Age", "Age");
            gridPatients.Columns.Add("Gender", "Gender");
            gridPatients.Columns.Add("Phone", "Phone");
            gridPatients.Columns.Add("Address", "Address");

            gridPatients.SelectionChanged += GridPatients_SelectionChanged;

            layout.Controls.Add(gridPatients, 0, 5);
        }

        // CREATE TEXTBOX
        private TextBox CreateTextBox(int width)
        {
            return new TextBox
            {
                Width = width,
                Font = new Font("Segoe UI", 9)
            };
        }

        // CREATE FIELD
        private Panel CreateField(string title, Control input, int width)
        {
            Panel panel = new Panel
            {
                Width = width,
                Height = 60,
                Margin = new Padding(0, 0, 5, 0)
            };

            Label label = new Label
            {
                Text = title,
                Location = new Point(0, 0),
                AutoSize = true,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = darkColor
            };

            input.Location = new Point(0, 23);

            panel.Controls.Add(label);
            panel.Controls.Add(input);

            return panel;
        }

        // CREATE BUTTON
        private Button CreateButton(string text, int width)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = 36,
                BackColor = accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
        }

        // LOAD PATIENTS FROM DATABASE
        private void LoadPatients()
        {
            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                var patients = db.Patients
                    .AsNoTracking()
                    .OrderBy(p => p.PatientId)
                    .ToList();

                gridPatients.Rows.Clear();

                foreach (var patient in patients)
                {
                    gridPatients.Rows.Add(
                        patient.PatientId,
                        patient.FullName,
                        patient.Age,
                        patient.Gender,
                        patient.Phone,
                        patient.Address
                    );
                }

                UpdateTotal();
                ApplySearch();

                gridPatients.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load patients from database.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ADD PATIENT
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("Please enter patient name and age.");
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age) ||
                age <= 0 || age > 130)
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                Patient patient = new Patient
                {
                    FullName = txtName.Text.Trim(),
                    Age = age,
                    Gender = cmbGender.Text,
                    Phone = txtPhone.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                };

                db.Patients.Add(patient);
                db.SaveChanges();

                LoadPatients();
                ClearFields();

                MessageBox.Show(
                    "Patient added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add patient.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // EDIT PATIENT
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (gridPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                !int.TryParse(txtAge.Text, out int age) ||
                age <= 0 || age > 130)
            {
                MessageBox.Show("Enter valid patient information first.");
                return;
            }

            int patientId = Convert.ToInt32(
                gridPatients.SelectedRows[0].Cells["ID"].Value);

            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                Patient? patient = db.Patients.Find(patientId);

                if (patient == null)
                {
                    MessageBox.Show("Patient not found.");
                    LoadPatients();
                    return;
                }

                patient.FullName = txtName.Text.Trim();
                patient.Age = age;
                patient.Gender = cmbGender.Text;
                patient.Phone = txtPhone.Text.Trim();
                patient.Address = txtAddress.Text.Trim();

                db.SaveChanges();

                LoadPatients();
                ClearFields();

                MessageBox.Show("Patient updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not update patient.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DELETE PATIENT
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (gridPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            int patientId = Convert.ToInt32(
                gridPatients.SelectedRows[0].Cells["ID"].Value);

            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                Patient? patient = db.Patients.Find(patientId);

                if (patient == null)
                {
                    MessageBox.Show("Patient not found.");
                    LoadPatients();
                    return;
                }

                db.Patients.Remove(patient);
                db.SaveChanges();

                LoadPatients();
                ClearFields();

                MessageBox.Show("Patient deleted successfully!");
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "This patient cannot be deleted because related records exist.",
                    "Delete Restricted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not delete patient.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // VIEW PATIENT
        private void BtnView_Click(object sender, EventArgs e)
        {
            if (gridPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            DataGridViewRow row = gridPatients.SelectedRows[0];

            string details =
                "Patient ID: " + row.Cells["ID"].Value + "\n" +
                "Name: " + row.Cells["Name"].Value + "\n" +
                "Age: " + row.Cells["Age"].Value + "\n" +
                "Gender: " + row.Cells["Gender"].Value + "\n" +
                "Phone: " + row.Cells["Phone"].Value + "\n" +
                "Address: " + row.Cells["Address"].Value;

            MessageBox.Show(
                details,
                "Patient Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // LOAD SELECTED PATIENT INTO FIELDS
        private void GridPatients_SelectionChanged(object? sender, EventArgs e)
        {
            if (gridPatients.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = gridPatients.SelectedRows[0];

            txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
            txtAge.Text = row.Cells["Age"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";

            string gender = row.Cells["Gender"].Value?.ToString() ?? "";

            if (cmbGender.Items.Contains(gender))
                cmbGender.SelectedItem = gender;
        }

        // SEARCH
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            if (gridPatients == null || txtSearch == null)
                return;

            string search = txtSearch.Text.Trim();

            foreach (DataGridViewRow row in gridPatients.Rows)
            {
                string name =
                    row.Cells["Name"].Value?.ToString() ?? "";

                string phone =
                    row.Cells["Phone"].Value?.ToString() ?? "";

                row.Visible =
                    name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    phone.Contains(search, StringComparison.OrdinalIgnoreCase);
            }
        }

        // UPDATE TOTAL
        private void UpdateTotal()
        {
            lblTotal.Text = gridPatients.Rows.Count.ToString();
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txtName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            txtAddress.Clear();

            cmbGender.SelectedIndex = 0;

            gridPatients.ClearSelection();
        }

        // NAVIGATION
        private void OpenForm(Form form)
        {
            this.Hide();

            form.FormClosed += (s, e) =>
            {
                this.Show();
            };

            form.Show();
        }

        // EXISTING DESIGNER EVENT HANDLERS
        private void btnAddPatient_Click(object sender, EventArgs e) { }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void btnDelete_Click(object sender, EventArgs e) { }

        private void btnEdit_Click(object sender, EventArgs e) { }

        private void btnViewPatient_Click(object sender, EventArgs e) { }

        private void sidebarControl1_Load(object sender, EventArgs e) { }

        private void lblSearchPatients_Click(object sender, EventArgs e) { }

        private void PatientsForm_Load(object sender, EventArgs e) { }
    }
}