using System;
using System.Drawing;
using System.Windows.Forms;
using AutomatedPatientDoctorSystem;
using AutomatedPatientDoctorSystem.Controls;

namespace AutomatedPatientDoctorSystem.Forms
{
    public partial class AppointmentsForm : Form
    {
        private DataGridView dgvAppointments;
        private TextBox txtPatient;
        private TextBox txtDoctor;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpTime;
        private Label lblTotal;

        private readonly Color darkColor = Color.FromArgb(38, 70, 70);
        private readonly Color accentColor = Color.SteelBlue;
        private readonly Color backgroundColor = Color.FromArgb(245, 247, 248);

        public AppointmentsForm()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            this.Controls.Clear();

            this.Text = "Appointments";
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

            sidebar.MedicalRecordsClicked += (s, e) =>
                OpenForm(new MedicalRecordsForm());

            sidebar.PaymentsClicked += (s, e) =>
                OpenForm(new PaymentsForm());

            sidebar.ReportsClicked += (s, e) =>
                OpenForm(new ReportsForm());

            root.Controls.Add(sidebar, 0, 0);

            // MAIN CONTENT
            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backgroundColor,
                Padding = new Padding(25),
                Margin = new Padding(0)
            };

            root.Controls.Add(mainPanel, 1, 0);

            // CONTENT LAYOUT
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
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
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
                Text = "Appointments Management",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = darkColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            Label lblSubtitle = new Label
            {
                Text = "Manage patient appointments and schedules",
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
                Text = "Total Appointments",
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

            // APPOINTMENT INPUT PANEL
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
                Text = "Add New Appointment",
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
                AutoSize = false,
                WrapContents = false,
                AutoScroll = true,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            fieldsPanel.Width = formPanel.ClientSize.Width - 35;

            formPanel.Controls.Add(fieldsPanel);

            txtPatient = CreateTextBox(165);
            txtDoctor = CreateTextBox(165);

            dtpDate = new DateTimePicker
            {
                Width = 145,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9)
            };

            dtpTime = new DateTimePicker
            {
                Width = 130,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Font = new Font("Segoe UI", 9)
            };

            cmbStatus = new ComboBox
            {
                Width = 125,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            cmbStatus.Items.AddRange(new object[]
            {
                "Scheduled",
                "Completed",
                "Cancelled"
            });

            cmbStatus.SelectedIndex = 0;

            fieldsPanel.Controls.Add(
                CreateField("Patient Name", txtPatient, 180));

            fieldsPanel.Controls.Add(
                CreateField("Doctor Name", txtDoctor, 180));

            fieldsPanel.Controls.Add(
                CreateField("Appointment Date", dtpDate, 160));

            fieldsPanel.Controls.Add(
                CreateField("Appointment Time", dtpTime, 145));

            fieldsPanel.Controls.Add(
                CreateField("Status", cmbStatus, 140));

            // BUTTONS
            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel
            {
                Location = new Point(12, 125),
                AutoSize = true,
                WrapContents = false
            };

            Button btnAdd = CreateButton("Add Appointment", 155);
            btnAdd.Click += BtnAdd_Click;

            Button btnClear = CreateButton("Clear", 95);
            btnClear.BackColor = Color.Gray;
            btnClear.Click += (s, e) => ClearFields();

            Button btnDelete = CreateButton("Delete Selected", 145);
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.Click += BtnDelete_Click;

            buttonsPanel.Controls.Add(btnAdd);
            buttonsPanel.Controls.Add(btnClear);
            buttonsPanel.Controls.Add(btnDelete);

            formPanel.Controls.Add(buttonsPanel);

            // SEARCH TITLE
            Label lblSearch = new Label
            {
                Text = "Search Appointments",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = darkColor,
                AutoSize = true,
                Anchor = AnchorStyles.Left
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

            // APPOINTMENTS TABLE
            dgvAppointments = new DataGridView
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

            dgvAppointments.RowTemplate.Height = 38;

            dgvAppointments.ColumnHeadersDefaultCellStyle.BackColor = darkColor;
            dgvAppointments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAppointments.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvAppointments.Columns.Add("Patient", "Patient Name");
            dgvAppointments.Columns.Add("Doctor", "Doctor Name");
            dgvAppointments.Columns.Add("Date", "Date");
            dgvAppointments.Columns.Add("Time", "Time");
            dgvAppointments.Columns.Add("Status", "Status");

            layout.Controls.Add(dgvAppointments, 0, 5);
        }

        private TextBox CreateTextBox(int width)
        {
            return new TextBox
            {
                Width = width,
                Font = new Font("Segoe UI", 9)
            };
        }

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
                Margin = new Padding(0, 0, 10, 0)
            };
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatient.Text) ||
                string.IsNullOrWhiteSpace(txtDoctor.Text))
            {
                MessageBox.Show(
                    "Please enter patient and doctor names.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            dgvAppointments.Rows.Add(
                txtPatient.Text,
                txtDoctor.Text,
                dtpDate.Value.ToShortDateString(),
                dtpTime.Value.ToShortTimeString(),
                cmbStatus.Text
            );

            UpdateTotal();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appointment first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this appointment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                dgvAppointments.Rows.Remove(
                    dgvAppointments.SelectedRows[0]);

                UpdateTotal();
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            foreach (DataGridViewRow row in dgvAppointments.Rows)
            {
                string patient =
                    row.Cells["Patient"].Value?.ToString() ?? "";

                string doctor =
                    row.Cells["Doctor"].Value?.ToString() ?? "";

                row.Visible =
                    patient.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    doctor.Contains(search, StringComparison.OrdinalIgnoreCase);
            }
        }

        private void ClearFields()
        {
            txtPatient.Clear();
            txtDoctor.Clear();
            cmbStatus.SelectedIndex = 0;
            dtpDate.Value = DateTime.Today;
            dtpTime.Value = DateTime.Now;
        }

        private void UpdateTotal()
        {
            lblTotal.Text = dgvAppointments.Rows.Count.ToString();
        }

        private void OpenForm(Form form)
        {
            this.Hide();

            form.FormClosed += (s, e) =>
            {
                this.Show();
            };

            form.Show();
        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
        }
    }
}