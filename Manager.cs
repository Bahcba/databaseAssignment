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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace databaseAssignment
{
    public partial class Manager : Form
    {
        int id;
        int currentEmployeeID;
        string sqlconnect = @"Data Source=LAPTOP-QAPSP0JS;Initial Catalog=SE09201;Integrated Security=True";
        public Manager(int employeeID)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            currentEmployeeID = employeeID;
            dataGridView4.AllowUserToAddRows = false;
            dataGridView4.ReadOnly = true;
            dataGridView4.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView4.MultiSelect = false;

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// //////////Clear frame
        /// </summary>
        void cancel()
        {
            txtNameStaff.Clear();
            txtEmailStaff.Clear();
            txtPhoneNumberStaff.Clear();
            txtPasswordStaff.Clear();
            rdoActive.Checked = false;
            rdoInactive.Checked = false;
            rdoManager.Checked = false;
            rdoStaff.Checked = false;
        }
        void cancelShirt()
        {
            txtShirtName.Clear();
            txtShirtMaterials.Clear();
            txtShirtColor.Clear();
            txtShirtQuantity.Clear();
            txtShirtPrice.Clear();
            cbxShirtType.SelectedIndex = -1;
            cbxShirtSize.SelectedIndex = -1;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Quay về trang đăng nhập
                login loginform = new login();
                loginform.Show();

                this.Close();
            }
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            ShirtManagement.Visible = false;
            Sell.Visible = false;
            History.Visible = false;
            panelStaff.Visible = true;
            panelStaff.BringToFront();
            LoadStaffTable();
            cancel();
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnShirt_Click(object sender, EventArgs e)
        {
            panelStaff.Visible = false;
            Sell.Visible = false;
            History.Visible = false;
            ShirtManagement.Visible = true;
            ShirtManagement.BringToFront();
            LoadShirtTable();
            LoadShirtType();
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            panelStaff.Visible = false;
            ShirtManagement.Visible = false;
            History.Visible = false;
            Sell.Visible = true;
            Sell.BringToFront();
            LoadProductList();
            txtShirtPrice.Clear();
            txtNote.Clear();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            panelStaff.Visible = false;
            ShirtManagement.Visible = false;
            Sell.Visible = false;
            History.Visible = true;
            History.BringToFront();
            LoadInvoice();
            dataGridView6.Rows.Clear();
            txtInvoiceNote.Clear();
            txtPaymentDate.Clear();
            txtCreatedDate.Clear();
            txtTotalPay.Clear();
        }

        private void Manager_Load(object sender, EventArgs e)
        {
            LoadEmployeeInfo();
            LoadStaffTable();
            LoadShirtTable();
            LoadShirtType();
            LoadProductList();
            LoadInvoice();
            dataGridView6.Rows.Clear();

        }

        /// //////////////////////////////////////////////////////Load/////////////////////////////////////////////////////////////////////

        void LoadEmployeeInfo()
        {
            SqlConnection conn = new SqlConnection(sqlconnect);

            string sql = "SELECT EmployeeName, PhoneNumber, Email " +
                         "FROM Employee " +
                         "WHERE EmployeeID = @EmployeeID";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@EmployeeID", currentEmployeeID);

            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                lblName.Text = reader["EmployeeName"].ToString();
                lblPhone.Text = reader["PhoneNumber"].ToString();
                lblEmail.Text = reader["Email"].ToString();
            }

            reader.Close();
            conn.Close();
        }
        void LoadStaffTable()
        {
            //Tạo đối tượng kết nối
            SqlConnection conn = new SqlConnection(sqlconnect);
            //Mở kết nối
            conn.Open();
            //Tạo đối tượng SqlCommand để chứa và thực thi câu lệnh SQL
            SqlCommand sqlCommand = new SqlCommand();
            //Nội dung trong CommandType là câu lệnh SQL dạng văn bản
            sqlCommand.CommandType = CommandType.Text;
            //Viết câu lệnh truy vấn
            sqlCommand.CommandText =
            "SELECT EmployeeID, EmployeeName, Email, PhoneNumber, Status, Password, Role FROM Employee";
            //Gắn kết nối cho SqlCommand
            sqlCommand.Connection = conn;
            //Xóa dữ liệu cũ trong DataGridView
            dataGridView2.Rows.Clear();
            //Thực thi câu lệnh SQL và trả về SqlDataReader
            SqlDataReader sqlReader = sqlCommand.ExecuteReader();
            //Đọc dữ liệu từ SqlDataReader và hiển thị lên DataGridView
            while (sqlReader.Read())
            {
                //Dòng này lấy giá trị ở cột có chỉ số 0 của dòng hiện tại và lưu vào biến id kiểu int
                int id = sqlReader.GetInt32(0);
                //Dòng này lấy giá trị ở cột có chỉ số 1 của dòng hiện tại và lưu vào biến name kiểu string.
                string name = sqlReader.GetString(1);
                //Thêm dữ liệu vào DataGridView
                string email = sqlReader.GetString(2);
                string phone = sqlReader.GetString(3);
                bool status = sqlReader.GetBoolean(4);
                string password = sqlReader.GetString(5);
                bool role = sqlReader.GetBoolean(6);
                string nStatus;
                if (status == true)
                {
                    nStatus = "Active";
                }
                else
                {
                    nStatus = "Inactive";
                }

                // Kiểm tra Role
                string nRole;
                if (role == true)
                {
                    nRole = "Manager";
                }
                else
                {
                    nRole = "Staff";
                }
                dataGridView2.Rows.Add(id, name, email, phone, nStatus, password, nRole);
            }
            //Đóng SqlDataReader và ngăt kết nối
            sqlReader.Close();
            conn.Close();
        }

        void LoadShirtTable()
        {
            //Tạo đối tượng kết nối
            SqlConnection conn = new SqlConnection(sqlconnect);
            //Mở kết nối
            conn.Open();
            //Tạo đối tượng SqlCommand để chứa và thực thi câu lệnh SQL
            SqlCommand sqlCommand = new SqlCommand();
            //Nội dung trong CommandType là câu lệnh SQL dạng văn bản
            sqlCommand.CommandType = CommandType.Text;
            //Viết câu lệnh truy vấn
            sqlCommand.CommandText =
             @"SELECT 
        sd.ShirtDetailsID,
        sd.ShirtName,
        st.TypeName,
        sd.Size,
        sd.Color,
        sd.Material,
        sd.Quantity,
        sd.UnitPrice
      FROM ShirtDetails sd
      INNER JOIN ShirtType st ON sd.TypeID = st.TypeID";
            //Gắn kết nối cho SqlCommand
            sqlCommand.Connection = conn;
            //Xóa dữ liệu cũ trong DataGridView
            dataGridView1.Rows.Clear();
            //Thực thi câu lệnh SQL và trả về SqlDataReader
            SqlDataReader sqlReader = sqlCommand.ExecuteReader();
            //Đọc dữ liệu từ SqlDataReader và hiển thị lên DataGridView
            while (sqlReader.Read())
            {
                int ShirtDetailsID = sqlReader.GetInt32(0);
                string ShirtName = sqlReader.GetString(1);
                string TypeName = sqlReader.GetString(2);
                string ShirtSize = sqlReader.GetString(3);
                string ShirtColor = sqlReader.GetString(4);
                string ShirtMaterials = sqlReader.GetString(5);
                int ShirtQuantity = sqlReader.GetInt32(6);
                int ShirtPrice = sqlReader.GetInt32(7);
                //Đóng SqlDataReader và ngăt kết nối
                dataGridView1.Rows.Add(ShirtDetailsID, ShirtName, TypeName, ShirtSize, ShirtColor, ShirtMaterials, ShirtQuantity, ShirtPrice);
            }

            sqlReader.Close();
            conn.Close();
        }
        void LoadShirtType()
        {
            string sql = "SELECT TypeName FROM ShirtType";

            SqlConnection conn = new SqlConnection(sqlconnect);
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cbxShirtType.DataSource = dt;
            cbxShirtType.DisplayMember = "TypeName";
            cbxShirtType.ValueMember = "TypeName";
            cbxShirtType.SelectedIndex = -1;
        }

        void LoadProductList()
        {
            // Tạo đối tượng kết nối
            SqlConnection conn = new SqlConnection(sqlconnect);

            // Mở kết nối
            conn.Open();

            // Tạo đối tượng SqlCommand
            SqlCommand sqlCommand = new SqlCommand();

            // Câu lệnh SQL
            sqlCommand.CommandType = CommandType.Text;

            sqlCommand.CommandText =
            @"SELECT 
        sd.ShirtDetailsID,
        sd.ShirtName,
        st.TypeName,
        sd.Quantity,
        sd.Size,
        sd.Material,
        sd.Color,
        sd.UnitPrice
      FROM ShirtDetails sd
      INNER JOIN ShirtType st ON sd.TypeID = st.TypeID";

            // Gắn kết nối
            sqlCommand.Connection = conn;

            // Xóa dữ liệu cũ
            dataGridView3.Rows.Clear();

            // Thực thi câu lệnh
            SqlDataReader sqlReader = sqlCommand.ExecuteReader();

            // Đọc dữ liệu
            while (sqlReader.Read())
            {
                int ProductID = sqlReader.GetInt32(0);
                string ProductName = sqlReader.GetString(1);
                string ProductType = sqlReader.GetString(2);
                int ProductQuantity = sqlReader.GetInt32(3);
                string ProductSize = sqlReader.GetString(4);
                string ProductMaterials = sqlReader.GetString(5);
                string ProductColor = sqlReader.GetString(6);
                int ProductPrice = sqlReader.GetInt32(7);

                // Thêm dữ liệu vào DataGridView
                dataGridView3.Rows.Add(
                    ProductID,
                    ProductName,
                    ProductType,
                    ProductQuantity,
                    ProductSize,
                    ProductMaterials,
                    ProductColor,
                    ProductPrice
                );
            }

            sqlReader.Close();
            conn.Close();
        }

        void LoadInvoice()
        {
            // Tạo đối tượng kết nối
            SqlConnection conn = new SqlConnection(sqlconnect);

            // Mở kết nối
            conn.Open();

            // Tạo câu lệnh SQL
            SqlCommand sqlCommand = new SqlCommand();

            sqlCommand.CommandType = CommandType.Text;

            sqlCommand.CommandText = @"
        SELECT 
            i.InvoiceID,
            i.CreatedDate,
            i.PaymentDate,
            i.Subtotal,
            e.EmployeeName
        FROM Invoice i
        INNER JOIN Employee e
        ON i.EmployeeID = e.EmployeeID
        ORDER BY i.InvoiceID DESC";

            sqlCommand.Connection = conn;

            // Xóa dữ liệu cũ trên bảng
            dataGridView5.Rows.Clear();

            // Thực hiện truy vấn
            SqlDataReader sqlReader = sqlCommand.ExecuteReader();

            while (sqlReader.Read())
            {
                int InvoiceID = Convert.ToInt32(sqlReader["InvoiceID"]);

                DateTime CreatedDate = Convert.ToDateTime(
                    sqlReader["CreatedDate"]);

                string PaymentDate = "";

                if (sqlReader["PaymentDate"] != DBNull.Value)
                {
                    PaymentDate = Convert.ToDateTime(
                        sqlReader["PaymentDate"]).ToString("yyyy-MM-dd");
                }

                decimal Subtotal = Convert.ToDecimal(
                    sqlReader["Subtotal"]);

                string EmployeeName = Convert.ToString(
                    sqlReader["EmployeeName"]);

                // Thêm dữ liệu vào DataGridView
                dataGridView5.Rows.Add(
                    InvoiceID,
                    CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    PaymentDate,
                    Subtotal,
                    EmployeeName
                );
            }

            // Đóng kết nối
            sqlReader.Close();
            conn.Close();
        }

        void LoadInvoiceDetails(int invoiceID)
        {
            // Xóa dữ liệu cũ
            dataGridView6.Rows.Clear();

            // Xóa thông tin hóa đơn cũ
            txtCreatedDate.Clear();
            txtPaymentDate.Clear();
            txtTotalPay.Clear();
            txtInvoiceNote.Clear();

            SqlConnection conn = new SqlConnection(sqlconnect);

            string sql = "SELECT " +
                         "id.InvoiceDetailsID, " +
                         "sd.ShirtDetailsID, " +
                         "sd.ShirtName, " +
                         "sd.Size, " +
                         "sd.Color, " +
                         "sd.Material, " +
                         "sd.UnitPrice, " +
                         "id.Quantity, " +
                         "(sd.UnitPrice * id.Quantity) AS ThanhTien, " +
                         "i.Note, " +
                         "i.CreatedDate, " +
                         "i.PaymentDate, " +
                         "i.Subtotal " +
                         "FROM Invoice i " +
                         "LEFT JOIN InvoiceDetails id ON i.InvoiceID = id.InvoiceID " +
                         "LEFT JOIN ShirtDetails sd ON id.ShirtDetailsID = sd.ShirtDetailsID " +
                         "WHERE i.InvoiceID = @InvoiceID";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);

            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                // Hiển thị thông tin hóa đơn
                txtCreatedDate.Text = Convert.ToDateTime(reader["CreatedDate"])
                                      .ToString("dd/MM/yyyy HH:mm");

                txtPaymentDate.Text = Convert.ToDateTime(reader["PaymentDate"])
                                      .ToString("dd/MM/yyyy");

                txtTotalPay.Text = Convert.ToDecimal(reader["Subtotal"])
                                   .ToString("N0");

                txtInvoiceNote.Text = reader["Note"].ToString();

                // Kiểm tra hóa đơn có sản phẩm hay không
                if (reader["InvoiceDetailsID"] != DBNull.Value)
                {
                    dataGridView6.Rows.Add(
                        reader["InvoiceDetailsID"],
                        reader["ShirtDetailsID"],
                        reader["ShirtName"],
                        reader["Size"],
                        reader["Color"],
                        reader["Material"],
                        reader["UnitPrice"],
                        reader["Quantity"],
                        reader["ThanhTien"]
                    );
                }
            }

            reader.Close();
            conn.Close();
        }

        /// <summary>
        /// //////////////////////////////CellClick 
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            // Lấy dòng được click
            DataGridViewRow row = dataGridView2.Rows[e.RowIndex];

            id = Convert.ToInt32(row.Cells["EmployeeID"].Value);
            // Lấy ID và Name
            txtNameStaff.Text =
            row.Cells["EmployeeName"].Value.ToString();
            txtEmailStaff.Text =
            row.Cells["Email"].Value.ToString();
            txtPhoneNumberStaff.Text =
            row.Cells["PhoneNumber"].Value.ToString();
            txtPasswordStaff.Text =
            row.Cells["Password"].Value.ToString();

            string status = row.Cells["Status"].Value.ToString();

            if (status == "Active")
            {
                rdoActive.Checked = true;
            }
            else if (status == "Inactive")
            {
                rdoInactive.Checked = true;
            }
            else
            {
                MessageBox.Show("Invalid status value!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Lấy dữ liệu Role
            string role = row.Cells["Role"].Value.ToString();

            if (role == "Manager")
            {
                rdoManager.Checked = true;
            }
            else if (role == "Staff")
            {
                rdoStaff.Checked = true;
            }
            else
            {
                MessageBox.Show("Invalid role value!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra dòng được click
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count)
                return;

            // Lấy dòng được click
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // Kiểm tra dòng mới
            if (row.IsNewRow)
                return;

            // Lấy ShirtDetailsID
            id = Convert.ToInt32(row.Cells["ShirtDetailsID"].Value);

            // Lấy dữ liệu và đưa lên TextBox, ComboBox
            txtShirtName.Text = row.Cells["ShirtName"].Value.ToString();
            cbxShirtType.Text = row.Cells["TypeName"].Value.ToString();
            txtShirtQuantity.Text = row.Cells["ShirtQuantity"].Value.ToString();
            cbxShirtSize.Text = row.Cells["ShirtSize"].Value.ToString();
            txtShirtMaterials.Text = row.Cells["ShirtMaterials"].Value.ToString();
            txtShirtColor.Text = row.Cells["ShirtColor"].Value.ToString();
            txtShirtPrice.Text = row.Cells["ShirtPrice"].Value.ToString();

        }
        private void dataGridView5_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int invoiceID = Convert.ToInt32(
                dataGridView5.Rows[e.RowIndex].Cells[0].Value
            );

            LoadInvoiceDetails(invoiceID);
        }
        /// ///////////////ADD/////////////////


        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO Employee(EmployeeName, Email, PhoneNumber, Status, Password, Role)" +
                "VALUES(@name, @email, @phone, @status, @password, @role)";
            SqlConnection conn = new SqlConnection(sqlconnect);
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = txtNameStaff.Text;
            cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = txtEmailStaff.Text;
            cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 20).Value = txtPhoneNumberStaff.Text;
            bool status;
            if (rdoActive.Checked)
            {
                status = true;
            }
            else if (rdoInactive.Checked)
            {
                status = false;
            }
            else
            {
                DialogResult result = MessageBox.Show("Please select a status!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool role;
            if (rdoManager.Checked)
            {
                role = true;
            }
            else if (rdoStaff.Checked)
            {
                role = false;
            }
            else
            {
                DialogResult result = MessageBox.Show("Please select a role!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            cmd.Parameters.Add("@status", SqlDbType.Bit).Value = status;
            cmd.Parameters.Add("@role", SqlDbType.Bit).Value = role;
            cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100).Value = txtPasswordStaff.Text;

            conn.Open();
            int kq = cmd.ExecuteNonQuery();
            if (kq > 0)
            {
                MessageBox.Show("Employee added successfully!");
                LoadStaffTable();
                cancel();
            }
        }

        private void btnAddShirt_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtShirtName.Text))
            {
                MessageBox.Show("Please enter the name of the shirt!");
                txtShirtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cbxShirtType.Text))
            {
                MessageBox.Show("Please select the type of shirt!");
                cbxShirtType.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtShirtQuantity.Text))
            {
                MessageBox.Show("Please enter the quantity!");
                txtShirtQuantity.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cbxShirtSize.Text))
            {
                MessageBox.Show("Please select a shirt size!");
                cbxShirtSize.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtShirtMaterials.Text))
            {
                MessageBox.Show("Please enter the material!");
                txtShirtMaterials.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtShirtColor.Text))
            {
                MessageBox.Show("Please enter the shirt color!");
                txtShirtColor.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtShirtPrice.Text))
            {
                MessageBox.Show("Please enter the price of the shirt!");
                txtShirtPrice.Focus();
                return;
            }

            // Kiểm tra số lượng và giá phải là số nguyên
            int quantity, price;

            if (!int.TryParse(txtShirtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("The quantity must be an integer greater than 0!");
                txtShirtQuantity.Focus();
                return;
            }

            if (!int.TryParse(txtShirtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("The price of the shirt must be an integer greater than 0!");
                txtShirtPrice.Focus();
                return;
            }

            string sql = "INSERT INTO ShirtDetails(ShirtName, TypeID, Quantity, Size, Material, Color, UnitPrice) " +
             "VALUES(@name, (SELECT TypeID FROM ShirtType WHERE TypeName = @type), @quantity, @size, @material, @color, @price)";

            SqlConnection conn = new SqlConnection(sqlconnect);
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = txtShirtName.Text.Trim();
            cmd.Parameters.Add("@type", SqlDbType.NVarChar, 100).Value = cbxShirtType.Text;
            cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
            cmd.Parameters.Add("@size", SqlDbType.NVarChar, 10).Value = cbxShirtSize.Text;
            cmd.Parameters.Add("@material", SqlDbType.NVarChar, 80).Value = txtShirtMaterials.Text.Trim();
            cmd.Parameters.Add("@color", SqlDbType.NVarChar, 50).Value = txtShirtColor.Text.Trim();
            cmd.Parameters.Add("@price", SqlDbType.Int).Value = price;

            conn.Open();
            int kq = cmd.ExecuteNonQuery();

            if (kq > 0)
            {
                MessageBox.Show("Category added successfully!");
                LoadShirtTable();
                cancelShirt();
            }
            else
            {
                MessageBox.Show("Failed to add category!");
                return;
            }

            conn.Close();
        }
        private void btnS_Click(object sender, EventArgs e)
        {
            string note = txtNote.Text.Trim();
            // Kiểm tra giỏ hàng
            if (dataGridView4.Rows.Count == 0)
            {
                MessageBox.Show("Shopping cart is empty!");
                return;
            }

            // Tính tổng tiền
            decimal total = 0;

            foreach (DataGridViewRow row in dataGridView4.Rows)
            {
                int quantity = Convert.ToInt32(row.Cells[3].Value);
                decimal price = Convert.ToDecimal(row.Cells[7].Value);

                total += quantity * price;
            }

            // Xác nhận thanh toán
            DialogResult result = MessageBox.Show(
                "Total: " + total.ToString("N0") +
                "\nDo you want to sell these products?",
                "Confirm Sell",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                return;
            }

            SqlConnection conn = new SqlConnection(sqlconnect);

            conn.Open();

            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                // 1. Tạo Invoice
                string sqlInvoice = @"
            INSERT INTO Invoice
            (Subtotal, Status, Note, PaymentDate, EmployeeID)
            OUTPUT INSERTED.InvoiceID
            VALUES
            (@Subtotal, @Status, @Note, @PaymentDate, @EmployeeID)";

                SqlCommand cmdInvoice = new SqlCommand(
                    sqlInvoice, conn, transaction);

                cmdInvoice.Parameters.AddWithValue("@Subtotal", total);

                // Thay giá trị Status theo quy ước trong database của bạn
                cmdInvoice.Parameters.AddWithValue("@Status", 1);

                cmdInvoice.Parameters.AddWithValue("@Note", note);

                cmdInvoice.Parameters.AddWithValue("@PaymentDate", DateTime.Today);

                // Thay currentEmployeeID bằng biến EmployeeID hiện tại của form
                cmdInvoice.Parameters.AddWithValue("@EmployeeID", currentEmployeeID);

                int invoiceID = Convert.ToInt32(cmdInvoice.ExecuteScalar());


                // 2. Thêm từng sản phẩm vào InvoiceDetails
                foreach (DataGridViewRow row in dataGridView4.Rows)
                {
                    int shirtID = Convert.ToInt32(row.Cells[0].Value);
                    int quantity = Convert.ToInt32(row.Cells[3].Value);
                    decimal price = Convert.ToDecimal(row.Cells[7].Value);

                    decimal subTotal = quantity * price;


                    // 3. Trừ số lượng trong database
                    string sqlUpdate = @"
                UPDATE ShirtDetails
                SET Quantity = Quantity - @Quantity
                WHERE ShirtDetailsID = @ShirtDetailsID
                AND Quantity >= @Quantity";

                    SqlCommand cmdUpdate = new SqlCommand(
                        sqlUpdate, conn, transaction);

                    cmdUpdate.Parameters.AddWithValue("@Quantity", quantity);
                    cmdUpdate.Parameters.AddWithValue("@ShirtDetailsID", shirtID);

                    int checkStock = cmdUpdate.ExecuteNonQuery();

                    if (checkStock == 0)
                    {
                        throw new Exception(
                            "Not enough stock for product ID: " + shirtID);
                    }


                    // 4. Thêm chi tiết hóa đơn
                    string sqlDetails = @"
                INSERT INTO InvoiceDetails
                (Quantity, Subtotal, ShirtDetailsID, InvoiceID)
                VALUES
                (@Quantity, @Subtotal, @ShirtDetailsID, @InvoiceID)";

                    SqlCommand cmdDetails = new SqlCommand(
                        sqlDetails, conn, transaction);

                    cmdDetails.Parameters.AddWithValue("@Quantity", quantity);
                    cmdDetails.Parameters.AddWithValue("@Subtotal", subTotal);
                    cmdDetails.Parameters.AddWithValue("@ShirtDetailsID", shirtID);
                    cmdDetails.Parameters.AddWithValue("@InvoiceID", invoiceID);

                    cmdDetails.ExecuteNonQuery();
                }

                // 5. Hoàn thành tất cả thao tác
                transaction.Commit();

                MessageBox.Show("Sell successfully!");

                // Xóa giỏ hàng
                dataGridView4.Rows.Clear();

                // Tải lại danh sách sản phẩm
                LoadProductList();

                // Cập nhật tổng tiền
                CalculateSubTotal();
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                MessageBox.Show("Sell failed: " + ex.Message);
            }
            finally
            {
                txtSubTotal.Clear();
                txtNote.Clear();
                conn.Close();
            }
        }

        /// <summary>
        /// ///////////////////Update
        /// </summary>

        private void btnUpdateStaff_Click(object sender, EventArgs e)
        {
            // Bước 1: Lấy dữ liệu từ TextBox
            string name = txtNameStaff.Text.Trim();
            string email = txtEmailStaff.Text.Trim();
            string phonenumber = txtPhoneNumberStaff.Text.Trim();
            string password = txtPasswordStaff.Text.Trim();
            // Bước 2: Kiểm tra tên
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter the category name!");
                return;
            }
            // Bước 3: Kiểm tra Status
            bool status;
            if (rdoActive.Checked)
            {
                status = true;
            }
            else if (rdoInactive.Checked)
            {
                status = false;
            }
            else
            {
                DialogResult result = MessageBox.Show("Please select a status!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool role;
            if (rdoManager.Checked)
            {
                role = true;
            }
            else if (rdoStaff.Checked)
            {
                role = false;
            }
            else
            {
                DialogResult result = MessageBox.Show("Please select a role!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (id == currentEmployeeID)
            {
                if (role == false)
                {
                    MessageBox.Show("You cannot change your own role to Staff!");
                    return;
                }

                if (status == false)
                {
                    MessageBox.Show("You cannot deactivate your own account!");
                    return;
                }
            }
            // Bước 3: Viết câu lệnh SQL
            string sql = @"UPDATE Employee
               SET EmployeeName = @name,
                   Email = @email,
                   PhoneNumber = @phone,
                   Status = @status,
                   Password = @password,
                   Role = @role
               WHERE EmployeeID = @id";
            // Bước 4: Tạo kết nối và SqlCommand
            SqlConnection conn = new SqlConnection(sqlconnect);
            SqlCommand cmd = new SqlCommand(sql, conn);
            // Bước 5: Truyền tham số
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = txtNameStaff.Text;
            cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = txtEmailStaff.Text;
            cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 20).Value = txtPhoneNumberStaff.Text;
            cmd.Parameters.Add("@status", SqlDbType.Bit).Value = status;
            cmd.Parameters.Add("@role", SqlDbType.Bit).Value = role;
            cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100).Value = txtPasswordStaff.Text;

            // Bước 6: Mở kết nối
            conn.Open();
            // Bước 7: Thực hiện UPDATE
            int kq = cmd.ExecuteNonQuery();
            if (kq > 0)
            {
                MessageBox.Show("Staff updated successfully!");
                // Bước 8: Tải lại danh sách
                LoadStaffTable();
                // Bước 9: Xóa dữ liệu trên TextBox
                cancel();
            }
            else
            {
                MessageBox.Show("Could not find the garment that needs repair!");
            }
        }
        private void btnUpdateShirt_Click(object sender, EventArgs e)
        {
            // Bước 1: Lấy dữ liệu từ TextBox
            string name = txtShirtName.Text.Trim();
            string type = cbxShirtType.Text;
            string material = txtShirtMaterials.Text.Trim();
            string color = txtShirtColor.Text.Trim();

            // Bước 2: Kiểm tra tên áo
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter the shirt name!");
                txtShirtName.Focus();
                return;
            }

            // Bước 3: Kiểm tra loại áo
            if (string.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("Please select the type of shirt!");
                cbxShirtType.Focus();
                return;
            }

            // Bước 4: Kiểm tra số lượng
            int quantity;
            if (!int.TryParse(txtShirtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("The quantity must be an integer greater than 0!");
                txtShirtQuantity.Focus();
                return;
            }

            // Bước 5: Kiểm tra size
            if (string.IsNullOrWhiteSpace(cbxShirtSize.Text))
            {
                MessageBox.Show("Please select a shirt size!");
                cbxShirtSize.Focus();
                return;
            }

            // Bước 6: Kiểm tra chất liệu
            if (string.IsNullOrWhiteSpace(material))
            {
                MessageBox.Show("Please enter the material!");
                txtShirtMaterials.Focus();
                return;
            }

            // Bước 7: Kiểm tra màu sắc
            if (string.IsNullOrWhiteSpace(color))
            {
                MessageBox.Show("Please enter the shirt color!");
                txtShirtColor.Focus();
                return;
            }

            // Bước 8: Kiểm tra giá
            int price;
            if (!int.TryParse(txtShirtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("The price of the shirt must be an integer greater than 0!");
                txtShirtPrice.Focus();
                return;
            }

            // Bước 9: Viết câu lệnh SQL
            string sql = @"UPDATE ShirtDetails
       SET ShirtName = @name,
           TypeID = (SELECT TypeID FROM ShirtType WHERE TypeName = @type),
           Quantity = @quantity,
           Size = @size,
           Material = @material,
           Color = @color,
           UnitPrice = @price
       WHERE ShirtDetailsID = @id";

            // Bước 10: Tạo kết nối và SqlCommand
            SqlConnection conn = new SqlConnection(sqlconnect);
            SqlCommand cmd = new SqlCommand(sql, conn);

            // Bước 11: Truyền tham số
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
            cmd.Parameters.Add("@type", SqlDbType.NVarChar, 100).Value = type;
            cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
            cmd.Parameters.Add("@size", SqlDbType.NVarChar, 10).Value = cbxShirtSize.Text;
            cmd.Parameters.Add("@material", SqlDbType.NVarChar, 80).Value = material;
            cmd.Parameters.Add("@color", SqlDbType.NVarChar, 50).Value = color;
            cmd.Parameters.Add("@price", SqlDbType.Int).Value = price;

            // Bước 12: Mở kết nối
            conn.Open();

            // Bước 13: Thực hiện UPDATE
            int kq = cmd.ExecuteNonQuery();

            if (kq > 0)
            {
                MessageBox.Show("Shirt updated successfully!");

                // Bước 14: Tải lại danh sách
                LoadShirtTable();

                // Bước 15: Xóa dữ liệu trên TextBox
                cancelShirt();
            }
            else
            {
                MessageBox.Show("Could not find the garment that needs repair!");
            }

            conn.Close();
        }
        private void btnSellUpd_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn sản phẩm chưa
            if (dataGridView4.CurrentRow == null ||
                dataGridView4.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a product in shopping cart!");
                return;
            }

            // Lấy dữ liệu từ Shopping Cart
            int shirtID = Convert.ToInt32(
                dataGridView4.CurrentRow.Cells[0].Value);

            int oldQuantity = Convert.ToInt32(
                dataGridView4.CurrentRow.Cells[3].Value);

            // Tìm sản phẩm trong Product List
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (Convert.ToInt32(row.Cells[0].Value) == shirtID)
                {
                    // Lấy số lượng tồn kho trực tiếp từ Product List
                    int stock = Convert.ToInt32(row.Cells[3].Value);

                    // Tổng số lượng có thể chọn
                    int maxQuantity = stock + oldQuantity;

                    // Nhập số lượng mới
                    int? newQuantity = NhapSoLuong(100000);

                    if (newQuantity == null)
                    {
                        return;
                    }

                    // Kiểm tra số lượng
                    if (newQuantity.Value <= 0)
                    {
                        MessageBox.Show("Quantity must be greater than 0!");
                        return;
                    }

                    if (newQuantity.Value > maxQuantity)
                    {
                        MessageBox.Show(
                            "Not enough stock! Available quantity: " + maxQuantity);
                        return;
                    }

                    // Tính số lượng chênh lệch
                    int difference = newQuantity.Value - oldQuantity;

                    // Cập nhật số lượng tồn kho trên Product List
                    row.Cells[3].Value = stock - difference;

                    // Cập nhật số lượng trong Shopping Cart
                    dataGridView4.CurrentRow.Cells[3].Value = newQuantity.Value;

                    // Cập nhật thành tiền
                    decimal price = Convert.ToDecimal(
                        dataGridView4.CurrentRow.Cells[7].Value);

                    dataGridView4.CurrentRow.Cells[8].Value =
                        price * newQuantity.Value;

                    // Cập nhật tổng tiền
                    CalculateSubTotal();

                    MessageBox.Show("Update quantity successfully!");

                    return;
                }
            }

            MessageBox.Show("Product not found!");
        }
        /// <summary>
        /// ///////////////////Delete
        /// </summary>

        private void btnDeleteStaff_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Please select an employee to delete!");
                return;
            }

            // Get EmployeeID from the selected row
            int id = Convert.ToInt32(dataGridView2.CurrentRow.Cells["EmployeeID"].Value);

            // Confirm before deleting
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this employee?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(sqlconnect))
                {
                    try
                    {
                        conn.Open();

                        // Check whether the employee has any invoices
                        string checkSql = "SELECT COUNT(*) FROM Invoice WHERE EmployeeID = @id";

                        SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                        checkCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            // Deactivate the employee instead of deleting
                            string updateSql = "UPDATE Employee SET Status = 0 WHERE EmployeeID = @id";

                            SqlCommand updateCmd = new SqlCommand(updateSql, conn);
                            updateCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                            updateCmd.ExecuteNonQuery();

                            MessageBox.Show(
                                "This employee has existing invoices. The account has been deactivated instead of deleted!",
                                "Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                        else
                        {
                            // Delete the employee if there are no invoices
                            string deleteSql = "DELETE FROM Employee WHERE EmployeeID = @id";

                            SqlCommand deleteCmd = new SqlCommand(deleteSql, conn);
                            deleteCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                            deleteCmd.ExecuteNonQuery();

                            MessageBox.Show(
                                "Employee deleted successfully!",
                                "Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }

                        LoadStaffTable();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
        private void btnDeleteShirt_Click(object sender, EventArgs e)
        {
            // Kiểm tra dòng được chọn
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn áo cần xóa!");
                return;
            }

            // Lấy ShirtDetailsID từ dòng được chọn
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ShirtDetailsID"].Value);

            // Xác nhận trước khi xóa
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this shirt?",
                "Notification",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                string sql = "DELETE FROM ShirtDetails WHERE ShirtDetailsID = @id";

                using (SqlConnection conn = new SqlConnection(sqlconnect))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                    conn.Open();

                    int kq = cmd.ExecuteNonQuery();

                    if (kq > 0)
                    {
                        MessageBox.Show("Shirt successfully removed!");
                        LoadShirtTable();
                        cancelShirt();
                    }
                    else
                    {
                        MessageBox.Show("Could not find the shirt to delete!");
                    }
                }
            }
        }
        private void btnSellDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn sản phẩm trong giỏ hàng chưa
            if (dataGridView4.CurrentRow == null ||
                dataGridView4.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a product in shopping cart!");
                return;
            }

            // Lấy ID và số lượng sản phẩm trong giỏ hàng
            int shirtID = Convert.ToInt32(
                dataGridView4.CurrentRow.Cells[0].Value);

            int quantity = Convert.ToInt32(
                dataGridView4.CurrentRow.Cells[3].Value);

            // Tìm sản phẩm trong Product List
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (Convert.ToInt32(row.Cells[0].Value) == shirtID)
                {
                    // Cộng trả số lượng về Product List
                    int oldStock = Convert.ToInt32(row.Cells[3].Value);

                    row.Cells[3].Value = oldStock + quantity;

                    break;
                }
            }

            // Xóa sản phẩm khỏi Shopping Cart
            dataGridView4.Rows.Remove(dataGridView4.CurrentRow);

            // Cập nhật tổng tiền
            CalculateSubTotal();

            MessageBox.Show("Product deleted from shopping cart!");
        }
        /// <summary>
        /// ///// Loadcart (SELL)
        /// </summary>
        /// 
        int? NhapSoLuong(int soLuongTon)
        {
            Form f = new Form();
            f.Text = "Enter Quantity";
            f.Size = new Size(280, 180);
            f.StartPosition = FormStartPosition.CenterParent;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;

            Label lbl = new Label();
            lbl.Text = "Enter quantity:";
            lbl.Location = new Point(15, 15);
            lbl.AutoSize = true;

            System.Windows.Forms.TextBox txtQuantity = new System.Windows.Forms.TextBox();
            txtQuantity.Location = new Point(15, 45);
            txtQuantity.Width = 230;

            System.Windows.Forms.Button btnOK = new System.Windows.Forms.Button();
            btnOK.Text = "Confirm";
            btnOK.Location = new Point(15, 85);

            btnOK.Click += (s, e) =>
            {
                int quantity;

                if (txtQuantity.Text == "")
                {
                    MessageBox.Show("Please enter quantity!");
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out quantity))
                {
                    MessageBox.Show("Please enter numbers only!");
                    return;
                }

                if (quantity <= 0)
                {
                    MessageBox.Show("Quantity must be greater than 0!");
                    return;
                }

                if (quantity > soLuongTon)
                {
                    MessageBox.Show("Not enough stock! Available quantity: " + soLuongTon);
                    return;
                }

                f.DialogResult = DialogResult.OK;
                f.Close();
            };

            System.Windows.Forms.Button btnCancel = new System.Windows.Forms.Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(145, 85);
            btnCancel.DialogResult = DialogResult.Cancel;

            f.Controls.Add(lbl);
            f.Controls.Add(txtQuantity);
            f.Controls.Add(btnOK);
            f.Controls.Add(btnCancel);

            f.AcceptButton = btnOK;
            f.CancelButton = btnCancel;

            if (f.ShowDialog(this) == DialogResult.OK)
            {
                return Convert.ToInt32(txtQuantity.Text);
            }

            return null;
        }

        private void ShirtManagement_Enter(object sender, EventArgs e)
        {
        }
        /// <summary>
        /// /Refresh
        /// </summary>

        private void btnRefreshShirt_Click(object sender, EventArgs e)
        {
            LoadShirtType();
            LoadShirtTable();
            cancelShirt();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadStaffTable();
            cancel();
        }

        private void btnAddShirtType_Click(object sender, EventArgs e)
        {
            AddType f = new AddType(currentEmployeeID);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }
        /// <summary>
        /// ////////////////////////////Sellll
        /// </summary>

        private void button11_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn sản phẩm chưa
            if (dataGridView3.CurrentRow == null ||
                dataGridView3.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a product!");
                return;
            }

            // Lấy dòng sản phẩm được chọn
            DataGridViewRow selectedRow = dataGridView3.CurrentRow;

            // Lấy thông tin sản phẩm
            int shirtID = Convert.ToInt32(selectedRow.Cells[0].Value);
            string shirtName = selectedRow.Cells[1].Value.ToString();
            string typeName = selectedRow.Cells[2].Value.ToString();
            int stock = Convert.ToInt32(selectedRow.Cells[3].Value);
            string size = selectedRow.Cells[4].Value.ToString();
            string material = selectedRow.Cells[5].Value.ToString();
            string color = selectedRow.Cells[6].Value.ToString();
            decimal price = Convert.ToDecimal(selectedRow.Cells[7].Value);

            // Kiểm tra tồn kho
            if (stock <= 0)
            {
                MessageBox.Show("This product is out of stock!");
                return;
            }

            // Kiểm tra sản phẩm đã có trong giỏ hàng chưa
            foreach (DataGridViewRow row in dataGridView4.Rows)
            {
                if (Convert.ToInt32(row.Cells[0].Value) == shirtID)
                {
                    MessageBox.Show("This product is already in the shopping cart!");
                    return;
                }
            }

            // Nhập số lượng
            int? quantity = NhapSoLuong(stock);

            if (quantity == null)
            {
                return;
            }

            // Tính thành tiền
            decimal subTotal = price * quantity.Value;

            // Thêm sản phẩm vào Shopping Cart
            dataGridView4.Rows.Add(
                shirtID,
                shirtName,
                typeName,
                quantity.Value,
                size,
                material,
                color,
                price,
                subTotal
            );

            // Trừ số lượng tồn kho tạm thời trên Product List
            selectedRow.Cells[3].Value = stock - quantity.Value;

            // Cập nhật tổng tiền
            CalculateSubTotal();

            MessageBox.Show("Product added to shopping cart!");
        }
            void CalculateSubTotal()
        {
            decimal subTotal = 0;

            foreach (DataGridViewRow row in dataGridView4.Rows)
            {
                if (!row.IsNewRow)
                {
                    subTotal += Convert.ToDecimal(row.Cells[8].Value);
                }
            }

            txtSubTotal.Text = subTotal.ToString("N0");
        }

        /// <summary>
        /// //////////////////Search
        /// </summary>

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (!row.IsNewRow)
                {
                    string shirtName = Convert.ToString(row.Cells[1].Value).ToLower();
                    string typeName = Convert.ToString(row.Cells[2].Value).ToLower();

                    if (shirtName.Contains(search) || typeName.Contains(search))
                    {
                        row.Visible = true;
                    }
                    else
                    {
                        row.Visible = false;
                    }
                }
            }
        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtSearchShirt_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchShirt.Text.Trim();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    string shirtName = Convert.ToString(row.Cells["ShirtName"].Value);
                    string typeName = Convert.ToString(row.Cells["TypeName"].Value);

                    bool result = shirtName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                               || typeName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;

                    row.Visible = result;
                }
            }
        }

        /// <summary>
        /// ////////////////////////////
        /// </summary>




    }
}
