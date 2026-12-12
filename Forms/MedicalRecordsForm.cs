using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

using AutomatedPatientDoctorSystem;
using AutomatedPatientDoctorSystem.Controls;
using AutomatedPatientDoctorSystem.Data;
using AutomatedPatientDoctorSystem.Models;

namespace AutomatedPatientDoctorSystem.Forms
{
    public partial class MedicalRecordsForm : Form
    {
        private ComboBox cmbPatient = null!;
        private ComboBox cmbDoctor = null!;

        private TextBox txtDiagnosis = null!;
        private TextBox txtTreatment = null!;
        private TextBox txtSearch = null!;

        private DateTimePicker dtpDate = null!;

        private DataGridView dgvRecords = null!;
        private Label lblTotal = null!;

        private bool isLoading = false;

        private readonly Color darkColor =
            Color.FromArgb(38, 70, 70);

        private readonly Color accentColor =
            Color.SteelBlue;

        private readonly Color backgroundColor =
            Color.FromArgb(245, 247, 248);


        public MedicalRecordsForm()
        {
            InitializeComponent();
            BuildInterface();
        }


        // BUILD INTERFACE

        private void BuildInterface()
        {
            Controls.Clear();

            Text = "Medical Records";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1050, 700);
            BackColor = backgroundColor;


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

            Controls.Add(root);


            // SIDEBAR

            SidebarControl sidebar = new SidebarControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };

            sidebar.DashboardClicked += (s, e) =>
                OpenForm(new DashboardForm());

            sidebar.PatientsClicked += (s, e) =>
                OpenForm(new PatientsForm());

            sidebar.DoctorsClicked += (s, e) =>
                OpenForm(new DoctorsForm());

            sidebar.AppointmentsClicked += (s, e) =>
                OpenForm(new AppointmentsForm());

            sidebar.PaymentsClicked += (s, e) =>
                OpenForm(new PaymentsForm());

            sidebar.ReportsClicked += (s, e) =>
                OpenForm(new ReportsForm());

