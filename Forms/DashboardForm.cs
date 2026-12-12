using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using AutomatedPatientDoctorSystem.Data;
using AutomatedPatientDoctorSystem.Controls;
using AutomatedPatientDoctorSystem.Forms;

namespace AutomatedPatientDoctorSystem
{
    public partial class DashboardForm : Form
    {
        private readonly Color darkColor =
            Color.FromArgb(38, 70, 70);

        private readonly Color accentColor =
            Color.SteelBlue;

        private readonly Color backgroundColor =
            Color.FromArgb(245, 247, 248);

        private Label lblDashboardPatientsCount;
        private Label lblDoctorsCount;
        private Label lblAppointmentsCount;
        private Label lblVisitsCount;

        private DataGridView dgvDashboardAppointments;

        public DashboardForm()
        {
            InitializeComponent();
            BuildDashboard();
            LoadDashboardData();
        }

        private void BuildDashboard()
        {
            Controls.Clear();

            Text = "Medical Care - Dashboard";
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
            {
                // Already on Dashboard
            };

            sidebar.PatientsClicked += (s, e) =>
                OpenForm(new PatientsForm());

            sidebar.DoctorsClicked += (s, e) =>
                OpenForm(new DoctorsForm());

            sidebar.AppointmentsClicked += (s, e) =>
                OpenForm(new AppointmentsForm());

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
                Padding = new Padding(25)
            };

            root.Controls.Add(mainPanel, 1, 0);

            // MAIN LAYOUT
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = backgroundColor,
                Margin = new Padding(0)
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 90));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 125));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 165));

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
                Text = "Dashboard",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = darkColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };

            Label lblSubtitle = new Label
            {
                Text = "Welcome to Medical Care Management System",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };

            header.Controls.Add(lblTitle, 0, 0);
            header.Controls.Add(lblSubtitle, 0, 1);

            layout.Controls.Add(header, 0, 0);

            // STATISTICS CARDS
            TableLayoutPanel cardsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = backgroundColor,
                Margin = new Padding(0)
            };

            for (int i = 0; i < 4; i++)
            {
                cardsLayout.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));
            }

            cardsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Panel card1 = CreateStatCard(
                "Total Patients",
                "0",
                out lblDashboardPatientsCount);

            Panel card2 = CreateStatCard(
                "Total Doctors",
                "0",
                out lblDoctorsCount);

            Panel card3 = CreateStatCard(
                "Appointments",
                "0",
                out lblAppointmentsCount);

            Panel card4 = CreateStatCard(
                "Today's Visits",
                "0",
                out lblVisitsCount);

            cardsLayout.Controls.Add(card1, 0, 0);
            cardsLayout.Controls.Add(card2, 1, 0);
            cardsLayout.Controls.Add(card3, 2, 0);
            cardsLayout.Controls.Add(card4, 3, 0);

            layout.Controls.Add(cardsLayout, 0, 1);

            // QUICK ACTIONS
            Panel quickPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(15)
            };

            layout.Controls.Add(quickPanel, 0, 2);

            Label lblQuickTitle = new Label
            {
                Text = "Quick Actions",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(12, 8)
            };

            quickPanel.Controls.Add(lblQuickTitle);

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Location = new Point(12, 55),
                Height = 55,
                Width = 850,
                WrapContents = false,
                AutoScroll = true
            };

            Button btnAddPatient =
                CreateActionButton("Add Patient", 160);

            btnAddPatient.Click += (s, e) =>
                OpenForm(new PatientsForm());

            Button btnAddDoctor =
                CreateActionButton("Add Doctor", 160);

            btnAddDoctor.Click += (s, e) =>
                OpenForm(new DoctorsForm());

            Button btnBookAppointment =
                CreateActionButton("Book Appointment", 180);

            btnBookAppointment.Click += (s, e) =>
                OpenForm(new AppointmentsForm());

            actions.Controls.Add(btnAddPatient);
            actions.Controls.Add(btnAddDoctor);
            actions.Controls.Add(btnBookAppointment);

            quickPanel.Controls.Add(actions);

            // UPCOMING APPOINTMENTS TITLE
            Label lblUpcoming = new Label
            {
                Text = "Upcoming Appointments",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };

            layout.Controls.Add(lblUpcoming, 0, 3);

            // APPOINTMENTS TABLE
            dgvDashboardAppointments = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 10)
            };

            dgvDashboardAppointments.RowTemplate.Height = 38;

            dgvDashboardAppointments.ColumnHeadersDefaultCellStyle.BackColor =
                darkColor;

            dgvDashboardAppointments.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvDashboardAppointments.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvDashboardAppointments.Columns.Add(
                "Patient", "Patient Name");

            dgvDashboardAppointments.Columns.Add(
                "Doctor", "Doctor Name");

            dgvDashboardAppointments.Columns.Add(
                "Date", "Date");

            dgvDashboardAppointments.Columns.Add(
                "Time", "Time");

            dgvDashboardAppointments.Columns.Add(
                "Status", "Status");

            layout.Controls.Add(dgvDashboardAppointments, 0, 4);
        }

        // LOAD REAL DATA FROM SQL SERVER
        private void LoadDashboardData()
        {
            try
            {
                using (MedicalDbContext db = new MedicalDbContext())
                {
                    // TOTAL PATIENTS
                    lblDashboardPatientsCount.Text =
                        db.Patients.Count().ToString();

                    // TOTAL DOCTORS
                    lblDoctorsCount.Text =
                        db.Doctors.Count().ToString();

                    // TOTAL APPOINTMENTS
                    lblAppointmentsCount.Text =
                        db.Appointments.Count().ToString();

                    // TODAY'S VISITS
                    lblVisitsCount.Text = db.Appointments
                        .Count(a =>
                            a.AppointmentDate.Date == DateTime.Today)
                        .ToString();

                    // UPCOMING APPOINTMENTS
                    dgvDashboardAppointments.Rows.Clear();

                    var upcomingAppointments = db.Appointments
                        .Include(a => a.Patient)
                        .Include(a => a.Doctor)
                        .Where(a =>
                            a.AppointmentDate.Date >= DateTime.Today)
                        .OrderBy(a => a.AppointmentDate)
                        .ThenBy(a => a.AppointmentTime)
                        .Take(10)
                        .ToList();

                    foreach (var appointment in upcomingAppointments)
                    {
                        dgvDashboardAppointments.Rows.Add(
                            appointment.Patient?.FullName ?? "Unknown",
                            appointment.Doctor?.FullName ?? "Unknown",
                            appointment.AppointmentDate.ToString("dd/MM/yyyy"),
                            appointment.AppointmentTime.ToString(@"hh\:mm"),
                            appointment.Status
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load dashboard data from the database.\n\n"
                    + ex.Message,
                    "Dashboard Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // STATISTICS CARD
        private Panel CreateStatCard(
            string title,
            string value,
            out Label valueLabel)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5, 5, 12, 5)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(18, 15),
                AutoSize = true
            };

            valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 27, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(18, 45),
                AutoSize = true
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);

            return card;
        }

        // QUICK ACTION BUTTON
        private Button CreateActionButton(string text, int width)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = 42,
                BackColor = accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 15, 0)
            };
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

        // EXISTING DESIGNER EVENT HANDLERS
        private void DashboardForm_Load(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
        }

        private void button6_Click(object sender, EventArgs e)
        {
        }

        private void lblPatientsTitle_Click(object sender, EventArgs e)
        {
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblSystemName_Click(object sender, EventArgs e)
        {
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
        }
    }
}