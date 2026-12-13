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
    public partial class AppointmentsForm : Form
    {
        private DataGridView dgvAppointments;

        private ComboBox cmbPatient;
        private ComboBox cmbDoctor;
        private ComboBox cmbStatus;

        private TextBox txtSearch;
        private CheckBox chkUpcomingOnly;

        private DateTimePicker dtpDate;
        private DateTimePicker dtpTime;

        private Label lblTotal;

        private readonly Color darkColor =
            Color.FromArgb(38, 70, 70);

        private readonly Color accentColor =
            Color.SteelBlue;

        private readonly Color backgroundColor =
            Color.FromArgb(245, 247, 248);


        // CONSTRUCTOR
        public AppointmentsForm()
        {
            InitializeComponent();

            BuildInterface();

            LoadPatientsAndDoctors();

            LoadAppointments();
        }


        // BUILD INTERFACE
        private void BuildInterface()
        {
            Controls.Clear();

            Text = "Appointments";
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

            sidebar.MedicalRecordsClicked += (s, e) =>
                OpenForm(new MedicalRecordsForm());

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

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 105));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 115));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 190));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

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


            // APPOINTMENT FORM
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


            // PATIENT COMBOBOX
            cmbPatient = new ComboBox
            {
                Width = 165,
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };


            // DOCTOR COMBOBOX
            cmbDoctor = new ComboBox
            {
                Width = 165,
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };


            // DATE
            dtpDate = new DateTimePicker
            {
                Width = 145,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9)
            };


            // TIME
            dtpTime = new DateTimePicker
            {
                Width = 130,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Font = new Font("Segoe UI", 9)
            };


            // STATUS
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
                "Cancelled",
                "Pending"

            });

            cmbStatus.SelectedIndex = 0;


            fieldsPanel.Controls.Add(
                CreateField("Patient Name", cmbPatient, 180));

            fieldsPanel.Controls.Add(
                CreateField("Doctor Name", cmbDoctor, 180));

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

            Button btnEdit = CreateButton("Edit Appointment", 155);
            btnEdit.BackColor = Color.DarkOrange;
            btnEdit.Click += BtnEdit_Click;

            Button btnClear = CreateButton("Clear", 95);
            btnClear.BackColor = Color.Gray;
            btnClear.Click += (s, e) => ClearFields();

            Button btnDelete = CreateButton("Delete Selected", 145);
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.Click += BtnDelete_Click;

            buttonsPanel.Controls.Add(btnAdd);
            buttonsPanel.Controls.Add(btnEdit);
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


            // SEARCH BOX AND FILTERS
            Panel searchPanel = new Panel
            {
                Dock = DockStyle.Fill
            };

            GroupBox searchGroup = new GroupBox
            {
                Text = "Search & Filters",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = darkColor
            };

            txtSearch = new TextBox
            {
                Width = 300,
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, 25)
            };

            txtSearch.TextChanged += TxtSearch_TextChanged;

            chkUpcomingOnly = new CheckBox
            {
                Text = "Upcoming Appointments Only",
                AutoSize = true,
                Location = new Point(325, 27),
                Font = new Font("Segoe UI", 9),
                ForeColor = darkColor
            };

            chkUpcomingOnly.CheckedChanged += (s, e) => ApplySearch();

            searchGroup.Controls.Add(txtSearch);
            searchGroup.Controls.Add(chkUpcomingOnly);
            searchPanel.Controls.Add(searchGroup);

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

            dgvAppointments.DefaultCellStyle.ForeColor = Color.Black;
            dgvAppointments.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvAppointments.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dgvAppointments.RowsDefaultCellStyle.BackColor = Color.White;

            dgvAppointments.ColumnHeadersDefaultCellStyle.BackColor =
                darkColor;

            dgvAppointments.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvAppointments.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);


            // HIDDEN ID COLUMN
            dgvAppointments.Columns.Add("ID", "Appointment ID");
            dgvAppointments.Columns["ID"].Visible = false;

            dgvAppointments.Columns.Add("Patient", "Patient Name");
            dgvAppointments.Columns.Add("Doctor", "Doctor Name");
            dgvAppointments.Columns.Add("Date", "Date");
            dgvAppointments.Columns.Add("Time", "Time");
            dgvAppointments.Columns.Add("Status", "Status");

            dgvAppointments.SelectionChanged +=
                DgvAppointments_SelectionChanged;

            layout.Controls.Add(dgvAppointments, 0, 5);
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
                Margin = new Padding(0, 0, 10, 0)
            };
        }


        // LOAD PATIENTS AND DOCTORS
        private void LoadPatientsAndDoctors()
        {
            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                var patients = db.Patients
                    .AsNoTracking()
                    .Select(p => new
                    {
                        p.PatientId,
                        p.FullName
                    })
                    .ToList();

                cmbPatient.DataSource = patients;
                cmbPatient.DisplayMember = "FullName";
                cmbPatient.ValueMember = "PatientId";


                var doctors = db.Doctors
                    .AsNoTracking()
                    .Select(d => new
                    {
                        d.DoctorId,
                        d.FullName
                    })
                    .ToList();

                cmbDoctor.DataSource = doctors;
                cmbDoctor.DisplayMember = "FullName";
                cmbDoctor.ValueMember = "DoctorId";


                if (patients.Count == 0 || doctors.Count == 0)
                {
                    MessageBox.Show(
                        "You must add at least one patient and one doctor before creating an appointment.",
                        "Missing Data",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load patients and doctors.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // LOAD APPOINTMENTS
        private void LoadAppointments()
        {
            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                var appointments = db.Appointments
                    .AsNoTracking()
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .OrderBy(a => a.AppointmentDate)
                    .ToList();

                dgvAppointments.Rows.Clear();

                foreach (var appointment in appointments)
                {
                    dgvAppointments.Rows.Add(
                        appointment.AppointmentId,
                        appointment.Patient.FullName,
                        appointment.Doctor.FullName,
                        appointment.AppointmentDate.ToShortDateString(),
                        DateTime.Today.Add(appointment.AppointmentTime)
                            .ToString("hh:mm tt"),
                        appointment.Status
                    );
                }

                UpdateTotal();
                ApplySearch();

                dgvAppointments.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load appointments.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // ADD APPOINTMENT
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null ||
                cmbDoctor.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please add a patient and a doctor first.");

                return;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select appointment status.");
                return;
            }

            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                int patientId = Convert.ToInt32(
                    cmbPatient.SelectedValue);

                int doctorId = Convert.ToInt32(
                    cmbDoctor.SelectedValue);

                Appointment appointment = new Appointment
                {
                    PatientId = patientId,
                    DoctorId = doctorId,
                    AppointmentDate = dtpDate.Value.Date,
                    AppointmentTime = dtpTime.Value.TimeOfDay,
                    Status = cmbStatus.Text
                };

                db.Appointments.Add(appointment);

                db.SaveChanges();

                LoadAppointments();

                ClearFields();

                MessageBox.Show(
                    "Appointment added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add appointment.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // EDIT APPOINTMENT
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an appointment to edit.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cmbPatient.SelectedValue == null ||
                cmbDoctor.SelectedValue == null ||
                cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all appointment fields.");
                return;
            }

            int appointmentId = Convert.ToInt32(
                dgvAppointments.SelectedRows[0].Cells["ID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this appointment?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                Appointment? appointment = db.Appointments.Find(appointmentId);

                if (appointment == null)
                {
                    MessageBox.Show("Appointment not found.");
                    LoadAppointments();
                    return;
                }

                appointment.PatientId = Convert.ToInt32(cmbPatient.SelectedValue);
                appointment.DoctorId = Convert.ToInt32(cmbDoctor.SelectedValue);
                appointment.AppointmentDate = dtpDate.Value.Date;
                appointment.AppointmentTime = dtpTime.Value.TimeOfDay;
                appointment.Status = cmbStatus.Text;

                db.SaveChanges();

                LoadAppointments();
                ClearFields();

                MessageBox.Show(
                    "Appointment updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not update appointment.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // DELETE APPOINTMENT
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an appointment first.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this appointment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            int appointmentId = Convert.ToInt32(
                dgvAppointments.SelectedRows[0]
                    .Cells["ID"].Value);

            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                Appointment? appointment =
                    db.Appointments.Find(appointmentId);

                if (appointment == null)
                {
                    MessageBox.Show("Appointment not found.");
                    LoadAppointments();
                    return;
                }

                db.Appointments.Remove(appointment);

                db.SaveChanges();

                LoadAppointments();

                ClearFields();

                MessageBox.Show(
                    "Appointment deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not delete appointment.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // SEARCH APPOINTMENTS
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            if (dgvAppointments == null || txtSearch == null)
                return;

            string search = txtSearch.Text.Trim();

            foreach (DataGridViewRow row in dgvAppointments.Rows)
            {
                string patient =
                    row.Cells["Patient"].Value?.ToString() ?? "";

                string doctor =
                    row.Cells["Doctor"].Value?.ToString() ?? "";

                string status =
                    row.Cells["Status"].Value?.ToString() ?? "";

                string date =
                    row.Cells["Date"].Value?.ToString() ?? "";

                bool matchesSearch =
                    patient.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    doctor.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    status.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    date.Contains(search, StringComparison.OrdinalIgnoreCase);

                bool isUpcoming =
                    DateTime.TryParse(date, out DateTime appointmentDate) &&
                    appointmentDate.Date >= DateTime.Today;

                bool matchesUpcomingFilter =
                    chkUpcomingOnly == null ||
                    !chkUpcomingOnly.Checked ||
                    isUpcoming;

                row.Visible = matchesSearch && matchesUpcomingFilter;
            }
        }


        // SELECT APPOINTMENT
        private void DgvAppointments_SelectionChanged(
            object? sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
                return;

            DataGridViewRow row =
                dgvAppointments.SelectedRows[0];

            string patientName =
                row.Cells["Patient"].Value?.ToString() ?? "";

            string doctorName =
                row.Cells["Doctor"].Value?.ToString() ?? "";

            for (int i = 0; i < cmbPatient.Items.Count; i++)
            {
                cmbPatient.SelectedIndex = i;

                if (cmbPatient.Text == patientName)
                    break;
            }

            for (int i = 0; i < cmbDoctor.Items.Count; i++)
            {
                cmbDoctor.SelectedIndex = i;

                if (cmbDoctor.Text == doctorName)
                    break;
            }

            if (DateTime.TryParse(
                row.Cells["Date"].Value?.ToString(),
                out DateTime date))
            {
                dtpDate.Value = date;
            }

            if (DateTime.TryParse(
                row.Cells["Time"].Value?.ToString(),
                out DateTime time))
            {
                dtpTime.Value = time;
            }

            string status =
                row.Cells["Status"].Value?.ToString() ?? "";

            if (cmbStatus.Items.Contains(status))
                cmbStatus.SelectedItem = status;
        }


        // CLEAR FIELDS
        private void ClearFields()
        {
            if (cmbPatient.Items.Count > 0)
                cmbPatient.SelectedIndex = 0;

            if (cmbDoctor.Items.Count > 0)
                cmbDoctor.SelectedIndex = 0;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            dtpDate.Value = DateTime.Today;

            dtpTime.Value = DateTime.Now;

            dgvAppointments.ClearSelection();
        }


        // UPDATE TOTAL
        private void UpdateTotal()
        {
            lblTotal.Text =
                dgvAppointments.Rows.Count.ToString();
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


        // EXISTING DESIGNER EVENT
        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
        }
    }
}