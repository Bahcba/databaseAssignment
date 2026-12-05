namespace databaseAssignment
{
    partial class Staff
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Staff));
            this.Main = new System.Windows.Forms.Panel();
            this.Menu = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnSell = new System.Windows.Forms.Button();
            this.lblEmail = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Sell = new System.Windows.Forms.Panel();
            this.btnAddCart = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.CartShirtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartMaterials = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Subtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductMaterials = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSubTotal = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.History = new System.Windows.Forms.Panel();
            this.txtInvoiceNote = new System.Windows.Forms.TextBox();
            this.txtCreatedDate = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtPaymentDate = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.dataGridView5 = new System.Windows.Forms.DataGridView();
            this.label29 = new System.Windows.Forms.Label();
            this.dataGridView6 = new System.Windows.Forms.DataGridView();
            this.txtTotalPay = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.InvoiceID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PaymentDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceEmployeeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceDetailsID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceShirtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceShirtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceShirtSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceShirtColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceShirtMaterials = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceShirtUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceShirtQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceShirtTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Main.SuspendLayout();
            this.Menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.Sell.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            this.History.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView6)).BeginInit();
            this.SuspendLayout();
            // 
            // Main
            // 
            this.Main.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.Main.Controls.Add(this.Menu);
            this.Main.Controls.Add(this.Sell);
            this.Main.Controls.Add(this.History);
            this.Main.Location = new System.Drawing.Point(0, -2);
            this.Main.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Main.Name = "Main";
            this.Main.Size = new System.Drawing.Size(1059, 514);
            this.Main.TabIndex = 12;
            // 
            // Menu
            // 
            this.Menu.Controls.Add(this.btnLogout);
            this.Menu.Controls.Add(this.btnHistory);
            this.Menu.Controls.Add(this.btnSell);
            this.Menu.Controls.Add(this.lblEmail);
            this.Menu.Controls.Add(this.label6);
            this.Menu.Controls.Add(this.lblPhone);
            this.Menu.Controls.Add(this.lblName);
            this.Menu.Controls.Add(this.label3);
            this.Menu.Controls.Add(this.label2);
            this.Menu.Controls.Add(this.pictureBox1);
            this.Menu.Controls.Add(this.label1);
            this.Menu.Location = new System.Drawing.Point(0, 4);
            this.Menu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Menu.Name = "Menu";
            this.Menu.Size = new System.Drawing.Size(204, 510);
            this.Menu.TabIndex = 37;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Red;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.Azure;
            this.btnLogout.Location = new System.Drawing.Point(11, 436);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(187, 42);
            this.btnLogout.TabIndex = 22;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistory.Location = new System.Drawing.Point(8, 350);
            this.btnHistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(187, 31);
            this.btnHistory.TabIndex = 21;
            this.btnHistory.Text = "History";
            this.btnHistory.UseVisualStyleBackColor = true;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnSell
            // 
            this.btnSell.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSell.Location = new System.Drawing.Point(8, 302);
            this.btnSell.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSell.Name = "btnSell";
            this.btnSell.Size = new System.Drawing.Size(187, 31);
            this.btnSell.TabIndex = 20;
            this.btnSell.Text = "Sell";
            this.btnSell.UseVisualStyleBackColor = true;
            this.btnSell.Click += new System.EventHandler(this.btnSell_Click);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(88, 268);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(45, 18);
            this.lblEmail.TabIndex = 15;
            this.lblEmail.Text = "Email";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(29, 268);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 18);
            this.label6.TabIndex = 14;
            this.label6.Text = "Email:";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.Location = new System.Drawing.Point(88, 251);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(55, 18);
            this.lblPhone.TabIndex = 13;
            this.lblPhone.Text = "Phone ";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(88, 233);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(48, 18);
            this.lblName.TabIndex = 12;
            this.lblName.Text = "Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(29, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 18);
            this.label3.TabIndex = 11;
            this.label3.Text = "Phone:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(19, 203);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 29);
            this.label2.TabIndex = 10;
            this.label2.Text = "Mambo Store";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(8, 7);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(187, 191);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 233);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 18);
            this.label1.TabIndex = 9;
            this.label1.Text = "Name:";
            // 
            // Sell
            // 
            this.Sell.Controls.Add(this.btnAddCart);
            this.Sell.Controls.Add(this.txtSearch);
            this.Sell.Controls.Add(this.label21);
            this.Sell.Controls.Add(this.label15);
            this.Sell.Controls.Add(this.btnUpdate);
            this.Sell.Controls.Add(this.btnDelete);
            this.Sell.Controls.Add(this.btnAdd);
            this.Sell.Controls.Add(this.dataGridView4);
            this.Sell.Controls.Add(this.txtNote);
            this.Sell.Controls.Add(this.label28);
            this.Sell.Controls.Add(this.dataGridView3);
            this.Sell.Controls.Add(this.txtSubTotal);
            this.Sell.Controls.Add(this.label4);
            this.Sell.Controls.Add(this.label26);
            this.Sell.Location = new System.Drawing.Point(205, 12);
            this.Sell.Margin = new System.Windows.Forms.Padding(4);
            this.Sell.Name = "Sell";
            this.Sell.Size = new System.Drawing.Size(853, 502);
            this.Sell.TabIndex = 38;
            // 
            // btnAddCart
            // 
            this.btnAddCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCart.Location = new System.Drawing.Point(603, 207);
            this.btnAddCart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAddCart.Name = "btnAddCart";
            this.btnAddCart.Size = new System.Drawing.Size(208, 32);
            this.btnAddCart.TabIndex = 45;
            this.btnAddCart.Text = "Add into Shopping Cart";
            this.btnAddCart.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddCart.UseVisualStyleBackColor = true;
            this.btnAddCart.Click += new System.EventHandler(this.btnAddCart_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(274, 242);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(558, 22);
            this.txtSearch.TabIndex = 42;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(148, 242);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(120, 18);
            this.label21.TabIndex = 41;
            this.label21.Text = "Enter shirt name:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(16, 239);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(126, 25);
            this.label15.TabIndex = 40;
            this.label15.Text = "Product List";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(343, 4);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(159, 32);
            this.btnUpdate.TabIndex = 39;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.button10_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(508, 4);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(159, 32);
            this.btnDelete.TabIndex = 38;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(673, 3);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(159, 32);
            this.btnAdd.TabIndex = 37;
            this.btnAdd.Text = "Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dataGridView4
            // 
            this.dataGridView4.AllowUserToAddRows = false;
            this.dataGridView4.AllowUserToDeleteRows = false;
            this.dataGridView4.AllowUserToResizeColumns = false;
            this.dataGridView4.AllowUserToResizeRows = false;
            this.dataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CartShirtID,
            this.CartName,
            this.CartType,
            this.CartQuantity,
            this.CartSize,
            this.CartMaterials,
            this.CartColor,
            this.CartUnitPrice,
            this.Subtotal});
            this.dataGridView4.Location = new System.Drawing.Point(20, 42);
            this.dataGridView4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.ReadOnly = true;
            this.dataGridView4.RowHeadersWidth = 51;
            this.dataGridView4.RowTemplate.Height = 24;
            this.dataGridView4.Size = new System.Drawing.Size(812, 122);
            this.dataGridView4.TabIndex = 36;
            // 
            // CartShirtID
            // 
            this.CartShirtID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CartShirtID.HeaderText = "ShirtID";
            this.CartShirtID.MinimumWidth = 6;
            this.CartShirtID.Name = "CartShirtID";
            this.CartShirtID.ReadOnly = true;
            // 
            // CartName
            // 
            this.CartName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CartName.HeaderText = "Name";
            this.CartName.MinimumWidth = 6;
            this.CartName.Name = "CartName";
            this.CartName.ReadOnly = true;
            // 
            // CartType
            // 
            this.CartType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CartType.HeaderText = "Type";
            this.CartType.MinimumWidth = 6;
            this.CartType.Name = "CartType";
            this.CartType.ReadOnly = true;
            // 
            // CartQuantity
            // 
            this.CartQuantity.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CartQuantity.HeaderText = "Quantity";
            this.CartQuantity.MinimumWidth = 6;
            this.CartQuantity.Name = "CartQuantity";
            this.CartQuantity.ReadOnly = true;
            // 
            // CartSize
            // 
            this.CartSize.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CartSize.HeaderText = "Size";
            this.CartSize.MinimumWidth = 6;
            this.CartSize.Name = "CartSize";
            this.CartSize.ReadOnly = true;
            // 
            // CartMaterials
            // 
            this.CartMaterials.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CartMaterials.HeaderText = "Materials";
            this.CartMaterials.MinimumWidth = 6;
            this.CartMaterials.Name = "CartMaterials";
            this.CartMaterials.ReadOnly = true;
            // 
            // CartColor
            // 
            this.CartColor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CartColor.HeaderText = "Color";
            this.CartColor.MinimumWidth = 6;
            this.CartColor.Name = "CartColor";
            this.CartColor.ReadOnly = true;
            // 
            // CartUnitPrice
            // 
            this.CartUnitPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CartUnitPrice.HeaderText = "UnitPrice";
            this.CartUnitPrice.MinimumWidth = 6;
            this.CartUnitPrice.Name = "CartUnitPrice";
            this.CartUnitPrice.ReadOnly = true;
            // 
            // Subtotal
            // 
            this.Subtotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Subtotal.HeaderText = "Subtotal";
            this.Subtotal.MinimumWidth = 6;
            this.Subtotal.Name = "Subtotal";
            this.Subtotal.ReadOnly = true;
            // 
            // txtNote
            // 
            this.txtNote.Location = new System.Drawing.Point(98, 202);
            this.txtNote.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(435, 22);
            this.txtNote.TabIndex = 35;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(48, 203);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(44, 18);
            this.label28.TabIndex = 34;
            this.label28.Text = "Note:";
            // 
            // dataGridView3
            // 
            this.dataGridView3.AllowUserToAddRows = false;
            this.dataGridView3.AllowUserToDeleteRows = false;
            this.dataGridView3.AllowUserToResizeColumns = false;
            this.dataGridView3.AllowUserToResizeRows = false;
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ProductID,
            this.ProductName,
            this.ProductType,
            this.ProductQuantity,
            this.ProductSize,
            this.ProductMaterials,
            this.ProductColor,
            this.ProductPrice});
            this.dataGridView3.Location = new System.Drawing.Point(21, 284);
            this.dataGridView3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 51;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(811, 197);
            this.dataGridView3.TabIndex = 18;
            // 
            // ProductID
            // 
            this.ProductID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ProductID.HeaderText = "ShirtID";
            this.ProductID.MinimumWidth = 6;
            this.ProductID.Name = "ProductID";
            this.ProductID.ReadOnly = true;
            // 
            // ProductName
            // 
            this.ProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ProductName.HeaderText = "Name";
            this.ProductName.MinimumWidth = 6;
            this.ProductName.Name = "ProductName";
            this.ProductName.ReadOnly = true;
            // 
            // ProductType
            // 
            this.ProductType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ProductType.HeaderText = "Type";
            this.ProductType.MinimumWidth = 6;
            this.ProductType.Name = "ProductType";
            this.ProductType.ReadOnly = true;
            // 
            // ProductQuantity
            // 
            this.ProductQuantity.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ProductQuantity.HeaderText = "Quantity";
            this.ProductQuantity.MinimumWidth = 6;
            this.ProductQuantity.Name = "ProductQuantity";
            this.ProductQuantity.ReadOnly = true;
            // 
            // ProductSize
            // 
            this.ProductSize.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ProductSize.HeaderText = "Size";
            this.ProductSize.MinimumWidth = 6;
            this.ProductSize.Name = "ProductSize";
            this.ProductSize.ReadOnly = true;
            // 
            // ProductMaterials
            // 
            this.ProductMaterials.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ProductMaterials.HeaderText = "Materials";
            this.ProductMaterials.MinimumWidth = 6;
            this.ProductMaterials.Name = "ProductMaterials";
            this.ProductMaterials.ReadOnly = true;
            // 
            // ProductColor
            // 
            this.ProductColor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ProductColor.HeaderText = "Color";
            this.ProductColor.MinimumWidth = 6;
            this.ProductColor.Name = "ProductColor";
            this.ProductColor.ReadOnly = true;
            // 
            // ProductPrice
            // 
            this.ProductPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ProductPrice.HeaderText = "UnitPrice";
            this.ProductPrice.MinimumWidth = 6;
            this.ProductPrice.Name = "ProductPrice";
            this.ProductPrice.ReadOnly = true;
            // 
            // txtSubTotal
            // 
            this.txtSubTotal.Location = new System.Drawing.Point(98, 175);
            this.txtSubTotal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSubTotal.Name = "txtSubTotal";
            this.txtSubTotal.Size = new System.Drawing.Size(435, 22);
            this.txtSubTotal.TabIndex = 32;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(47, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 18);
            this.label4.TabIndex = 24;
            this.label4.Text = "Total:";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(16, 4);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(151, 25);
            this.label26.TabIndex = 24;
            this.label26.Text = "Shopping Cart";
            // 
            // History
            // 
            this.History.Controls.Add(this.txtInvoiceNote);
            this.History.Controls.Add(this.txtCreatedDate);
            this.History.Controls.Add(this.label23);
            this.History.Controls.Add(this.txtPaymentDate);
            this.History.Controls.Add(this.label24);
            this.History.Controls.Add(this.dataGridView5);
            this.History.Controls.Add(this.label29);
            this.History.Controls.Add(this.dataGridView6);
            this.History.Controls.Add(this.txtTotalPay);
            this.History.Controls.Add(this.label30);
            this.History.Controls.Add(this.label31);
            this.History.Location = new System.Drawing.Point(205, 12);
            this.History.Margin = new System.Windows.Forms.Padding(4);
            this.History.Name = "History";
            this.History.Size = new System.Drawing.Size(835, 481);
            this.History.TabIndex = 47;
            // 
            // txtInvoiceNote
            // 
            this.txtInvoiceNote.Location = new System.Drawing.Point(83, 444);
            this.txtInvoiceNote.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtInvoiceNote.Name = "txtInvoiceNote";
            this.txtInvoiceNote.Size = new System.Drawing.Size(680, 22);
            this.txtInvoiceNote.TabIndex = 45;
            // 
            // txtCreatedDate
            // 
            this.txtCreatedDate.Location = new System.Drawing.Point(148, 186);
            this.txtCreatedDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCreatedDate.Name = "txtCreatedDate";
            this.txtCreatedDate.Size = new System.Drawing.Size(289, 22);
            this.txtCreatedDate.TabIndex = 44;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(48, 222);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(75, 18);
            this.label23.TabIndex = 43;
            this.label23.Text = "Sub Total:";
            // 
            // txtPaymentDate
            // 
            this.txtPaymentDate.Location = new System.Drawing.Point(553, 186);
            this.txtPaymentDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPaymentDate.Name = "txtPaymentDate";
            this.txtPaymentDate.Size = new System.Drawing.Size(256, 22);
            this.txtPaymentDate.TabIndex = 42;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(443, 187);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(105, 18);
            this.label24.TabIndex = 41;
            this.label24.Text = "Payment Date:";
            // 
            // dataGridView5
            // 
            this.dataGridView5.AllowUserToAddRows = false;
            this.dataGridView5.AllowUserToDeleteRows = false;
            this.dataGridView5.AllowUserToResizeColumns = false;
            this.dataGridView5.AllowUserToResizeRows = false;
            this.dataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView5.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.InvoiceID,
            this.CreatedDate,
            this.PaymentDate,
            this.Total,
            this.InvoiceEmployeeName});
            this.dataGridView5.Location = new System.Drawing.Point(20, 42);
            this.dataGridView5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView5.Name = "dataGridView5";
            this.dataGridView5.RowHeadersWidth = 51;
            this.dataGridView5.RowTemplate.Height = 24;
            this.dataGridView5.Size = new System.Drawing.Size(791, 134);
            this.dataGridView5.TabIndex = 36;
            this.dataGridView5.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView5_CellClick);
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(43, 446);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(44, 18);
            this.label29.TabIndex = 34;
            this.label29.Text = "Note:";
            // 
            // dataGridView6
            // 
            this.dataGridView6.AllowUserToAddRows = false;
            this.dataGridView6.AllowUserToDeleteRows = false;
            this.dataGridView6.AllowUserToResizeColumns = false;
            this.dataGridView6.AllowUserToResizeRows = false;
            this.dataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView6.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.InvoiceDetailsID,
            this.InvoiceShirtID,
            this.InvoiceShirtName,
            this.InvoiceShirtSize,
            this.InvoiceShirtColor,
            this.InvoiceShirtMaterials,
            this.InvoiceShirtUnitPrice,
            this.InvoiceShirtQuantity,
            this.InvoiceShirtTotal});
            this.dataGridView6.Location = new System.Drawing.Point(20, 250);
            this.dataGridView6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView6.Name = "dataGridView6";
            this.dataGridView6.RowHeadersWidth = 51;
            this.dataGridView6.RowTemplate.Height = 24;
            this.dataGridView6.Size = new System.Drawing.Size(797, 182);
            this.dataGridView6.TabIndex = 18;
            // 
            // txtTotalPay
            // 
            this.txtTotalPay.Location = new System.Drawing.Point(129, 220);
            this.txtTotalPay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTotalPay.Name = "txtTotalPay";
            this.txtTotalPay.Size = new System.Drawing.Size(680, 22);
            this.txtTotalPay.TabIndex = 32;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(48, 187);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(99, 18);
            this.label30.TabIndex = 24;
            this.label30.Text = "Created Date:";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.Location = new System.Drawing.Point(352, 10);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(155, 25);
            this.label31.TabIndex = 24;
            this.label31.Text = "List of invoices";
            // 
            // InvoiceID
            // 
            this.InvoiceID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceID.HeaderText = "ID";
            this.InvoiceID.MinimumWidth = 6;
            this.InvoiceID.Name = "InvoiceID";
            this.InvoiceID.ReadOnly = true;
            // 
            // CreatedDate
            // 
            this.CreatedDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CreatedDate.HeaderText = "Created Date";
            this.CreatedDate.MinimumWidth = 6;
            this.CreatedDate.Name = "CreatedDate";
            this.CreatedDate.ReadOnly = true;
            // 
            // PaymentDate
            // 
            this.PaymentDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PaymentDate.HeaderText = "Payment Date";
            this.PaymentDate.MinimumWidth = 6;
            this.PaymentDate.Name = "PaymentDate";
            this.PaymentDate.ReadOnly = true;
            // 
            // Total
            // 
            this.Total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Total.HeaderText = "Total";
            this.Total.MinimumWidth = 6;
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            // 
            // InvoiceEmployeeName
            // 
            this.InvoiceEmployeeName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceEmployeeName.HeaderText = "Employee Name";
            this.InvoiceEmployeeName.MinimumWidth = 6;
            this.InvoiceEmployeeName.Name = "InvoiceEmployeeName";
            this.InvoiceEmployeeName.ReadOnly = true;
            // 
            // InvoiceDetailsID
            // 
            this.InvoiceDetailsID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceDetailsID.HeaderText = "DetailsID";
            this.InvoiceDetailsID.MinimumWidth = 6;
            this.InvoiceDetailsID.Name = "InvoiceDetailsID";
            this.InvoiceDetailsID.ReadOnly = true;
            // 
            // InvoiceShirtID
            // 
            this.InvoiceShirtID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceShirtID.HeaderText = "ShirtID";
            this.InvoiceShirtID.MinimumWidth = 6;
            this.InvoiceShirtID.Name = "InvoiceShirtID";
            this.InvoiceShirtID.ReadOnly = true;
            // 
            // InvoiceShirtName
            // 
            this.InvoiceShirtName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceShirtName.HeaderText = "Shirt Name";
            this.InvoiceShirtName.MinimumWidth = 6;
            this.InvoiceShirtName.Name = "InvoiceShirtName";
            this.InvoiceShirtName.ReadOnly = true;
            // 
            // InvoiceShirtSize
            // 
            this.InvoiceShirtSize.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceShirtSize.HeaderText = "Size";
            this.InvoiceShirtSize.MinimumWidth = 6;
            this.InvoiceShirtSize.Name = "InvoiceShirtSize";
            this.InvoiceShirtSize.ReadOnly = true;
            // 
            // InvoiceShirtColor
            // 
            this.InvoiceShirtColor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceShirtColor.HeaderText = "Color";
            this.InvoiceShirtColor.MinimumWidth = 6;
            this.InvoiceShirtColor.Name = "InvoiceShirtColor";
            this.InvoiceShirtColor.ReadOnly = true;
            // 
            // InvoiceShirtMaterials
            // 
            this.InvoiceShirtMaterials.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceShirtMaterials.HeaderText = "Materials";
            this.InvoiceShirtMaterials.MinimumWidth = 6;
            this.InvoiceShirtMaterials.Name = "InvoiceShirtMaterials";
            this.InvoiceShirtMaterials.ReadOnly = true;
            // 
            // InvoiceShirtUnitPrice
            // 
            this.InvoiceShirtUnitPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceShirtUnitPrice.HeaderText = "Unit Price";
            this.InvoiceShirtUnitPrice.MinimumWidth = 6;
            this.InvoiceShirtUnitPrice.Name = "InvoiceShirtUnitPrice";
            this.InvoiceShirtUnitPrice.ReadOnly = true;
            // 
            // InvoiceShirtQuantity
            // 
            this.InvoiceShirtQuantity.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceShirtQuantity.HeaderText = "Quantity";
            this.InvoiceShirtQuantity.MinimumWidth = 6;
            this.InvoiceShirtQuantity.Name = "InvoiceShirtQuantity";
            this.InvoiceShirtQuantity.ReadOnly = true;
            // 
            // InvoiceShirtTotal
            // 
            this.InvoiceShirtTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.InvoiceShirtTotal.HeaderText = "Total";
            this.InvoiceShirtTotal.MinimumWidth = 6;
            this.InvoiceShirtTotal.Name = "InvoiceShirtTotal";
            this.InvoiceShirtTotal.ReadOnly = true;
            // 
            // Staff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1059, 511);
            this.Controls.Add(this.Main);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Staff";
            this.Text = "Staff";
            this.Load += new System.EventHandler(this.Staff_Load);
            this.Main.ResumeLayout(false);
            this.Menu.ResumeLayout(false);
            this.Menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.Sell.ResumeLayout(false);
            this.Sell.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            this.History.ResumeLayout(false);
            this.History.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView6)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Main;
        private System.Windows.Forms.Panel Menu;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnSell;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel Sell;
        private System.Windows.Forms.Button btnAddCart;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dataGridView4;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.TextBox txtSubTotal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Panel History;
        private System.Windows.Forms.TextBox txtInvoiceNote;
        private System.Windows.Forms.TextBox txtCreatedDate;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtPaymentDate;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.DataGridView dataGridView5;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.DataGridView dataGridView6;
        private System.Windows.Forms.TextBox txtTotalPay;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductMaterials;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartShirtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartName;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartType;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartMaterials;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn Subtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn PaymentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceEmployeeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceDetailsID;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceShirtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceShirtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceShirtSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceShirtColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceShirtMaterials;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceShirtUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceShirtQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceShirtTotal;
    }
}