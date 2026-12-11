namespace AutomatedPatientDoctorSystem.Forms
{
    partial class PatientsForm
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
            sidebarControl1 = new Controls.SidebarControl();
            lblTitle = new Label();
            btnAddPatient = new Button();
            txtSearch = new TextBox();
            dgvPatients = new DataGridView();
            PatientID = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Age = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            btnDelete = new Button();
            btnEdit = new Button();
            btnViewPatient = new Button();
            lblSearchPatients = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            SuspendLayout();
            // 
            // sidebarControl1
            // 
            sidebarControl1.BackColor = Color.DarkSlateGray;
            sidebarControl1.Dock = DockStyle.Left;
            sidebarControl1.Font = new Font("Segoe UI", 10F);
            sidebarControl1.ForeColor = Color.White;
            sidebarControl1.Location = new Point(0, 0);
            sidebarControl1.Margin = new Padding(2);
            sidebarControl1.Name = "sidebarControl1";
            sidebarControl1.Size = new Size(242, 816);
            sidebarControl1.TabIndex = 0;
            sidebarControl1.Load += sidebarControl1_Load;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkSlateGray;
            lblTitle.Location = new Point(249, 30);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(439, 54);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Patients Management";
            // 
            // btnAddPatient
            // 
            btnAddPatient.BackColor = Color.SteelBlue;
            btnAddPatient.FlatStyle = FlatStyle.Flat;
            btnAddPatient.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddPatient.Location = new Point(249, 119);
            btnAddPatient.Margin = new Padding(4, 4, 4, 4);
            btnAddPatient.Name = "btnAddPatient";
            btnAddPatient.Size = new Size(175, 50);
            btnAddPatient.TabIndex = 2;
            btnAddPatient.Text = "+ Add Patient";
            btnAddPatient.UseVisualStyleBackColor = false;
            btnAddPatient.Click += btnAddPatient_Click;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.DarkSlateGray;
            txtSearch.Location = new Point(721, 176);
            txtSearch.Margin = new Padding(4, 4, 4, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(374, 35);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvPatients
            // 
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Columns.AddRange(new DataGridViewColumn[] { PatientID, FullName, Age, Gender, Phone, Address });
            dgvPatients.Location = new Point(249, 325);
            dgvPatients.Margin = new Padding(4, 4, 4, 4);
            dgvPatients.MultiSelect = false;
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.RowHeadersWidth = 51;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(831, 476);
            dgvPatients.TabIndex = 4;
            // 
            // PatientID
            // 
            PatientID.HeaderText = "ID";
            PatientID.MinimumWidth = 6;
            PatientID.Name = "PatientID";
            PatientID.ReadOnly = true;
            // 
            // FullName
            // 
            FullName.HeaderText = "Patient Name";
            FullName.MinimumWidth = 6;
            FullName.Name = "FullName";
            FullName.ReadOnly = true;
            // 
            // Age
            // 
            Age.HeaderText = "Age";
            Age.MinimumWidth = 6;
            Age.Name = "Age";
            Age.ReadOnly = true;
            // 
            // Gender
            // 
            Gender.HeaderText = "Gender";
            Gender.MinimumWidth = 6;
            Gender.Name = "Gender";
            Gender.ReadOnly = true;
            // 
            // Phone
            // 
            Phone.HeaderText = "Phone";
            Phone.MinimumWidth = 6;
            Phone.Name = "Phone";
            Phone.ReadOnly = true;
            // 
            // Address
            // 
            Address.HeaderText = "Address";
            Address.MinimumWidth = 6;
            Address.Name = "Address";
            Address.ReadOnly = true;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(249, 229);
            btnDelete.Margin = new Padding(4, 4, 4, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(175, 50);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete Patient";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.SteelBlue;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(460, 229);
            btnEdit.Margin = new Padding(4, 4, 4, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(175, 50);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit Patient";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnViewPatient
            // 
            btnViewPatient.BackColor = SystemColors.ControlDark;
            btnViewPatient.FlatStyle = FlatStyle.Flat;
            btnViewPatient.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewPatient.Location = new Point(471, 119);
            btnViewPatient.Margin = new Padding(4, 4, 4, 4);
            btnViewPatient.Name = "btnViewPatient";
            btnViewPatient.Size = new Size(175, 50);
            btnViewPatient.TabIndex = 7;
            btnViewPatient.Text = "View Patient";
            btnViewPatient.UseVisualStyleBackColor = false;
            btnViewPatient.Click += btnViewPatient_Click;
            // 
            // lblSearchPatients
            // 
            lblSearchPatients.AutoEllipsis = true;
            lblSearchPatients.AutoSize = true;
            lblSearchPatients.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearchPatients.ForeColor = Color.DarkSlateGray;
            lblSearchPatients.Location = new Point(828, 131);
            lblSearchPatients.Margin = new Padding(4, 0, 4, 0);
            lblSearchPatients.Name = "lblSearchPatients";
            lblSearchPatients.Size = new Size(162, 30);
            lblSearchPatients.TabIndex = 8;
            lblSearchPatients.Text = "Search Patients";
            lblSearchPatients.Click += lblSearchPatients_Click;
            // 
            // PatientsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1158, 816);
            Controls.Add(lblSearchPatients);
            Controls.Add(btnViewPatient);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(dgvPatients);
            Controls.Add(txtSearch);
            Controls.Add(btnAddPatient);
            Controls.Add(lblTitle);
            Controls.Add(sidebarControl1);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 4, 4, 4);
            Name = "PatientsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patients Management";
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controls.SidebarControl sidebarControl1;
        private Label lblTitle;
        private Button btnAddPatient;
        private TextBox txtSearch;
        private DataGridView dgvPatients;
        private DataGridViewTextBoxColumn PatientID;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Age;
        private DataGridViewTextBoxColumn Gender;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Address;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnViewPatient;
        private Label lblSearchPatients;
    }
}