            root.Controls.Add(sidebar, 0, 0);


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

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 85));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 115));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 205));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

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
                new RowStyle(SizeType.Absolute, 55));

            header.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30));

            Label lblTitle = new Label
            {
                Text = "Medical Records Management",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = darkColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblSubtitle = new Label
            {
                Text = "Manage patient medical records, diagnoses and treatments",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            header.Controls.Add(lblTitle, 0, 0);
            header.Controls.Add(lblSubtitle, 0, 1);

            layout.Controls.Add(header, 0, 0);


            // STATISTICS CARD

            Panel card = new Panel
            {
                Size = new Size(310, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Left
            };

            Label lblCardTitle = new Label
            {
                Text = "Total Medical Records",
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
                Location = new Point(18, 40),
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


            // MEDICAL RECORD FORM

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
                Text = "Medical Record Information",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = darkColor,
                Location = new Point(12, 8),
                AutoSize = true
            };

            formPanel.Controls.Add(lblFormTitle);


            // INPUT FIELDS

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


            cmbPatient = CreateComboBox(150);
            cmbDoctor = CreateComboBox(150);

            txtDiagnosis = CreateTextBox(170);
            txtTreatment = CreateTextBox(170);

            dtpDate = new DateTimePicker
            {
                Width = 140,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9)
            };


            fieldsPanel.Controls.Add(
                CreateField("Patient Name", cmbPatient, 165));

            fieldsPanel.Controls.Add(
                CreateField("Doctor Name", cmbDoctor, 165));

            fieldsPanel.Controls.Add(
                CreateField("Diagnosis", txtDiagnosis, 185));

            fieldsPanel.Controls.Add(
                CreateField("Treatment", txtTreatment, 185));

            fieldsPanel.Controls.Add(
                CreateField("Record Date", dtpDate, 155));


            // BUTTONS

            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel
            {
                Location = new Point(12, 125),
                AutoSize = true,
                WrapContents = false
            };

            Button btnAdd = CreateButton("Add Record", 125);
            btnAdd.Click += BtnAdd_Click;

            Button btnEdit = CreateButton("Edit Record", 125);
            btnEdit.BackColor = darkColor;
            btnEdit.Click += BtnEdit_Click;

            Button btnDelete = CreateButton("Delete", 110);
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.Click += BtnDelete_Click;

            Button btnView = CreateButton("View Details", 120);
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
                Text = "Search Medical Records",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = darkColor,
                AutoSize = true
            };

            layout.Controls.Add(lblSearch, 0, 3);


            // SEARCH BOX

            Panel searchPanel = new Panel
            {
                Dock = DockStyle.Fill
            };

            txtSearch = new TextBox
            {
                Width = 320,
                Font = new Font("Segoe UI", 10),
                Location = new Point(0, 5)
            };

            txtSearch.TextChanged += TxtSearch_TextChanged;

            searchPanel.Controls.Add(txtSearch);

            layout.Controls.Add(searchPanel, 0, 4);


            // DATA GRID VIEW

            dgvRecords = new DataGridView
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

            dgvRecords.RowTemplate.Height = 38;

            dgvRecords.ColumnHeadersDefaultCellStyle.BackColor = darkColor;
            dgvRecords.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvRecords.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvRecords.Columns.Add("ID", "Record ID");
            dgvRecords.Columns.Add("PatientId", "Patient ID");
            dgvRecords.Columns.Add("DoctorId", "Doctor ID");
            dgvRecords.Columns.Add("Patient", "Patient Name");
            dgvRecords.Columns.Add("Doctor", "Doctor Name");
            dgvRecords.Columns.Add("Diagnosis", "Diagnosis");
            dgvRecords.Columns.Add("Treatment", "Treatment");
            dgvRecords.Columns.Add("Date", "Record Date");

            dgvRecords.Columns["PatientId"]!.Visible = false;
            dgvRecords.Columns["DoctorId"]!.Visible = false;

            dgvRecords.SelectionChanged += DgvRecords_SelectionChanged;

            layout.Controls.Add(dgvRecords, 0, 5);


            // LOAD DATABASE DATA

            LoadPatientsAndDoctors();
            LoadRecords();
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


        // CREATE COMBOBOX

        private ComboBox CreateComboBox(int width)
        {
            return new ComboBox
            {
                Width = width,
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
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


        // LOAD PATIENTS AND DOCTORS

        private void LoadPatientsAndDoctors()
        {
            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                var patients = db.Patients
                    .OrderBy(p => p.FullName)
                    .ToList();

                var doctors = db.Doctors
                    .OrderBy(d => d.FullName)
                    .ToList();

                cmbPatient.DataSource = patients;
                cmbPatient.DisplayMember = "FullName";
                cmbPatient.ValueMember = "PatientId";
                cmbPatient.SelectedIndex = -1;

                cmbDoctor.DataSource = doctors;
                cmbDoctor.DisplayMember = "FullName";
                cmbDoctor.ValueMember = "DoctorId";
                cmbDoctor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load patients and doctors.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // LOAD RECORDS

        private void LoadRecords()
        {
            try
            {
                isLoading = true;

                using MedicalDbContext db = new MedicalDbContext();

                var records = db.MedicalRecords
                    .Include(m => m.Patient)
                    .Include(m => m.Doctor)
                    .OrderBy(m => m.MedicalRecordId)
                    .ToList();

                dgvRecords.Rows.Clear();

                foreach (var record in records)
                {
                    dgvRecords.Rows.Add(
                        record.MedicalRecordId,
                        record.PatientId,
                        record.DoctorId,
                        record.Patient.FullName,
                        record.Doctor.FullName,
                        record.Diagnosis,
                        record.Treatment,
                        record.RecordDate.ToShortDateString()
                    );
                }

                lblTotal.Text = records.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load medical records.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }
        }


        // ADD RECORD

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null ||
                cmbDoctor.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show(
                    "Please select a patient, a doctor and enter a diagnosis.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                MedicalRecord record = new MedicalRecord
                {
                    PatientId = Convert.ToInt32(cmbPatient.SelectedValue),
                    DoctorId = Convert.ToInt32(cmbDoctor.SelectedValue),
                    Diagnosis = txtDiagnosis.Text.Trim(),
                    Treatment = txtTreatment.Text.Trim(),
                    RecordDate = dtpDate.Value
                };

                db.MedicalRecords.Add(record);
                db.SaveChanges();

                MessageBox.Show("Medical record added successfully!");

                LoadRecords();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add medical record.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // EDIT RECORD

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a medical record first.");
                return;
            }

            if (cmbPatient.SelectedValue == null ||
                cmbDoctor.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show("Please enter the required information.");
                return;
            }

            try
            {
                int recordId = Convert.ToInt32(
                    dgvRecords.SelectedRows[0].Cells["ID"].Value);

                using MedicalDbContext db = new MedicalDbContext();

                MedicalRecord? record = db.MedicalRecords
                    .FirstOrDefault(m => m.MedicalRecordId == recordId);

                if (record == null)
                {
                    MessageBox.Show("Medical record not found.");
                    return;
                }

                record.PatientId = Convert.ToInt32(cmbPatient.SelectedValue);
                record.DoctorId = Convert.ToInt32(cmbDoctor.SelectedValue);
                record.Diagnosis = txtDiagnosis.Text.Trim();
                record.Treatment = txtTreatment.Text.Trim();
                record.RecordDate = dtpDate.Value;

                db.SaveChanges();

                MessageBox.Show("Medical record updated successfully!");

                LoadRecords();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not update medical record.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // DELETE RECORD

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a medical record first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this medical record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int recordId = Convert.ToInt32(
                    dgvRecords.SelectedRows[0].Cells["ID"].Value);

                using MedicalDbContext db = new MedicalDbContext();

                MedicalRecord? record = db.MedicalRecords
                    .FirstOrDefault(m => m.MedicalRecordId == recordId);

                if (record == null)
                {
                    MessageBox.Show("Medical record not found.");
                    return;
                }

                db.MedicalRecords.Remove(record);
                db.SaveChanges();

                MessageBox.Show("Medical record deleted successfully!");

                LoadRecords();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not delete medical record.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // VIEW RECORD

        private void BtnView_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a medical record first.");
                return;
            }

            DataGridViewRow row = dgvRecords.SelectedRows[0];

            string details =
                "Record ID: " + row.Cells["ID"].Value + "\n" +
                "Patient Name: " + row.Cells["Patient"].Value + "\n" +
                "Doctor Name: " + row.Cells["Doctor"].Value + "\n" +
                "Diagnosis: " + row.Cells["Diagnosis"].Value + "\n" +
                "Treatment: " + row.Cells["Treatment"].Value + "\n" +
                "Record Date: " + row.Cells["Date"].Value;

            MessageBox.Show(
                details,
                "Medical Record Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }


        // SEARCH RECORDS

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            foreach (DataGridViewRow row in dgvRecords.Rows)
            {
                string patient =
                    row.Cells["Patient"].Value?.ToString() ?? "";

                string doctor =
                    row.Cells["Doctor"].Value?.ToString() ?? "";

                string diagnosis =
                    row.Cells["Diagnosis"].Value?.ToString() ?? "";

                string treatment =
                    row.Cells["Treatment"].Value?.ToString() ?? "";

                row.Visible =
                    patient.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    doctor.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    diagnosis.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    treatment.Contains(search, StringComparison.OrdinalIgnoreCase);
            }
        }


        // SELECT RECORD

        private void DgvRecords_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoading || dgvRecords.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvRecords.SelectedRows[0];

            if (row.IsNewRow)
                return;

            cmbPatient.SelectedValue =
                Convert.ToInt32(row.Cells["PatientId"].Value);

            cmbDoctor.SelectedValue =
                Convert.ToInt32(row.Cells["DoctorId"].Value);

            txtDiagnosis.Text =
                row.Cells["Diagnosis"].Value?.ToString() ?? "";

            txtTreatment.Text =
                row.Cells["Treatment"].Value?.ToString() ?? "";

            if (DateTime.TryParse(
                row.Cells["Date"].Value?.ToString(),
                out DateTime date))
            {
                dtpDate.Value = date;
            }
        }


        // CLEAR FIELDS

        private void ClearFields()
        {
            cmbPatient.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;

            txtDiagnosis.Clear();
            txtTreatment.Clear();

            dtpDate.Value = DateTime.Today;

            dgvRecords.ClearSelection();
        }


        // NAVIGATION

        private void OpenForm(Form form)
        {
            Hide();

            form.FormClosed += (s, e) =>
            {
                Show();
            };

            form.Show();
        }


        private void MedicalRecordsForm_Load(object sender, EventArgs e)
        {
        }
    }
}