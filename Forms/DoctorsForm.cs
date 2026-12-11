using System;
using System.Drawing;
using System.Windows.Forms;
using AutomatedPatientDoctorSystem;
using AutomatedPatientDoctorSystem.Controls;

namespace AutomatedPatientDoctorSystem.Forms
{
    public partial class DoctorsForm : Form
    {
        private TextBox txtDoctorName;
        private TextBox txtSpecialization;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtSearch;
        private DataGridView gridDoctors;
        private Label lblTotal;

        private readonly Color darkColor =
            Color.FromArgb(38, 70, 70);

        private readonly Color accentColor =
            Color.SteelBlue;

        private readonly Color backgroundColor =
            Color.FromArgb(245, 247, 248);

        public DoctorsForm()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            this.Controls.Clear();

            this.Text = "Doctors";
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

            sidebar.AppointmentsClicked += (s, e) =>
                OpenForm(new AppointmentsForm());

            sidebarControl1.MedicalRecordsClicked += (s, e) =>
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

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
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
                Text = "Doctors Management",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = darkColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };


            Label lblSubtitle = new Label
            {
                Text = "Manage doctors, specializations and contact information",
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
                Text = "Total Doctors",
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

            // DOCTOR FORM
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
                Text = "Doctor Information",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = darkColor,
                Location = new Point(12, 8),
                AutoSize = true
            };

            formPanel.Controls.Add(lblFormTitle);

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

            txtDoctorName = CreateTextBox(165);
            txtSpecialization = CreateTextBox(155);
            txtPhone = CreateTextBox(140);
            txtEmail = CreateTextBox(190);
            txtAddress = CreateTextBox(165);

            fieldsPanel.Controls.Add(
                CreateField("Doctor Name", txtDoctorName, 180));

            fieldsPanel.Controls.Add(
                CreateField("Specialization", txtSpecialization, 170));

            fieldsPanel.Controls.Add(
                CreateField("Phone", txtPhone, 155));

            fieldsPanel.Controls.Add(
                CreateField("Email", txtEmail, 200));

            fieldsPanel.Controls.Add(
                CreateField("Address", txtAddress, 180));

            // BUTTONS
            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel
            {
                Location = new Point(12, 125),
                AutoSize = true,
                WrapContents = false
            };

            Button btnAdd = CreateButton("Add Doctor", 130);
            btnAdd.Click += BtnAdd_Click;

            Button btnEdit = CreateButton("Edit Doctor", 130);
            btnEdit.BackColor = Color.DarkSlateGray;
            btnEdit.Click += BtnEdit_Click;

            Button btnDelete = CreateButton("Delete Doctor", 140);
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.Click += BtnDelete_Click;

            Button btnView = CreateButton("View Details", 125);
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
                Text = "Search Doctors",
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

            // DOCTORS TABLE
            gridDoctors = new DataGridView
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

            gridDoctors.RowTemplate.Height = 38;

            gridDoctors.ColumnHeadersDefaultCellStyle.BackColor = darkColor;
            gridDoctors.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridDoctors.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            gridDoctors.Columns.Add("ID", "Doctor ID");
            gridDoctors.Columns.Add("Name", "Doctor Name");
            gridDoctors.Columns.Add("Specialization", "Specialization");
            gridDoctors.Columns.Add("Phone", "Phone");
            gridDoctors.Columns.Add("Email", "Email");
            gridDoctors.Columns.Add("Address", "Address");

            layout.Controls.Add(gridDoctors, 0, 5);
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
                Margin = new Padding(0, 0, 8, 0)
            };
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDoctorName.Text) ||
                string.IsNullOrWhiteSpace(txtSpecialization.Text))
            {
                MessageBox.Show(
                    "Please enter doctor name and specialization.");
                return;
            }

            gridDoctors.Rows.Add(
                gridDoctors.Rows.Count + 1,
                txtDoctorName.Text,
                txtSpecialization.Text,
                txtPhone.Text,
                txtEmail.Text,
                txtAddress.Text
            );

            UpdateTotal();
            ClearFields();

            MessageBox.Show("Doctor added successfully!");
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (gridDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a doctor first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDoctorName.Text) ||
                string.IsNullOrWhiteSpace(txtSpecialization.Text))
            {
                MessageBox.Show("Enter doctor information first.");
                return;
            }

            DataGridViewRow row = gridDoctors.SelectedRows[0];

            row.Cells["Name"].Value = txtDoctorName.Text;
            row.Cells["Specialization"].Value = txtSpecialization.Text;
            row.Cells["Phone"].Value = txtPhone.Text;
            row.Cells["Email"].Value = txtEmail.Text;
            row.Cells["Address"].Value = txtAddress.Text;

            MessageBox.Show("Doctor updated successfully!");

            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (gridDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a doctor first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this doctor?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                gridDoctors.Rows.Remove(
                    gridDoctors.SelectedRows[0]);

                UpdateTotal();
            }
        }

        private void BtnView_Click(object sender, EventArgs e)
        {
            if (gridDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a doctor first.");
                return;
            }

            DataGridViewRow row = gridDoctors.SelectedRows[0];

            string details =
                "Doctor ID: " + row.Cells["ID"].Value + "\n" +
                "Name: " + row.Cells["Name"].Value + "\n" +
                "Specialization: " + row.Cells["Specialization"].Value + "\n" +
                "Phone: " + row.Cells["Phone"].Value + "\n" +
                "Email: " + row.Cells["Email"].Value + "\n" +
                "Address: " + row.Cells["Address"].Value;

            MessageBox.Show(
                details,
                "Doctor Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            foreach (DataGridViewRow row in gridDoctors.Rows)
            {
                string name =
                    row.Cells["Name"].Value?.ToString() ?? "";

                string specialization =
                    row.Cells["Specialization"].Value?.ToString() ?? "";

                string phone =
                    row.Cells["Phone"].Value?.ToString() ?? "";

                row.Visible =
                    name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    specialization.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    phone.Contains(search, StringComparison.OrdinalIgnoreCase);
            }
        }

        private void UpdateTotal()
        {
            lblTotal.Text = gridDoctors.Rows.Count.ToString();
        }

        private void ClearFields()
        {
            txtDoctorName.Clear();
            txtSpecialization.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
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

        // Existing Designer event handlers
        private void sidebarControl1_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void DoctorsForm_Load(object sender, EventArgs e)
        {
        }
    }
}