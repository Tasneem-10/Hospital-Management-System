namespace AutomatedPatientDoctorSystem
{
    partial class DashboardForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblSystemName = new Label();
            pnlSidebar = new Panel();
            button6 = new Button();
            btnPayments = new Button();
            btnDoctors = new Button();
            btnRecords = new Button();
            btnAppointments = new Button();
            btnDashboard = new Button();
            btnPatients = new Button();
            pnlHeader = new Panel();
            lblPageTitle = new Label();
            pnlPatientsCard = new Panel();
            lblPatientsCount = new Label();
            lblPatientsTitle = new Label();
            pnlDoctorsCard = new Panel();
            panel3 = new Panel();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            label4 = new Label();
            pnlAppointmentsCard = new Panel();
            label7 = new Label();
            label8 = new Label();
            pnlVisitsCard = new Panel();
            label1 = new Label();
            label2 = new Label();
            pnlQuickActions = new Panel();
            btnAddDoctor = new Button();
            btnBookAppointment = new Button();
            btnAddPatient = new Button();
            lblQuickActions = new Label();
            pnlUpcoming = new Panel();
            dgvAppointments = new DataGridView();
            lblUpcoming = new Label();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlPatientsCard.SuspendLayout();
            pnlDoctorsCard.SuspendLayout();
            panel3.SuspendLayout();
            pnlAppointmentsCard.SuspendLayout();
            pnlVisitsCard.SuspendLayout();
            pnlQuickActions.SuspendLayout();
            pnlUpcoming.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // lblSystemName
            // 
            lblSystemName.BackColor = Color.DarkSlateGray;
            lblSystemName.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSystemName.ForeColor = Color.White;
            lblSystemName.Location = new Point(-24, 0);
            lblSystemName.Name = "lblSystemName";
            lblSystemName.Size = new Size(244, 60);
            lblSystemName.TabIndex = 1;
            lblSystemName.Text = "MEDICAL CARE  ";
            lblSystemName.TextAlign = ContentAlignment.MiddleCenter;
            lblSystemName.Click += this.lblSystemName_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.DarkSlateGray;
            pnlSidebar.Controls.Add(button6);
            pnlSidebar.Controls.Add(lblSystemName);
            pnlSidebar.Controls.Add(btnPayments);
            pnlSidebar.Controls.Add(btnDoctors);
            pnlSidebar.Controls.Add(btnRecords);
            pnlSidebar.Controls.Add(btnAppointments);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnPatients);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 812);
            pnlSidebar.TabIndex = 2;
            pnlSidebar.Paint += panel1_Paint;
            // 
            // button6
            // 
            button6.BackColor = Color.DarkSlateGray;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.White;
            button6.Location = new Point(10, 369);
            button6.Name = "button6";
            button6.Size = new Size(210, 48);
            button6.TabIndex = 9;
            button6.Text = "Reports";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // btnPayments
            // 
            btnPayments.BackColor = Color.DarkSlateGray;
            btnPayments.FlatAppearance.BorderSize = 0;
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPayments.ForeColor = Color.White;
            btnPayments.Location = new Point(7, 315);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(210, 48);
            btnPayments.TabIndex = 7;
            btnPayments.Text = "Payments";
            btnPayments.TextAlign = ContentAlignment.MiddleLeft;
            btnPayments.UseVisualStyleBackColor = false;
            btnPayments.Click += this.btnPayments_Click;
            // 
            // btnDoctors
            // 
            btnDoctors.BackColor = Color.DarkSlateGray;
            btnDoctors.FlatAppearance.BorderSize = 0;
            btnDoctors.FlatStyle = FlatStyle.Flat;
            btnDoctors.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDoctors.ForeColor = Color.White;
            btnDoctors.Location = new Point(7, 171);
            btnDoctors.Name = "btnDoctors";
            btnDoctors.Size = new Size(210, 48);
            btnDoctors.TabIndex = 8;
            btnDoctors.Text = "Doctors";
            btnDoctors.TextAlign = ContentAlignment.MiddleLeft;
            btnDoctors.UseVisualStyleBackColor = false;
            btnDoctors.Click += this.btnDoctors_Click;
            // 
            // btnRecords
            // 
            btnRecords.BackColor = Color.DarkSlateGray;
            btnRecords.FlatAppearance.BorderSize = 0;
            btnRecords.FlatStyle = FlatStyle.Flat;
            btnRecords.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRecords.ForeColor = Color.White;
            btnRecords.Location = new Point(0, 270);
            btnRecords.Name = "btnRecords";
            btnRecords.Size = new Size(210, 48);
            btnRecords.TabIndex = 4;
            btnRecords.Text = " Medical Records";
            btnRecords.TextAlign = ContentAlignment.MiddleLeft;
            btnRecords.UseVisualStyleBackColor = false;
            btnRecords.Click += btnRecords_Click;
            // 
            // btnAppointments
            // 
            btnAppointments.BackColor = Color.DarkSlateGray;
            btnAppointments.FlatAppearance.BorderSize = 0;
            btnAppointments.FlatStyle = FlatStyle.Flat;
            btnAppointments.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAppointments.ForeColor = Color.White;
            btnAppointments.Location = new Point(7, 216);
            btnAppointments.Name = "btnAppointments";
            btnAppointments.Size = new Size(210, 48);
            btnAppointments.TabIndex = 5;
            btnAppointments.Text = "Appointments";
            btnAppointments.TextAlign = ContentAlignment.MiddleLeft;
            btnAppointments.UseVisualStyleBackColor = false;
            btnAppointments.Click += btnAppointments_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.SteelBlue;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(7, 63);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(210, 48);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += this.btnDashboard_Click;
            // 
            // btnPatients
            // 
            btnPatients.BackColor = Color.DarkSlateGray;
            btnPatients.FlatAppearance.BorderSize = 0;
            btnPatients.FlatStyle = FlatStyle.Flat;
            btnPatients.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPatients.ForeColor = Color.White;
            btnPatients.Location = new Point(7, 117);
            btnPatients.Name = "btnPatients";
            btnPatients.Size = new Size(210, 48);
            btnPatients.TabIndex = 6;
            btnPatients.Text = "Patients";
            btnPatients.TextAlign = ContentAlignment.MiddleLeft;
            btnPatients.UseVisualStyleBackColor = false;
            btnPatients.Click += this.btnPatients_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Location = new Point(220, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(864, 85);
            pnlHeader.TabIndex = 3;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.ForeColor = Color.DarkSlateGray;
            lblPageTitle.Location = new Point(30, 20);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(229, 54);
            lblPageTitle.TabIndex = 4;
            lblPageTitle.Text = "Dashboard";
            // 
            // pnlPatientsCard
            // 
            pnlPatientsCard.BackColor = Color.White;
            pnlPatientsCard.BorderStyle = BorderStyle.FixedSingle;
            pnlPatientsCard.Controls.Add(lblPatientsCount);
            pnlPatientsCard.Controls.Add(lblPatientsTitle);
            pnlPatientsCard.Location = new Point(245, 110);
            pnlPatientsCard.Name = "pnlPatientsCard";
            pnlPatientsCard.Size = new Size(195, 120);
            pnlPatientsCard.TabIndex = 4;
            // 
            // lblPatientsCount
            // 
            lblPatientsCount.AutoSize = true;
            lblPatientsCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPatientsCount.ForeColor = Color.DarkSlateGray;
            lblPatientsCount.Location = new Point(15, 50);
            lblPatientsCount.Name = "lblPatientsCount";
            lblPatientsCount.Size = new Size(112, 65);
            lblPatientsCount.TabIndex = 1;
            lblPatientsCount.Text = "120";
            // 
            // lblPatientsTitle
            // 
            lblPatientsTitle.AutoSize = true;
            lblPatientsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPatientsTitle.ForeColor = Color.DimGray;
            lblPatientsTitle.Location = new Point(15, 15);
            lblPatientsTitle.Name = "lblPatientsTitle";
            lblPatientsTitle.Size = new Size(127, 28);
            lblPatientsTitle.TabIndex = 0;
            lblPatientsTitle.Text = "Total Patients";
            lblPatientsTitle.Click += lblPatientsTitle_Click;
            // 
            // pnlDoctorsCard
            // 
            pnlDoctorsCard.BackColor = Color.White;
            pnlDoctorsCard.BorderStyle = BorderStyle.FixedSingle;
            pnlDoctorsCard.Controls.Add(panel3);
            pnlDoctorsCard.Controls.Add(label3);
            pnlDoctorsCard.Controls.Add(label4);
            pnlDoctorsCard.Location = new Point(455, 110);
            pnlDoctorsCard.Name = "pnlDoctorsCard";
            pnlDoctorsCard.Size = new Size(195, 120);
            pnlDoctorsCard.TabIndex = 5;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(455, 110);
            panel3.Name = "panel3";
            panel3.Size = new Size(195, 120);
            panel3.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateGray;
            label5.Location = new Point(15, 50);
            label5.Name = "label5";
            label5.Size = new Size(84, 65);
            label5.TabIndex = 1;
            label5.Text = "15";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(4, 15);
            label6.Name = "label6";
            label6.Size = new Size(128, 28);
            label6.TabIndex = 0;
            label6.Text = "Total Doctors";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(15, 50);
            label3.Name = "label3";
            label3.Size = new Size(84, 65);
            label3.TabIndex = 1;
            label3.Text = "15";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(15, 15);
            label4.Name = "label4";
            label4.Size = new Size(128, 28);
            label4.TabIndex = 0;
            label4.Text = "Total Doctors";
            // 
            // pnlAppointmentsCard
            // 
            pnlAppointmentsCard.BackColor = Color.White;
            pnlAppointmentsCard.BorderStyle = BorderStyle.FixedSingle;
            pnlAppointmentsCard.Controls.Add(label7);
            pnlAppointmentsCard.Controls.Add(label8);
            pnlAppointmentsCard.Location = new Point(665, 110);
            pnlAppointmentsCard.Name = "pnlAppointmentsCard";
            pnlAppointmentsCard.Size = new Size(195, 120);
            pnlAppointmentsCard.TabIndex = 6;
            pnlAppointmentsCard.Paint += panel4_Paint;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkSlateGray;
            label7.Location = new Point(15, 50);
            label7.Name = "label7";
            label7.Size = new Size(84, 65);
            label7.TabIndex = 1;
            label7.Text = "35";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(15, 13);
            label8.Name = "label8";
            label8.Size = new Size(137, 28);
            label8.TabIndex = 0;
            label8.Text = "Appointments";
            // 
            // pnlVisitsCard
            // 
            pnlVisitsCard.BackColor = Color.White;
            pnlVisitsCard.BorderStyle = BorderStyle.FixedSingle;
            pnlVisitsCard.Controls.Add(label1);
            pnlVisitsCard.Controls.Add(label2);
            pnlVisitsCard.Location = new Point(875, 110);
            pnlVisitsCard.Name = "pnlVisitsCard";
            pnlVisitsCard.Size = new Size(195, 120);
            pnlVisitsCard.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(15, 50);
            label1.Name = "label1";
            label1.Size = new Size(84, 65);
            label1.TabIndex = 1;
            label1.Text = "12";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(15, 15);
            label2.Name = "label2";
            label2.Size = new Size(127, 28);
            label2.TabIndex = 0;
            label2.Text = "Today's Visits";
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.BackColor = Color.White;
            pnlQuickActions.BorderStyle = BorderStyle.FixedSingle;
            pnlQuickActions.Controls.Add(btnAddDoctor);
            pnlQuickActions.Controls.Add(btnBookAppointment);
            pnlQuickActions.Controls.Add(btnAddPatient);
            pnlQuickActions.Controls.Add(lblQuickActions);
            pnlQuickActions.Location = new Point(236, 272);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(825, 145);
            pnlQuickActions.TabIndex = 8;
            // 
            // btnAddDoctor
            // 
            btnAddDoctor.BackColor = Color.SteelBlue;
            btnAddDoctor.ForeColor = Color.White;
            btnAddDoctor.Location = new Point(220, 65);
            btnAddDoctor.Name = "btnAddDoctor";
            btnAddDoctor.Size = new Size(180, 55);
            btnAddDoctor.TabIndex = 3;
            btnAddDoctor.Text = "Add Doctor";
            btnAddDoctor.UseVisualStyleBackColor = false;
            // 
            // btnBookAppointment
            // 
            btnBookAppointment.BackColor = Color.SteelBlue;
            btnBookAppointment.ForeColor = Color.White;
            btnBookAppointment.Location = new Point(425, 65);
            btnBookAppointment.Name = "btnBookAppointment";
            btnBookAppointment.Size = new Size(180, 55);
            btnBookAppointment.TabIndex = 2;
            btnBookAppointment.Text = "Book Appointment";
            btnBookAppointment.UseVisualStyleBackColor = false;
            // 
            // btnAddPatient
            // 
            btnAddPatient.BackColor = Color.SteelBlue;
            btnAddPatient.ForeColor = Color.White;
            btnAddPatient.Location = new Point(15, 65);
            btnAddPatient.Name = "btnAddPatient";
            btnAddPatient.Size = new Size(180, 55);
            btnAddPatient.TabIndex = 1;
            btnAddPatient.Text = "Add Patient";
            btnAddPatient.UseVisualStyleBackColor = false;
            // 
            // lblQuickActions
            // 
            lblQuickActions.AutoSize = true;
            lblQuickActions.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickActions.Location = new Point(15, 10);
            lblQuickActions.Name = "lblQuickActions";
            lblQuickActions.Size = new Size(198, 38);
            lblQuickActions.TabIndex = 0;
            lblQuickActions.Text = "Quick Actions";
            // 
            // pnlUpcoming
            // 
            pnlUpcoming.BackColor = Color.White;
            pnlUpcoming.BorderStyle = BorderStyle.FixedSingle;
            pnlUpcoming.Controls.Add(dgvAppointments);
            pnlUpcoming.Controls.Add(lblUpcoming);
            pnlUpcoming.Location = new Point(236, 439);
            pnlUpcoming.Name = "pnlUpcoming";
            pnlUpcoming.Size = new Size(825, 210);
            pnlUpcoming.TabIndex = 10;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(15, 45);
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.RowHeadersWidth = 62;
            dgvAppointments.Size = new Size(790, 150);
            dgvAppointments.TabIndex = 11;
            // 
            // lblUpcoming
            // 
            lblUpcoming.AutoSize = true;
            lblUpcoming.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpcoming.Location = new Point(15, 10);
            lblUpcoming.Name = "lblUpcoming";
            lblUpcoming.Size = new Size(348, 38);
            lblUpcoming.TabIndex = 10;
            lblUpcoming.Text = "Upcoming Appointments";
            // 
            // btnReports
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1085, 812);
            Controls.Add(pnlUpcoming);
            Controls.Add(pnlQuickActions);
            Controls.Add(pnlVisitsCard);
            Controls.Add(pnlDoctorsCard);
            Controls.Add(pnlAppointmentsCard);
            Controls.Add(pnlPatientsCard);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            Load += DashboardForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlPatientsCard.ResumeLayout(false);
            pnlPatientsCard.PerformLayout();
            pnlDoctorsCard.ResumeLayout(false);
            pnlDoctorsCard.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            pnlAppointmentsCard.ResumeLayout(false);
            pnlAppointmentsCard.PerformLayout();
            pnlVisitsCard.ResumeLayout(false);
            pnlVisitsCard.PerformLayout();
            pnlQuickActions.ResumeLayout(false);
            pnlQuickActions.PerformLayout();
            pnlUpcoming.ResumeLayout(false);
            pnlUpcoming.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label lblSystemName;
        private Panel pnlSidebar;
        private Button btnDashboard;
        private Button btnRecords;
        private Button btnAppointments;
        private Button btnPatients;
        private Button btnPayments;
        private Button btnDoctors;
        private Button button6;
        private Panel pnlHeader;
        private Label lblPageTitle;
        private Panel pnlPatientsCard;
        private Label lblPatientsCount;
        private Label lblPatientsTitle;
        private Panel pnlDoctorsCard;
        private Panel panel3;
        private Label label5;
        private Label label6;
        private Label label3;
        private Label label4;
        private Panel pnlAppointmentsCard;
        private Label label7;
        private Label label8;
        private Panel pnlVisitsCard;
        private Label label1;
        private Label label2;
        private Panel pnlQuickActions;
        private Label lblQuickActions;
        private Button btnAddDoctor;
        private Button btnBookAppointment;
        private Button btnAddPatient;
        private Panel pnlUpcoming;
        private DataGridView dgvAppointments;
        private Label lblUpcoming;
    }
}
