using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

using AutomatedPatientDoctorSystem;
using AutomatedPatientDoctorSystem.Controls;
using AutomatedPatientDoctorSystem.Data;
using AutomatedPatientDoctorSystem.Models;

namespace AutomatedPatientDoctorSystem.Forms
{
    public partial class ReportsForm : Form
    {
        private readonly Color darkColor =
            Color.FromArgb(38, 70, 70);

        private readonly Color accentColor =
            Color.SteelBlue;

        private readonly Color backgroundColor =
            Color.FromArgb(245, 247, 248);

        private ComboBox cmbReportType = null!;
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private DataGridView dgvReport = null!;
        private Label lblTotalRecords = null!;
        private Label lblReportStatus = null!;

        public ReportsForm()
        {
            InitializeComponent();
            BuildInterface();
        }

        // BUILD INTERFACE

        private void BuildInterface()
        {
            Controls.Clear();

            Text = "Reports";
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

            sidebar.MedicalRecordsClicked += (s, e) =>
                OpenForm(new MedicalRecordsForm());

            sidebar.PaymentsClicked += (s, e) =>
                OpenForm(new PaymentsForm());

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
                RowCount = 5,
                BackColor = backgroundColor,
                Margin = new Padding(0)
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 90));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 115));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 125));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42));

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
                Margin = new Padding(0)
            };

            header.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            header.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 25));

            Label lblTitle = new Label
            {
                Text = "Reports Management",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = darkColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            Label lblSubtitle = new Label
            {
                Text = "Generate and review system reports",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };

            header.Controls.Add(lblTitle, 0, 0);
            header.Controls.Add(lblSubtitle, 0, 1);

            layout.Controls.Add(header, 0, 0);

            // SUMMARY CARD

            Panel cardContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 3, 0, 3)
            };

            Panel card = new Panel
            {
                Size = new Size(310, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(0, 3)
            };

            Label lblCardTitle = new Label
            {
                Text = "Total Records",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(18, 12),
                AutoSize = true
            };

            lblTotalRecords = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(18, 40),
                AutoSize = true
            };

            card.Controls.Add(lblCardTitle);
            card.Controls.Add(lblTotalRecords);

            cardContainer.Controls.Add(card);

            layout.Controls.Add(cardContainer, 0, 1);

            // REPORT FILTERS

            Panel filterPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(15)
            };

            layout.Controls.Add(filterPanel, 0, 2);

            Label lblFilterTitle = new Label
            {
                Text = "Report Filters",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = darkColor,
                Location = new Point(12, 8),
                AutoSize = true
            };

            filterPanel.Controls.Add(lblFilterTitle);

            // REPORT TYPE

            filterPanel.Controls.Add(
                CreateFilterLabel("Report Type", 12, 48));

            cmbReportType = new ComboBox
            {
                Location = new Point(12, 72),
                Width = 190,
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbReportType.Items.AddRange(new object[]
            {
                "Patients",
                "Doctors",
                "Appointments",
                "Medical Records",
                "Payments",
                "Appointments per Doctor",
                "Monthly Payments"
            });

            cmbReportType.SelectedIndex = 0;

            filterPanel.Controls.Add(cmbReportType);

            // FROM DATE

            filterPanel.Controls.Add(
                CreateFilterLabel("From Date", 225, 48));

            dtpFrom = new DateTimePicker
            {
                Location = new Point(225, 72),
                Width = 150,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9),
                Value = DateTime.Today.AddMonths(-1)
            };

            filterPanel.Controls.Add(dtpFrom);

            // TO DATE

            filterPanel.Controls.Add(
                CreateFilterLabel("To Date", 400, 48));

            dtpTo = new DateTimePicker
            {
                Location = new Point(400, 72),
                Width = 150,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9)
            };

            filterPanel.Controls.Add(dtpTo);

            // GENERATE BUTTON

            Button btnGenerate = CreateButton(
                "Generate Report", 145);

            btnGenerate.Location = new Point(580, 70);
            btnGenerate.Click += BtnGenerate_Click;

            filterPanel.Controls.Add(btnGenerate);

            // EXPORT BUTTON

            Button btnExport = CreateButton(
                "Export CSV", 120);

            btnExport.Location = new Point(735, 70);
            btnExport.BackColor = darkColor;
            btnExport.Click += BtnExport_Click;

            filterPanel.Controls.Add(btnExport);

            // REPORT STATUS

            lblReportStatus = new Label
            {
                Text = "Choose a report type and date range, then click Generate Report.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };

            layout.Controls.Add(lblReportStatus, 0, 3);

            // REPORT GRID

            dgvReport = new DataGridView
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

            dgvReport.ColumnHeadersHeight = 38;
            dgvReport.RowTemplate.Height = 34;

            dgvReport.DefaultCellStyle.ForeColor = Color.Black;
            dgvReport.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvReport.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dgvReport.RowsDefaultCellStyle.BackColor = Color.White;

            dgvReport.ColumnHeadersDefaultCellStyle.BackColor =
                darkColor;

            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvReport.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            layout.Controls.Add(dgvReport, 0, 4);

            ConfigureReportColumns();
        }

        // CREATE FILTER LABEL

        private Label CreateFilterLabel(
            string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = darkColor
            };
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
                Cursor = Cursors.Hand
            };
        }

        // CONFIGURE REPORT COLUMNS

        private void ConfigureReportColumns()
        {
            dgvReport.Columns.Clear();

            switch (cmbReportType.Text)
            {
                case "Patients":

                    dgvReport.Columns.Add("PatientId", "Patient ID");
                    dgvReport.Columns.Add("FullName", "Patient Name");
                    dgvReport.Columns.Add("Age", "Age");
                    dgvReport.Columns.Add("Gender", "Gender");
                    dgvReport.Columns.Add("Phone", "Phone");
                    dgvReport.Columns.Add("Address", "Address");

                    break;

                case "Doctors":

                    dgvReport.Columns.Add("DoctorId", "Doctor ID");
                    dgvReport.Columns.Add("FullName", "Doctor Name");
                    dgvReport.Columns.Add("Specialization", "Specialization");
                    dgvReport.Columns.Add("Phone", "Phone");

                    break;

                case "Appointments":

                    dgvReport.Columns.Add("AppointmentId", "Appointment ID");
                    dgvReport.Columns.Add("Patient", "Patient Name");
                    dgvReport.Columns.Add("Doctor", "Doctor Name");
                    dgvReport.Columns.Add("Date", "Appointment Date");
                    dgvReport.Columns.Add("Status", "Status");

                    break;

                case "Medical Records":

                    dgvReport.Columns.Add("RecordId", "Record ID");
                    dgvReport.Columns.Add("Patient", "Patient Name");
                    dgvReport.Columns.Add("Doctor", "Doctor Name");
                    dgvReport.Columns.Add("Diagnosis", "Diagnosis");
                    dgvReport.Columns.Add("Treatment", "Treatment");
                    dgvReport.Columns.Add("Date", "Record Date");

                    break;

                case "Payments":

                    dgvReport.Columns.Add("PaymentId", "Payment ID");
                    dgvReport.Columns.Add("Patient", "Patient Name");
                    dgvReport.Columns.Add("Amount", "Amount");
                    dgvReport.Columns.Add("Method", "Payment Method");
                    dgvReport.Columns.Add("Date", "Payment Date");
                    dgvReport.Columns.Add("Status", "Status");

                    break;

                case "Appointments per Doctor":

                    dgvReport.Columns.Add("DoctorName", "Doctor Name");
                    dgvReport.Columns.Add("AppointmentsCount", "Number of Appointments");

                    break;

                case "Monthly Payments":

                    dgvReport.Columns.Add("Year", "Year");
                    dgvReport.Columns.Add("Month", "Month");
                    dgvReport.Columns.Add("TotalPayments", "Total Payments");

                    break;
            }
        }

        // GENERATE REPORT

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "The From Date cannot be later than the To Date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                ConfigureReportColumns();
                dgvReport.Rows.Clear();

                using MedicalDbContext db = new MedicalDbContext();

                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date.AddDays(1);

                switch (cmbReportType.Text)
                {
                    // PATIENTS

                    case "Patients":

                        var patients = db.Patients
                            .AsNoTracking()
                            .OrderBy(p => p.PatientId)
                            .ToList();

                        foreach (var p in patients)
                        {
                            dgvReport.Rows.Add(
                                p.PatientId,
                                p.FullName,
                                p.Age,
                                p.Gender,
                                p.Phone,
                                p.Address
                            );
                        }

                        break;

                    // DOCTORS

                    case "Doctors":

                        var doctors = db.Doctors
                            .AsNoTracking()
                            .OrderBy(d => d.DoctorId)
                            .ToList();

                        foreach (var d in doctors)
                        {
                            dgvReport.Rows.Add(
                                d.DoctorId,
                                d.FullName,
                                d.Specialization,
                                d.Phone
                            );
                        }

                        break;

                    // APPOINTMENTS

                    case "Appointments":

                        var appointments = db.Appointments
                            .AsNoTracking()
                            .Include(a => a.Patient)
                            .Include(a => a.Doctor)
                            .Where(a =>
                                a.AppointmentDate >= fromDate &&
                                a.AppointmentDate < toDate)
                            .OrderBy(a => a.AppointmentDate)
                            .ToList();

                        foreach (var a in appointments)
                        {
                            dgvReport.Rows.Add(
                                a.AppointmentId,
                                a.Patient.FullName,
                                a.Doctor.FullName,
                                a.AppointmentDate.ToString("d"),
                                a.Status
                            );
                        }

                        break;

                    // MEDICAL RECORDS

                    case "Medical Records":

                        var records = db.MedicalRecords
                            .AsNoTracking()
                            .Include(m => m.Patient)
                            .Include(m => m.Doctor)
                            .Where(m =>
                                m.RecordDate >= fromDate &&
                                m.RecordDate < toDate)
                            .OrderBy(m => m.RecordDate)
                            .ToList();

                        foreach (var m in records)
                        {
                            dgvReport.Rows.Add(
                                m.MedicalRecordId,
                                m.Patient.FullName,
                                m.Doctor.FullName,
                                m.Diagnosis,
                                m.Treatment,
                                m.RecordDate.ToString("d")
                            );
                        }

                        break;

                    // PAYMENTS

                    case "Payments":

                        var payments = db.Payments
                            .AsNoTracking()
                            .Include(p => p.Patient)
                            .Where(p =>
                                p.PaymentDate >= fromDate &&
                                p.PaymentDate < toDate)
                            .OrderBy(p => p.PaymentDate)
                            .ToList();

                        foreach (var p in payments)
                        {
                            dgvReport.Rows.Add(
                                p.PaymentId,
                                p.Patient.FullName,
                                p.Amount.ToString("0.00"),
                                p.PaymentMethod,
                                p.PaymentDate.ToString("d"),
                                p.Status
                            );
                        }

                        break;

                    // AGGREGATE REPORT 1:
                    // APPOINTMENTS PER DOCTOR

                    case "Appointments per Doctor":

                        var appointmentsPerDoctor = db.Appointments
                            .AsNoTracking()
                            .Where(a =>
                                a.AppointmentDate >= fromDate &&
                                a.AppointmentDate < toDate)
                            .GroupBy(a => new
                            {
                                a.DoctorId,
                                DoctorName = a.Doctor.FullName
                            })
                            .Select(g => new
                            {
                                DoctorName = g.Key.DoctorName,
                                AppointmentsCount = g.Count()
                            })
                            .OrderByDescending(x => x.AppointmentsCount)
                            .ToList();

                        foreach (var item in appointmentsPerDoctor)
                        {
                            dgvReport.Rows.Add(
                                item.DoctorName,
                                item.AppointmentsCount
                            );
                        }

                        break;

                    // AGGREGATE REPORT 2:
                    // MONTHLY PAYMENTS

                    case "Monthly Payments":

                        var monthlyPayments = db.Payments
                            .AsNoTracking()
                            .Where(p =>
                                p.PaymentDate >= fromDate &&
                                p.PaymentDate < toDate)
                            .GroupBy(p => new
                            {
                                Year = p.PaymentDate.Year,
                                Month = p.PaymentDate.Month
                            })
                            .Select(g => new
                            {
                                Year = g.Key.Year,
                                Month = g.Key.Month,
                                TotalPayments = g.Sum(p => p.Amount)
                            })
                            .OrderBy(x => x.Year)
                            .ThenBy(x => x.Month)
                            .ToList();

                        foreach (var item in monthlyPayments)
                        {
                            dgvReport.Rows.Add(
                                item.Year,
                                item.Month,
                                item.TotalPayments.ToString("0.00")
                            );
                        }

                        break;
                }

                lblTotalRecords.Text =
                    dgvReport.Rows.Count.ToString();

                lblReportStatus.Text =
                    $"{cmbReportType.Text} report | " +
                    $"{dtpFrom.Value:d} - {dtpTo.Value:d} | " +
                    $"{dgvReport.Rows.Count} records found.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not generate report.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // EXPORT REPORT

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (dgvReport.Columns.Count == 0 ||
                dgvReport.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Generate a report with records before exporting.");

                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName =
                    $"{cmbReportType.Text.Replace(" ", "_")}_Report.csv",
                Title = "Export Report"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                StringBuilder csv = new StringBuilder();

                string[] headers = dgvReport.Columns
                    .Cast<DataGridViewColumn>()
                    .Select(c => EscapeCsv(c.HeaderText))
                    .ToArray();

                csv.AppendLine(string.Join(",", headers));

                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    string[] cells = dgvReport.Columns
                        .Cast<DataGridViewColumn>()
                        .Select(c => EscapeCsv(
                            row.Cells[c.Index].Value?.ToString() ?? ""))
                        .ToArray();

                    csv.AppendLine(string.Join(",", cells));
                }

                File.WriteAllText(
                    dialog.FileName,
                    csv.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Report exported successfully.",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not export report.\n\n" + ex.Message);
            }
        }

        // ESCAPE CSV VALUES

        private string EscapeCsv(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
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

        private void ReportsForm_Load(object sender, EventArgs e)
        {
        }
    }
}