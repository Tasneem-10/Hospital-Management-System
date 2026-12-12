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
    public partial class PaymentsForm : Form
    {
        private ComboBox cmbPatient = null!;
        private TextBox txtAmount = null!;
        private ComboBox cmbMethod = null!;
        private ComboBox cmbStatus = null!;
        private TextBox txtSearch = null!;
        private DateTimePicker dtpDate = null!;

        private DataGridView dgvPayments = null!;
        private Label lblTotal = null!;

        private readonly Color darkColor =
            Color.FromArgb(38, 70, 70);

        private readonly Color accentColor =
            Color.SteelBlue;

        private readonly Color backgroundColor =
            Color.FromArgb(245, 247, 248);

        public PaymentsForm()
        {
            InitializeComponent();
            BuildInterface();
            LoadPatients();
            LoadPayments();
        }

        private void BuildInterface()
        {
            Controls.Clear();

            Text = "Payments";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1050, 700);
            BackColor = backgroundColor;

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
                new ColumnStyle(SizeType.Absolute, 190));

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
                new RowStyle(SizeType.Absolute, 90));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 115));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 205));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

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
                Margin = new Padding(0)
            };

            header.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            header.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 25));

            Label lblTitle = new Label
            {
                Text = "Payments Management",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = darkColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            Label lblSubtitle = new Label
            {
                Text = "Manage patient payments and transaction information",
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
                Text = "Total Payments",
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

            cardContainer.Controls.Add(card);
            layout.Controls.Add(cardContainer, 0, 1);

            // PAYMENT INFORMATION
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
                Text = "Payment Information",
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

            cmbPatient = new ComboBox
            {
                Width = 150,
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            txtAmount = CreateTextBox(120);

            cmbMethod = new ComboBox
            {
                Width = 145,
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbMethod.Items.AddRange(new object[]
            {
                "Cash",
                "Credit Card",
                "Debit Card",
                "Bank Transfer"
            });

            cmbMethod.SelectedIndex = 0;

            cmbStatus = new ComboBox
            {
                Width = 130,
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbStatus.Items.AddRange(new object[]
            {
                "Paid",
                "Pending",
                "Refunded"
            });

            cmbStatus.SelectedIndex = 0;

            dtpDate = new DateTimePicker
            {
                Width = 140,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9)
            };

            fieldsPanel.Controls.Add(
                CreateField("Patient Name", cmbPatient, 165));

            fieldsPanel.Controls.Add(
                CreateField("Amount", txtAmount, 135));

            fieldsPanel.Controls.Add(
                CreateField("Payment Method", cmbMethod, 160));

            fieldsPanel.Controls.Add(
                CreateField("Payment Date", dtpDate, 155));

            fieldsPanel.Controls.Add(
                CreateField("Status", cmbStatus, 145));

            // BUTTONS
            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel
            {
                Location = new Point(12, 125),
                AutoSize = true,
                WrapContents = false
            };

            Button btnAdd = CreateButton("Add Payment", 125);
            btnAdd.Click += BtnAdd_Click;

            Button btnEdit = CreateButton("Edit Payment", 125);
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
                Text = "Search Payments",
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

            // PAYMENTS TABLE
            dgvPayments = new DataGridView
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

            dgvPayments.RowTemplate.Height = 38;

            dgvPayments.ColumnHeadersDefaultCellStyle.BackColor =
                darkColor;

            dgvPayments.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvPayments.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvPayments.Columns.Add("ID", "Payment ID");
            dgvPayments.Columns.Add("PatientId", "Patient ID");
            dgvPayments.Columns.Add("Patient", "Patient Name");
            dgvPayments.Columns.Add("Amount", "Amount");
            dgvPayments.Columns.Add("Method", "Payment Method");
            dgvPayments.Columns.Add("Date", "Payment Date");
            dgvPayments.Columns.Add("Status", "Status");

            dgvPayments.Columns["PatientId"]!.Visible = false;

            dgvPayments.SelectionChanged +=
                DgvPayments_SelectionChanged;

            layout.Controls.Add(dgvPayments, 0, 5);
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

        // LOAD PATIENTS
        private void LoadPatients()
        {
            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                var patients = db.Patients
                    .OrderBy(p => p.FullName)
                    .ToList();

                cmbPatient.DataSource = patients;
                cmbPatient.DisplayMember = "FullName";
                cmbPatient.ValueMember = "PatientId";
                cmbPatient.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading patients:\n" + ex.Message);
            }
        }

        // LOAD PAYMENTS
        private void LoadPayments()
        {
            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                var payments = db.Payments
                    .Include(p => p.Patient)
                    .OrderByDescending(p => p.PaymentId)
                    .ToList();

                dgvPayments.Rows.Clear();

                foreach (var payment in payments)
                {
                    dgvPayments.Rows.Add(
                        payment.PaymentId,
                        payment.PatientId,
                        payment.Patient.FullName,
                        payment.Amount.ToString("0.00"),
                        payment.PaymentMethod,
                        payment.PaymentDate.ToShortDateString(),
                        payment.Status
                    );
                }

                UpdateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading payments:\n" + ex.Message);
            }
        }

        // ADD PAYMENT
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show(
                    "Please select a patient and enter the payment amount.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) ||
                amount <= 0)
            {
                MessageBox.Show("Please enter a valid payment amount.");
                return;
            }

            try
            {
                using MedicalDbContext db = new MedicalDbContext();

                Payment payment = new Payment
                {
                    PatientId = Convert.ToInt32(cmbPatient.SelectedValue),
                    Amount = amount,
                    PaymentMethod = cmbMethod.Text,
                    PaymentDate = dtpDate.Value,
                    Status = cmbStatus.Text
                };

                db.Payments.Add(payment);
                db.SaveChanges();

                LoadPayments();
                ClearFields();

                MessageBox.Show("Payment added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding payment:\n" + ex.Message);
            }
        }

        // EDIT PAYMENT
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payment first.");
                return;
            }

            if (cmbPatient.SelectedValue == null ||
                !decimal.TryParse(txtAmount.Text, out decimal amount) ||
                amount <= 0)
            {
                MessageBox.Show("Please enter valid payment information.");
                return;
            }

            try
            {
                int paymentId = Convert.ToInt32(
                    dgvPayments.SelectedRows[0].Cells["ID"].Value);

                using MedicalDbContext db = new MedicalDbContext();

                Payment? payment = db.Payments
                    .FirstOrDefault(p => p.PaymentId == paymentId);

                if (payment == null)
                {
                    MessageBox.Show("Payment not found.");
                    return;
                }

                payment.PatientId =
                    Convert.ToInt32(cmbPatient.SelectedValue);

                payment.Amount = amount;
                payment.PaymentMethod = cmbMethod.Text;
                payment.PaymentDate = dtpDate.Value;
                payment.Status = cmbStatus.Text;

                db.SaveChanges();

                LoadPayments();
                ClearFields();

                MessageBox.Show("Payment updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating payment:\n" + ex.Message);
            }
        }

        // DELETE PAYMENT
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payment first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this payment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int paymentId = Convert.ToInt32(
                    dgvPayments.SelectedRows[0].Cells["ID"].Value);

                using MedicalDbContext db = new MedicalDbContext();

                Payment? payment = db.Payments
                    .FirstOrDefault(p => p.PaymentId == paymentId);

                if (payment != null)
                {
                    db.Payments.Remove(payment);
                    db.SaveChanges();
                }

                LoadPayments();
                ClearFields();

                MessageBox.Show("Payment deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting payment:\n" + ex.Message);
            }
        }

        // VIEW PAYMENT
        private void BtnView_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payment first.");
                return;
            }

            DataGridViewRow row = dgvPayments.SelectedRows[0];

            string details =
                "Payment ID: " + row.Cells["ID"].Value + "\n" +
                "Patient Name: " + row.Cells["Patient"].Value + "\n" +
                "Amount: " + row.Cells["Amount"].Value + "\n" +
                "Payment Method: " + row.Cells["Method"].Value + "\n" +
                "Payment Date: " + row.Cells["Date"].Value + "\n" +
                "Status: " + row.Cells["Status"].Value;

            MessageBox.Show(
                details,
                "Payment Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // SEARCH PAYMENTS
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                string patient =
                    row.Cells["Patient"].Value?.ToString() ?? "";

                string method =
                    row.Cells["Method"].Value?.ToString() ?? "";

                string status =
                    row.Cells["Status"].Value?.ToString() ?? "";

                row.Visible =
                    patient.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    method.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    status.Contains(search, StringComparison.OrdinalIgnoreCase);
            }
        }

        // SELECT PAYMENT
        private void DgvPayments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvPayments.SelectedRows[0];

            if (row.IsNewRow)
                return;

            if (row.Cells["PatientId"].Value != null)
            {
                cmbPatient.SelectedValue =
                    Convert.ToInt32(row.Cells["PatientId"].Value);
            }

            txtAmount.Text =
                row.Cells["Amount"].Value?.ToString() ?? "";

            cmbMethod.Text =
                row.Cells["Method"].Value?.ToString() ?? "";

            cmbStatus.Text =
                row.Cells["Status"].Value?.ToString() ?? "";

            if (DateTime.TryParse(
                row.Cells["Date"].Value?.ToString(), out DateTime date))
            {
                dtpDate.Value = date;
            }
        }

        // UPDATE TOTAL
        private void UpdateTotal()
        {
            lblTotal.Text = dgvPayments.Rows.Count.ToString();
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            cmbPatient.SelectedIndex = -1;
            txtAmount.Clear();

            cmbMethod.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;

            dtpDate.Value = DateTime.Today;

            dgvPayments.ClearSelection();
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

        private void PaymentsForm_Load(object sender, EventArgs e)
        {
        }
    }
}