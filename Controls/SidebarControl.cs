using System;
using System.Windows.Forms;

namespace AutomatedPatientDoctorSystem.Controls
{
    public partial class SidebarControl : UserControl
    {
        public event EventHandler? DashboardClicked;
        public event EventHandler? PatientsClicked;
        public event EventHandler? DoctorsClicked;
        public event EventHandler? AppointmentsClicked;
        public event EventHandler? MedicalRecordsClicked;
        public event EventHandler? PaymentsClicked;
        public event EventHandler? ReportsClicked;

        public SidebarControl()
        {
            InitializeComponent();

            btnDashboard.Click += (s, e) =>
                DashboardClicked?.Invoke(this, EventArgs.Empty);

            btnPatients.Click += (s, e) =>
                PatientsClicked?.Invoke(this, EventArgs.Empty);

            btnDoctors.Click += (s, e) =>
                DoctorsClicked?.Invoke(this, EventArgs.Empty);

            btnAppointments.Click += (s, e) =>
                AppointmentsClicked?.Invoke(this, EventArgs.Empty);

            btnRecords.Click += (s, e) =>
                MedicalRecordsClicked?.Invoke(this, EventArgs.Empty);

            btnPayments.Click += (s, e) =>
                PaymentsClicked?.Invoke(this, EventArgs.Empty);

            button6.Click += (s, e) =>
                ReportsClicked?.Invoke(this, EventArgs.Empty);
        }

        private void SidebarControl_Load(object? sender, EventArgs e)
        {
        }
    }
}