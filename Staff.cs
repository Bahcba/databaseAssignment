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
    public partial class Staff : Form
    {

        int currentEmployeeID;
        string sqlconnect = @"Data Source=LAPTOP-QAPSP0JS;Initial Catalog=SE09201;Integrated Security=True";

        public Staff(int employeeID)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            currentEmployeeID = employeeID;
            dataGridView4.AllowUserToAddRows = false;
            dataGridView4.ReadOnly = true;
            dataGridView4.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView4.MultiSelect = false;
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            Sell.Visible = true;
            History.Visible = false;

            Sell.BringToFront();
            LoadProductList();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            Sell.Visible = false;
            History.Visible = true;

            History.BringToFront();

            // Tải danh sách hóa đơn
            LoadInvoice();

            // Xóa thông tin hóa đơn cũ
            dataGridView6.Rows.Clear();
            txtInvoiceNote.Clear();
            txtPaymentDate.Clear();
            txtCreatedDate.Clear();
            txtTotalPay.Clear();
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
        /// Load
        /// </summary>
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


        private void button10_Click(object sender, EventArgs e)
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
        /// ADD
        /// </summary>

        private void btnAddCart_Click(object sender, EventArgs e)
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


        private void Staff_Load(object sender, EventArgs e)
        {
            LoadEmployeeInfo();
            LoadProductList();
            LoadInvoice();
        }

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

        private void btnDelete_Click(object sender, EventArgs e)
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

        private void btnAdd_Click(object sender, EventArgs e)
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
    }
}
