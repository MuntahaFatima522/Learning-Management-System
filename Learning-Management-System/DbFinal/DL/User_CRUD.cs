using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using MySql.Data.MySqlClient;

namespace DbFinal.DL
{
    internal class User_CRUD : ICRUD<User>
    {
        public void Add(User usr)
        {
            string insertQuery = $"INSERT INTO users (FullName, Email, PasswordHash, RoleID, Phone, Address) " +
                                 $"VALUES ('{usr.FullName}', '{usr.Email}', '{usr.PasswordHash}', '{usr.Role_id}', '{usr.Phone}', '{usr.Address}')";
            DatabaseHelper.Instance.Update(insertQuery);
        }

        public void Update(User usr)
        {
            string updateQuery = $"UPDATE users SET " +
                                 $"FullName = '{usr.FullName}', " +
                                 $"Email = '{usr.Email}', " +
                                 $"Phone = '{usr.Phone}', " +
                                 $"Address = '{usr.Address}' " +
                                 $"WHERE UserID = {usr.UserID}";
            DatabaseHelper.Instance.Update(updateQuery);
        }

        public void Delete(int userID)
        {
            string deleteQuery = $"DELETE FROM users WHERE UserID = {userID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }
        public static DataTable GetTeacherID()
        {
            string query = $"SELECT * FROM users WHERE RoleID=2";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetUsersByRole(int role)
        {
            string query = $"call stp_GetUsersByRole({role})";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static (bool, int,int,string) Login(string username, string password)
        {
            string query = $"SELECT * FROM Users WHERE FullName = '{username}'";

            using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
            {
                if (reader.Read())
                {
                    string storedHash = reader["PasswordHash"].ToString();
                    int storedRoleID = Convert.ToInt32(reader["RoleID"]);
                    int UserID = Convert.ToInt32(reader["UserID"]);
                    string email=reader["email"].ToString();

                    if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                    {
                        return (true, storedRoleID, UserID,email);
                    }
                    else
                    {
                        MessageBox.Show("Invalid Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("User Not Found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return (false, -1, -1,"");
        }
        public static bool IsEmailExists(string email)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM users WHERE Email = '{email}'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking email: " + ex.Message);
            }
            return false;
        }
        public static bool IsUserNameExists(string user_name)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM users WHERE FullName = '{user_name}'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking user name: " + ex.Message);
            }
            return false;
        }
        public static bool checkPassword(string Pass)
        {
            bool hasDigit = false;
            bool hasAlphabet = false;
            bool hasCharacter = false;
            for (int i = 0; i < Pass.Length; i++)
            {
                if (Pass[i] >= '0' && Pass[i] <= '9')
                {
                    hasDigit = true;
                }
                if ((Pass[i] >= 'A' && Pass[i] <= 'Z') || (Pass[i] >= 'a' && Pass[i] <= 'z'))
                {
                    hasAlphabet = true;
                }
                if (Pass[i] == '/' || Pass[i] == '_' || Pass[i] == '.' || Pass[i] == '@' || Pass[i] == '*' || Pass[i] == '+' || Pass[i] == '-' || Pass[i] == '&' || Pass[i] == '^' || Pass[i] == '!' || Pass[i] == '%' || Pass[i] == '#' || Pass[i] == ';' || Pass[i] == '>' || Pass[i] == '<')
                {
                    hasCharacter = true;
                }
            }
            return (hasDigit && hasAlphabet && hasCharacter);
        }
        public static bool IsValidContact(string contact)
        {
            return Regex.IsMatch(contact, @"^(\+92|0)\d{10}$");
        }

        public static DataRow GetUserRowByRole(int user,int role)
        {
            string query = $"SELECT * FROM users WHERE RoleID = '{role}' AND UserID={user}";
            try
            {
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    if (dt.Rows.Count > 0)
                        return dt.Rows[0];

                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static DataTable GetTeachersForEnrolledCourses(int studentId,int courseId)
        {
            string query = $@"
                        SELECT DISTINCT u.UserID as TeacherID, u.FullName as TeacherName
                        FROM enrollments e
                        JOIN course_teachers ct ON e.CourseID = ct.CourseID
                        JOIN users u ON ct.TeacherID = u.UserID
                        WHERE e.StudentID = {studentId} AND e.CourseID = {courseId}";

            return DatabaseHelper.Instance.GetDataTable(query);

        }
        public static DataTable GetStudentsForSelectedCourse(int courseId)
        {
            string query = $@"
        SELECT DISTINCT u.UserID AS StudentID, u.FullName AS StudentName
        FROM enrollments e
        JOIN users u ON e.StudentID = u.UserID
        WHERE e.CourseID = {courseId}";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable DisplayAllUserReport()
        {
         string query = $@"Select * from view_user_report";

            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static bool ResetPassword(string username, string email, string newPassword)
        {
            try
            {
                string checkQuery = "SELECT UserID, Email FROM users WHERE FullName = @username";
                using (MySqlConnection conn = DatabaseHelper.Instance.getConnection())
                {
                    using (MySqlCommand cmd = new MySqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string dbEmail = reader["Email"].ToString();
                                int userId = Convert.ToInt32(reader["UserID"]);

                                if (dbEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
                                {
                                    reader.Close();

                                   
                                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

                                   
                                    string updateQuery = @"UPDATE users SET PasswordHash = @newPassword WHERE UserID = @userId AND Email = @email";

                                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                                    {
                                        updateCmd.Parameters.AddWithValue("@newPassword", hashedPassword);
                                        updateCmd.Parameters.AddWithValue("@userId", userId);
                                        updateCmd.Parameters.AddWithValue("@email", email);

                                        return updateCmd.ExecuteNonQuery() > 0;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting password: " + ex.Message);
            }

            return false;
        }


    }
}
