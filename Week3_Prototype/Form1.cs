using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class frmQueue : Form
    {
        private readonly string currentUser = "Guest";

        public frmQueue()
        {
            InitializeComponent();
        }

        public frmQueue(string username) : this()
        {
            currentUser = username;
            lblStatus.Text = $"User: {currentUser} | Version: {Application.ProductVersion}";
        }

        // ADD STUDENT
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string course = txtCourse.Text.Trim();
            string yearText = txtYearLevel.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(course) ||
                string.IsNullOrWhiteSpace(yearText))
            {
                MessageBox.Show("Please fill in all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (fullName.Length > 100 || course.Length > 20)
            {
                MessageBox.Show("Full Name must not exceed 100 characters and Course must not exceed 20 characters.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(yearText, out int yearLevel) ||
                yearLevel < 1 || yearLevel > 4)
            {
                MessageBox.Show("Year Level must be a number from 1 to 4.",
                    "Invalid Year Level",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper db = new DatabaseHelper();

                if (db.AddStudent(fullName, course, yearLevel))
                {
                    MessageBox.Show("Student added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtFullName.Clear();
                    txtCourse.Clear();
                    txtYearLevel.Clear();

                    dgvStudents.DataSource = db.GetAllStudents();
                    lblStatus.Text = $"Student added. | User: {currentUser} | v{Application.ProductVersion}";
                }
            }
            catch (Exception ex)
            {
                LogEvent("ERROR", $"Failed to add student ({fullName}): {ex.Message}");
                MessageBox.Show("Unable to add student. Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                lblStatus.Text = "Error adding student.";
            }
        }

        // VIEW STUDENTS
        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db = new DatabaseHelper();

                dgvStudents.DataSource = db.GetAllStudents();
                lblStatus.Text = $"Student records loaded. | User: {currentUser} | v{Application.ProductVersion}";
            }
            catch (Exception ex)
            {
                LogEvent("ERROR", $"Failed to load students: {ex.Message}");
                MessageBox.Show("Unable to load student records. Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                lblStatus.Text = "Error loading student records.";
            }
        }

        // UPDATE STUDENT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student from the table first.",
                    "No Student Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string fullName = txtFullName.Text.Trim();
            string course = txtCourse.Text.Trim();
            string yearText = txtYearLevel.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(course) ||
                string.IsNullOrWhiteSpace(yearText))
            {
                MessageBox.Show("Please fill in all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (fullName.Length > 100 || course.Length > 20)
            {
                MessageBox.Show("Full Name must not exceed 100 characters and Course must not exceed 20 characters.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(yearText, out int yearLevel) ||
                yearLevel < 1 || yearLevel > 4)
            {
                MessageBox.Show("Year Level must be a number from 1 to 4.",
                    "Invalid Year Level",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int studentId = Convert.ToInt32(
                    dgvStudents.CurrentRow.Cells["StudentId"].Value);

                DatabaseHelper db = new DatabaseHelper();

                bool success = db.UpdateStudent(
                    studentId, fullName, course, yearLevel);

                if (success)
                {
                    MessageBox.Show("Student updated successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    dgvStudents.DataSource = db.GetAllStudents();

                    txtFullName.Clear();
                    txtCourse.Clear();
                    txtYearLevel.Clear();

                    lblStatus.Text = $"Student updated. | User: {currentUser} | v{Application.ProductVersion}";
                }
                else
                {
                    MessageBox.Show("No student record was updated.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                LogEvent("ERROR", $"Failed to update student: {ex.Message}");
                MessageBox.Show("Unable to update student. Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                lblStatus.Text = "Error updating student.";
            }
        }

        // DELETE STUDENT
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student from the table first.",
                    "No Student Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int studentId = Convert.ToInt32(
                dgvStudents.CurrentRow.Cells["StudentId"].Value);

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper db = new DatabaseHelper();

                    bool success = db.DeleteStudent(studentId);

                    if (success)
                    {
                        MessageBox.Show("Student deleted successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        dgvStudents.DataSource = db.GetAllStudents();

                        txtFullName.Clear();
                        txtCourse.Clear();
                        txtYearLevel.Clear();

                        lblStatus.Text = $"Student deleted. | User: {currentUser} | v{Application.ProductVersion}";
                    }
                    else
                    {
                        MessageBox.Show("No student record was deleted.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    LogEvent("ERROR", $"Failed to delete student ID {studentId}: {ex.Message}");
                    MessageBox.Show("Unable to delete student. Please check your database connection.",
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    lblStatus.Text = "Error deleting student.";
                }
            }
        }

        // EXPORT CSV REPORT
        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dgvStudents.Rows.Count == 0)
            {
                MessageBox.Show("No records available to export.",
                    "Export CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName = $"Students_Report_{DateTime.Now:yyyyMMdd}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportDataGridViewToCsv(dgvStudents, sfd.FileName);
                        lblStatus.Text = $"Report exported to CSV. | User: {currentUser} | v{Application.ProductVersion}";
                        MessageBox.Show("Report exported successfully.",
                            "Export CSV",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        LogEvent("ERROR", $"CSV export failed: {ex.Message}");
                        MessageBox.Show("Unable to export report. Please check file permissions or close the file if it is open.",
                            "Export Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        lblStatus.Text = "Error exporting report.";
                    }
                }
            }
        }

        private void ExportDataGridViewToCsv(DataGridView dgv, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"\"Student Management System Report - Generated {DateTime.Now:yyyy-MM-dd HH:mm}\"");

            var headers = new string[dgv.Columns.Count];
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                headers[i] = EscapeCsvField(dgv.Columns[i].HeaderText);
            }
            sb.AppendLine(string.Join(",", headers));

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                var fields = new string[dgv.Columns.Count];
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    string val = row.Cells[i].Value?.ToString() ?? "";
                    fields[i] = EscapeCsvField(val);
                }
                sb.AppendLine(string.Join(",", fields));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private string EscapeCsvField(string field)
        {
            string escaped = field.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }

        private void LogEvent(string level, string message)
        {
            try
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "StudentManagementSystem");
                Directory.CreateDirectory(folder);

                string logPath = Path.Combine(folder, "app.log");
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] v{Application.ProductVersion} - {message}{Environment.NewLine}";
                File.AppendAllText(logPath, line);
            }
            catch
            {
            }
        }

        // EXISTING DESIGNER EVENTS
        private void Form1_Load(object sender, EventArgs e)
        {
            lblStatus.Text = $"User: {currentUser} | Version: {Application.ProductVersion}";
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}