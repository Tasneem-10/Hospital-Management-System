using System;
using System.Drawing;
using System.Windows.Forms;
using AutomatedPatientDoctorSystem;
using AutomatedPatientDoctorSystem.Controls;

namespace AutomatedPatientDoctorSystem.Forms
{
    public partial class MedicalRecordsForm : Form
    {
        private TextBox txtPatient = null!;
        private TextBox txtDoctor = null!;
        private TextBox txtDiagnosis = null!;
        private TextBox txtTreatment = null!;
        private TextBox txtSearch = null!;

        private DateTimePicker dtpDate = null!;

        private DataGridView dgvRecords = null!;
        private Label lblTotal = null!;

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

        private void BuildInterface()
        {
            this.Controls.Clear();

            this.Text = "Medical Records";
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

            layout.RowStyles.Clear();

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));  // Header
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115)); // Statistics
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 205)); // Form
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));  // Search title
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));  // Search box
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Table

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
                Text = "Medical Records Management",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = darkColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            Label lblSubtitle = new Label
            {
                Text = "Manage patient medical records, diagnoses and treatments",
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
                Width = formPanel.ClientSize.Width - 35,
                WrapContents = false,
                AutoScroll = true,
                Anchor = AnchorStyles.Top |
              AnchorStyles.Left |
              AnchorStyles.Right
            };

            formPanel.Controls.Add(fieldsPanel);

            txtPatient = CreateTextBox(150);
            txtDoctor = CreateTextBox(150);
            txtDiagnosis = CreateTextBox(170);
            txtTreatment = CreateTextBox(170);

            dtpDate = new DateTimePicker
            {
                Width = 140,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9)
            };

            fieldsPanel.Controls.Add(
                CreateField("Patient Name", txtPatient, 165));

            fieldsPanel.Controls.Add(
                CreateField("Doctor Name", txtDoctor, 165));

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

            // MEDICAL RECORDS TABLE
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
            dgvRecords.Columns.Add("Patient", "Patient Name");
            dgvRecords.Columns.Add("Doctor", "Doctor Name");
            dgvRecords.Columns.Add("Diagnosis", "Diagnosis");
            dgvRecords.Columns.Add("Treatment", "Treatment");
            dgvRecords.Columns.Add("Date", "Record Date");

            dgvRecords.SelectionChanged += DgvRecords_SelectionChanged;

            layout.Controls.Add(dgvRecords, 0, 5);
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

        // ADD RECORD
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatient.Text) ||
                string.IsNullOrWhiteSpace(txtDoctor.Text) ||
                string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show(
                    "Please enter patient name, doctor name and diagnosis.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            dgvRecords.Rows.Add(
                dgvRecords.Rows.Count + 1,
                txtPatient.Text,
                txtDoctor.Text,
                txtDiagnosis.Text,
                txtTreatment.Text,
                dtpDate.Value.ToShortDateString()
            );

            UpdateTotal();
            ClearFields();

            MessageBox.Show("Medical record added successfully!");
        }

        // EDIT RECORD
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a medical record first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPatient.Text) ||
                string.IsNullOrWhiteSpace(txtDoctor.Text) ||
                string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show("Please enter the required information.");
                return;
            }

            DataGridViewRow row = dgvRecords.SelectedRows[0];

            row.Cells["Patient"].Value = txtPatient.Text;
            row.Cells["Doctor"].Value = txtDoctor.Text;
            row.Cells["Diagnosis"].Value = txtDiagnosis.Text;
            row.Cells["Treatment"].Value = txtTreatment.Text;
            row.Cells["Date"].Value = dtpDate.Value.ToShortDateString();

            MessageBox.Show("Medical record updated successfully!");

            ClearFields();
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

            if (result == DialogResult.Yes)
            {
                dgvRecords.Rows.Remove(
                    dgvRecords.SelectedRows[0]);

                UpdateTotal();
                ClearFields();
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

                row.Visible =
                    patient.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    doctor.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    diagnosis.Contains(search, StringComparison.OrdinalIgnoreCase);
            }
        }

        // SELECT RECORD
        private void DgvRecords_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvRecords.SelectedRows[0];

            if (row.IsNewRow)
                return;

            txtPatient.Text =
                row.Cells["Patient"].Value?.ToString() ?? "";

            txtDoctor.Text =
                row.Cells["Doctor"].Value?.ToString() ?? "";

            txtDiagnosis.Text =
                row.Cells["Diagnosis"].Value?.ToString() ?? "";

            txtTreatment.Text =
                row.Cells["Treatment"].Value?.ToString() ?? "";

            if (DateTime.TryParse(
                row.Cells["Date"].Value?.ToString(), out DateTime date))
            {
                dtpDate.Value = date;
            }
        }

        // UPDATE TOTAL
        private void UpdateTotal()
        {
            lblTotal.Text = dgvRecords.Rows.Count.ToString();
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txtPatient.Clear();
            txtDoctor.Clear();
            txtDiagnosis.Clear();
            txtTreatment.Clear();

            dtpDate.Value = DateTime.Today;

            dgvRecords.ClearSelection();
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

        private void MedicalRecordsForm_Load(object sender, EventArgs e)
        {
        }
    }
}