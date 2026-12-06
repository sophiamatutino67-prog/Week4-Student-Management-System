
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class DatabaseHelper
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Week4DB;Integrated Security=True;TrustServerCertificate=True;";

        // ADD STUDENT
        public bool AddStudent(string fullName, string course, int yearLevel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Students (FullName, Course, YearLevel)
                                 VALUES (@FullName, @Course, @YearLevel)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                    command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = course;
                    command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = yearLevel;

                    connection.Open();
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // GET ALL STUDENTS
        public DataTable GetAllStudents()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        // UPDATE STUDENT
        public bool UpdateStudent(int studentId, string fullName, string course, int yearLevel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Students
                                 SET FullName = @FullName,
                                     Course = @Course,
                                     YearLevel = @YearLevel
                                 WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                    command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = course;
                    command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = yearLevel;
                    command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

                    connection.Open();
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // DELETE STUDENT
        public bool DeleteStudent(int studentId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

                    connection.Open();
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }
    }
}
