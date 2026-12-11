using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutomatedPatientDoctorSystem.Forms
{
    public partial class PatientsForm : Form
    {
        public PatientsForm()
        {
            InitializeComponent();
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter Patient Name:");
            if (string.IsNullOrWhiteSpace(name))
                return;

            string age = Microsoft.VisualBasic.Interaction.InputBox("Enter Patient Age:");
            string gender = Microsoft.VisualBasic.Interaction.InputBox("Enter Gender:");
            string phone = Microsoft.VisualBasic.Interaction.InputBox("Enter Phone:");
            string address = Microsoft.VisualBasic.Interaction.InputBox("Enter Address:");

            if (!int.TryParse(age, out int patientAge) || patientAge <= 0)
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            dgvPatients.Rows.Add(
                dgvPatients.Rows.Count + 1,
                name,
                patientAge,
                gender,
                phone,
                address
            );

            MessageBox.Show("Patient added successfully!");
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvPatients.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string name = row.Cells[1].Value?.ToString().ToLower() ?? "";
                string phone = row.Cells[4].Value?.ToString() ?? "";

                row.Visible = name.Contains(searchText) || phone.Contains(searchText);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                dgvPatients.Rows.RemoveAt(
                    dgvPatients.SelectedRows[0].Index);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            DataGridViewRow row = dgvPatients.SelectedRows[0];

            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new patient name:", "Edit Patient",
                row.Cells[1].Value?.ToString());

            if (string.IsNullOrWhiteSpace(name))
                return;

            row.Cells[1].Value = name;

            MessageBox.Show("Patient updated successfully!");
        }

        private void btnViewPatient_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a patient first.",
                    "No Patient Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DataGridViewRow row = dgvPatients.SelectedRows[0];

            string patientInfo =
                "Patient ID: " + row.Cells[0].Value + "\n" +
                "Name: " + row.Cells[1].Value + "\n" +
                "Age: " + row.Cells[2].Value + "\n" +
                "Gender: " + row.Cells[3].Value + "\n" +
                "Phone: " + row.Cells[4].Value + "\n" +
                "Address: " + row.Cells[5].Value;

            MessageBox.Show(
                patientInfo,
                "Patient Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void sidebarControl1_Load(object sender, EventArgs e)
        {

        }

        private void lblSearchPatients_Click(object sender, EventArgs e)
        {

        }
    }
}

