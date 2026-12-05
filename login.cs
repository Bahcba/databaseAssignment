using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace databaseAssignment
{
    public partial class login : Form
    {
        public login()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string loginname = txtName.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(loginname) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password!");
                return;
            }

            try
            {
                using (SqlConnection conn = Program.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT EmployeeID, EmployeeName, Status, Role
                           FROM Employee
                           WHERE EmployeeName = @EmployeeName
                           AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeName", loginname);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int employeeID =
                                    Convert.ToInt32(reader["EmployeeID"]);

                                string employeeName =
                                    reader["EmployeeName"].ToString();

                                bool status =
                                    Convert.ToBoolean(reader["Status"]);

                                bool role =
                                    Convert.ToBoolean(reader["Role"]);

                                if (!status)
                                {
                                    MessageBox.Show("The account is no longer active!");
                                    return;
                                }

                                MessageBox.Show(
                                    "Login successful! Hello " + employeeName);

                                if (role)
                                {
                                    Manager frm = new Manager(employeeID);
                                    frm.Show();
                                }
                                else
                                {
                                    Staff frm = new Staff(employeeID);
                                    frm.Show();
                                }

                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Incorrect username or password!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection or query error: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the program?",
                "Confirm exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

    }
}
