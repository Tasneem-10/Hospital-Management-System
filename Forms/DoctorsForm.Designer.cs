namespace AutomatedPatientDoctorSystem.Forms
{
    partial class DoctorsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            sidebarControl1 = new AutomatedPatientDoctorSystem.Controls.SidebarControl();
            lblTitle = new Label();
            btnAddDoctor = new Button();
            txtSearchDoctor = new TextBox();
            lblSearch = new Label();
            dgvDoctors = new DataGridView();
            DoctorID = new DataGridViewTextBoxColumn();
            DoctorName = new DataGridViewTextBoxColumn();
            Specialization = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            btnEditDoctor = new Button();
            btnDeleteDoctor = new Button();
            btnViewDoctor = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            SuspendLayout();
            // 
            // sidebarControl1
            // 
            sidebarControl1.BackColor = Color.DarkSlateGray;
            sidebarControl1.Dock = DockStyle.Left;
            sidebarControl1.Font = new Font("Segoe UI", 10F);
            sidebarControl1.ForeColor = Color.White;
            sidebarControl1.Location = new Point(0, 0);
            sidebarControl1.Margin = new Padding(2, 2, 2, 2);
            sidebarControl1.Name = "sidebarControl1";
            sidebarControl1.Size = new Size(194, 653);
            sidebarControl1.TabIndex = 0;
            sidebarControl1.Load += sidebarControl1_Load;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkSlateGray;
            lblTitle.Location = new Point(199, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(366, 46);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Doctors Management";
            lblTitle.Click += label1_Click;
            // 
            // btnAddDoctor
            // 
            btnAddDoctor.BackColor = Color.SteelBlue;
            btnAddDoctor.FlatStyle = FlatStyle.Flat;
            btnAddDoctor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddDoctor.ForeColor = Color.White;
            btnAddDoctor.Location = new Point(199, 71);
            btnAddDoctor.Name = "btnAddDoctor";
            btnAddDoctor.Size = new Size(140, 40);
            btnAddDoctor.TabIndex = 2;
            btnAddDoctor.Text = "+ Add Doctor";
            btnAddDoctor.UseVisualStyleBackColor = false;
            // 
            // txtSearchDoctor
            // 
            txtSearchDoctor.BackColor = Color.White;
            txtSearchDoctor.BorderStyle = BorderStyle.FixedSingle;
            txtSearchDoctor.ForeColor = Color.DarkSlateGray;
            txtSearchDoctor.Location = new Point(618, 88);
            txtSearchDoctor.Name = "txtSearchDoctor";
            txtSearchDoctor.Size = new Size(300, 27);
            txtSearchDoctor.TabIndex = 3;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.DarkSlateGray;
            lblSearch.Location = new Point(698, 62);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(130, 23);
            lblSearch.TabIndex = 4;
            lblSearch.Text = "Search Doctors";
            // 
            // dgvDoctors
            // 
            dgvDoctors.AllowUserToAddRows = false;
            dgvDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.Columns.AddRange(new DataGridViewColumn[] { DoctorID, DoctorName, Specialization, Phone, Email, Address });
            dgvDoctors.Location = new Point(199, 206);
            dgvDoctors.MultiSelect = false;
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.RowHeadersWidth = 51;
            dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.Size = new Size(808, 387);
            dgvDoctors.TabIndex = 5;
            // 
            // DoctorID
            // 
            DoctorID.HeaderText = "ID";
            DoctorID.MinimumWidth = 6;
            DoctorID.Name = "DoctorID";
            // 
            // DoctorName
            // 
            DoctorName.HeaderText = "Doctor Name";
            DoctorName.MinimumWidth = 6;
            DoctorName.Name = "DoctorName";
            // 
            // Specialization
            // 
            Specialization.HeaderText = "Specialization";
            Specialization.MinimumWidth = 6;
            Specialization.Name = "Specialization";
            // 
            // Phone
            // 
            Phone.HeaderText = "Phone";
            Phone.MinimumWidth = 6;
            Phone.Name = "Phone";
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            // 
            // Address
            // 
            Address.HeaderText = "Address";
            Address.MinimumWidth = 6;
            Address.Name = "Address";
            // 
            // btnEditDoctor
            // 
            btnEditDoctor.BackColor = Color.SteelBlue;
            btnEditDoctor.FlatStyle = FlatStyle.Flat;
            btnEditDoctor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditDoctor.ForeColor = Color.White;
            btnEditDoctor.Location = new Point(199, 148);
            btnEditDoctor.Name = "btnEditDoctor";
            btnEditDoctor.Size = new Size(140, 40);
            btnEditDoctor.TabIndex = 6;
            btnEditDoctor.Text = "Edit Doctor";
            btnEditDoctor.UseVisualStyleBackColor = false;
            // 
            // btnDeleteDoctor
            // 
            btnDeleteDoctor.BackColor = Color.Firebrick;
            btnDeleteDoctor.FlatStyle = FlatStyle.Flat;
            btnDeleteDoctor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteDoctor.ForeColor = Color.White;
            btnDeleteDoctor.Location = new Point(425, 148);
            btnDeleteDoctor.Name = "btnDeleteDoctor";
            btnDeleteDoctor.Size = new Size(140, 40);
            btnDeleteDoctor.TabIndex = 7;
            btnDeleteDoctor.Text = "Delete Doctor";
            btnDeleteDoctor.UseVisualStyleBackColor = false;
            // 
            // btnViewDoctor
            // 
            btnViewDoctor.BackColor = Color.DarkSlateGray;
            btnViewDoctor.FlatStyle = FlatStyle.Flat;
            btnViewDoctor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewDoctor.ForeColor = Color.White;
            btnViewDoctor.Location = new Point(425, 75);
            btnViewDoctor.Name = "btnViewDoctor";
            btnViewDoctor.Size = new Size(140, 40);
            btnViewDoctor.TabIndex = 8;
            btnViewDoctor.Text = "View Doctor";
            btnViewDoctor.UseVisualStyleBackColor = false;
            // 
            // DoctorsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 653);
            Controls.Add(btnViewDoctor);
            Controls.Add(btnDeleteDoctor);
            Controls.Add(btnEditDoctor);
            Controls.Add(dgvDoctors);
            Controls.Add(lblSearch);
            Controls.Add(txtSearchDoctor);
            Controls.Add(btnAddDoctor);
            Controls.Add(lblTitle);
            Controls.Add(sidebarControl1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "DoctorsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Doctors Management";
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controls.SidebarControl sidebarControl1;
        private Label lblTitle;
        private Button btnAddDoctor;
        private TextBox txtSearchDoctor;
        private Label lblSearch;
        private DataGridView dgvDoctors;
        private DataGridViewTextBoxColumn DoctorID;
        private DataGridViewTextBoxColumn DoctorName;
        private DataGridViewTextBoxColumn Specialization;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn Address;
        private Button btnEditDoctor;
        private Button btnDeleteDoctor;
        private Button btnViewDoctor;
    }
}