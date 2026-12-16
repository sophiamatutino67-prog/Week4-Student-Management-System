using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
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

        // CREATE USER WITH SALTED PBKDF2 HASH
        public bool CreateUser(string username, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = HashPassword(password, salt);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Users (Username, Salt, Hash)
                                 VALUES (@Username, @Salt, @Hash)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                    command.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = salt;
                    command.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = hash;

                    connection.Open();
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // VALIDATE LOGIN WITH SALTED PBKDF2 HASH
        public bool ValidateLogin(string username, string password)
        {
            byte[] storedSalt = null;
            byte[] storedHash = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Salt, Hash FROM Users WHERE Username = @Username";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            storedSalt = (byte[])reader["Salt"];
                            storedHash = (byte[])reader["Hash"];
                        }
                    }
                }
            }

            if (storedSalt == null || storedHash == null)
            {
                return false;
            }

            byte[] computedHash = HashPassword(password, storedSalt);
            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }

        // SHARED PBKDF2 HELPER (600,000 iterations, SHA-256, 32-byte output)
        private byte[] HashPassword(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                600_000,
                HashAlgorithmName.SHA256,
                32);
        }
    }
}