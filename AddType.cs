using Microsoft.SqlServer.Server;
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
    public partial class AddType : Form
    {
        string sqlconnect = @"Data Source=LAPTOP-QAPSP0JS;Initial Catalog=SE09201;Integrated Security=True";
        int currentEmployeeID;
        public AddType(int employeeID)
        {
            InitializeComponent();
            this.currentEmployeeID = employeeID;
        }
        String typeName;

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddType.Text))
            {
                MessageBox.Show("Please enter the name of the shirt type!");
                txtAddType.Focus();
                return;
            }

            // Lấy tên loại áo từ TextBox
            typeName = txtAddType.Text.Trim();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to add the shirt type '" + typeName + "'?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                string sql = "INSERT INTO ShirtType(TypeName, EmployeeID) VALUES(@name, @employeeID)";

                using (SqlConnection conn = new SqlConnection(sqlconnect))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = typeName;
                    cmd.Parameters.Add("@employeeID", SqlDbType.Int).Value = currentEmployeeID;

                    conn.Open();

                    int kq = cmd.ExecuteNonQuery();

                    if (kq > 0)
                    {
                        MessageBox.Show("Successfully added the shirt type!");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Another failed clothing item!");
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
