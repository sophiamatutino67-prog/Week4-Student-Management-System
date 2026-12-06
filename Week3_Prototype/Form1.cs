
using System;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class frmQueue : Form
    {
        public frmQueue()
        {
            InitializeComponent();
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
                    lblStatus.Text = "Student added successfully.";
                }
            }
            catch (Exception)
            {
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
                lblStatus.Text = "Student records loaded.";
            }
            catch (Exception)
            {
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

                    lblStatus.Text = "Student updated successfully.";
                }
                else
                {
                    MessageBox.Show("No student record was updated.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception)
            {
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

                        lblStatus.Text = "Student deleted successfully.";
                    }
                    else
                    {
                        MessageBox.Show("No student record was deleted.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Unable to delete student. Please check your database connection.",
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    lblStatus.Text = "Error deleting student.";
                }
            }
        }

        // EXISTING DESIGNER EVENTS
        private void Form1_Load(object sender, EventArgs e)
        {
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
