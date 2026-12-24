namespace ConsoleApp6_Desktop.Forms
{
    partial class SellProductsForm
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
            lblSaleId = new System.Windows.Forms.Label();
            txtSaleId = new System.Windows.Forms.TextBox();
            lblDate = new System.Windows.Forms.Label();
            txtDate = new System.Windows.Forms.TextBox();
            lblAvailableProducts = new System.Windows.Forms.Label();
            dgvProducts = new System.Windows.Forms.DataGridView();
            colProdId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colProdName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colProdCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colProdPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colProdStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblSelectedProductHeading = new System.Windows.Forms.Label();
            lblProductIdCaption = new System.Windows.Forms.Label();
            lblProductIdValue = new System.Windows.Forms.Label();
            lblProductNameCaption = new System.Windows.Forms.Label();
            lblProductNameValue = new System.Windows.Forms.Label();
            lblUnitPriceCaption = new System.Windows.Forms.Label();
            lblUnitPriceValue = new System.Windows.Forms.Label();
            lblStockCaption = new System.Windows.Forms.Label();
            lblAvailableStockValue = new System.Windows.Forms.Label();
            lblQuantity = new System.Windows.Forms.Label();
            txtQuantity = new System.Windows.Forms.TextBox();
            lblItemTotalCaption = new System.Windows.Forms.Label();
            lblItemTotalValue = new System.Windows.Forms.Label();
            btnAddToCart = new System.Windows.Forms.Button();
            lblCartHeading = new System.Windows.Forms.Label();
            dgvCart = new System.Windows.Forms.DataGridView();
            colCartProdId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCartProdName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCartPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCartQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCartTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblSaleTotalCaption = new System.Windows.Forms.Label();
            lblSaleTotalValue = new System.Windows.Forms.Label();
            btnCreateSale = new System.Windows.Forms.Button();
            btnResetSale = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // lblSaleId
            // 
            lblSaleId.AutoSize = true;
            lblSaleId.Location = new System.Drawing.Point(16, 18);
            lblSaleId.Name = "lblSaleId";
            lblSaleId.Size = new System.Drawing.Size(48, 15);
            lblSaleId.TabIndex = 0;
            lblSaleId.Text = "Sale ID:";
            // 
            // txtSaleId
            // 
            txtSaleId.Location = new System.Drawing.Point(75, 15);
            txtSaleId.Name = "txtSaleId";
            txtSaleId.Size = new System.Drawing.Size(110, 23);
            txtSaleId.TabIndex = 1;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new System.Drawing.Point(210, 18);
            lblDate.Name = "lblDate";
            lblDate.Size = new System.Drawing.Size(104, 15);
            lblDate.TabIndex = 2;
            lblDate.Text = "Date (yyyy-MM-dd):";
            // 
            // txtDate
            // 
            txtDate.Location = new System.Drawing.Point(325, 15);
            txtDate.Name = "txtDate";
            txtDate.Size = new System.Drawing.Size(130, 23);
            txtDate.TabIndex = 3;
            // 
            // lblAvailableProducts
            // 
            lblAvailableProducts.AutoSize = true;
            lblAvailableProducts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblAvailableProducts.Location = new System.Drawing.Point(16, 52);
            lblAvailableProducts.Name = "lblAvailableProducts";
            lblAvailableProducts.Size = new System.Drawing.Size(124, 17);
            lblAvailableProducts.TabIndex = 4;
            lblAvailableProducts.Text = "Available Products";
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colProdId,
            colProdName,
            colProdCategory,
            colProdPrice,
            colProdStock});
            dgvProducts.Location = new System.Drawing.Point(16, 74);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new System.Drawing.Size(440, 260);
            dgvProducts.TabIndex = 5;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            dgvProducts.KeyDown += dgvProducts_KeyDown;
            // 
            // colProdId
            // 
            colProdId.HeaderText = "ID";
            colProdId.Name = "colProdId";
            colProdId.ReadOnly = true;
            // 
            // colProdName
            // 
            colProdName.HeaderText = "Name";
            colProdName.Name = "colProdName";
            colProdName.ReadOnly = true;
            // 
            // colProdCategory
            // 
            colProdCategory.HeaderText = "Category";
            colProdCategory.Name = "colProdCategory";
            colProdCategory.ReadOnly = true;
            // 
            // colProdPrice
            // 
            colProdPrice.HeaderText = "Price";
            colProdPrice.Name = "colProdPrice";
            colProdPrice.ReadOnly = true;
            // 
            // colProdStock
            // 
            colProdStock.HeaderText = "Stock";
            colProdStock.Name = "colProdStock";
            colProdStock.ReadOnly = true;
            // 
            // lblSelectedProductHeading
            // 
            lblSelectedProductHeading.AutoSize = true;
            lblSelectedProductHeading.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblSelectedProductHeading.Location = new System.Drawing.Point(16, 350);
            lblSelectedProductHeading.Name = "lblSelectedProductHeading";
            lblSelectedProductHeading.Size = new System.Drawing.Size(113, 17);
            lblSelectedProductHeading.TabIndex = 6;
            lblSelectedProductHeading.Text = "Selected Product";
            // 
            // lblProductIdCaption
            // 
            lblProductIdCaption.AutoSize = true;
            lblProductIdCaption.Location = new System.Drawing.Point(16, 378);
            lblProductIdCaption.Name = "lblProductIdCaption";
            lblProductIdCaption.Size = new System.Drawing.Size(66, 15);
            lblProductIdCaption.TabIndex = 7;
            lblProductIdCaption.Text = "Product ID:";
            // 
            // lblProductIdValue
            // 
            lblProductIdValue.AutoSize = true;
            lblProductIdValue.Location = new System.Drawing.Point(92, 378);
            lblProductIdValue.Name = "lblProductIdValue";
            lblProductIdValue.Size = new System.Drawing.Size(13, 15);
            lblProductIdValue.TabIndex = 8;
            lblProductIdValue.Text = "-";
            // 
            // lblProductNameCaption
            // 
            lblProductNameCaption.AutoSize = true;
            lblProductNameCaption.Location = new System.Drawing.Point(180, 378);
            lblProductNameCaption.Name = "lblProductNameCaption";
            lblProductNameCaption.Size = new System.Drawing.Size(42, 15);
            lblProductNameCaption.TabIndex = 9;
            lblProductNameCaption.Text = "Name:";
            // 
            // lblProductNameValue
            // 
            lblProductNameValue.AutoSize = true;
            lblProductNameValue.Location = new System.Drawing.Point(230, 378);
            lblProductNameValue.Name = "lblProductNameValue";
            lblProductNameValue.Size = new System.Drawing.Size(13, 15);
            lblProductNameValue.TabIndex = 10;
            lblProductNameValue.Text = "-";
            // 
            // lblUnitPriceCaption
            // 
            lblUnitPriceCaption.AutoSize = true;
            lblUnitPriceCaption.Location = new System.Drawing.Point(16, 405);
            lblUnitPriceCaption.Name = "lblUnitPriceCaption";
            lblUnitPriceCaption.Size = new System.Drawing.Size(36, 15);
            lblUnitPriceCaption.TabIndex = 11;
            lblUnitPriceCaption.Text = "Price:";
            // 
            // lblUnitPriceValue
            // 
            lblUnitPriceValue.AutoSize = true;
            lblUnitPriceValue.Location = new System.Drawing.Point(92, 405);
            lblUnitPriceValue.Name = "lblUnitPriceValue";
            lblUnitPriceValue.Size = new System.Drawing.Size(13, 15);
            lblUnitPriceValue.TabIndex = 12;
            lblUnitPriceValue.Text = "0";
            // 
            // lblStockCaption
            // 
            lblStockCaption.AutoSize = true;
            lblStockCaption.Location = new System.Drawing.Point(180, 405);
            lblStockCaption.Name = "lblStockCaption";
            lblStockCaption.Size = new System.Drawing.Size(39, 15);
            lblStockCaption.TabIndex = 13;
            lblStockCaption.Text = "Stock:";
            // 
            // lblAvailableStockValue
            // 
            lblAvailableStockValue.AutoSize = true;
            lblAvailableStockValue.Location = new System.Drawing.Point(230, 405);
            lblAvailableStockValue.Name = "lblAvailableStockValue";
            lblAvailableStockValue.Size = new System.Drawing.Size(13, 15);
            lblAvailableStockValue.TabIndex = 14;
            lblAvailableStockValue.Text = "0";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new System.Drawing.Point(16, 438);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new System.Drawing.Size(56, 15);
            lblQuantity.TabIndex = 15;
            lblQuantity.Text = "Quantity:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new System.Drawing.Point(92, 435);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new System.Drawing.Size(80, 23);
            txtQuantity.TabIndex = 16;
            txtQuantity.Text = "0";
            txtQuantity.KeyDown += txtQuantity_KeyDown;
            txtQuantity.KeyUp += txtQuantity_KeyUp;
            // 
            // lblItemTotalCaption
            // 
            lblItemTotalCaption.AutoSize = true;
            lblItemTotalCaption.Location = new System.Drawing.Point(180, 438);
            lblItemTotalCaption.Name = "lblItemTotalCaption";
            lblItemTotalCaption.Size = new System.Drawing.Size(65, 15);
            lblItemTotalCaption.TabIndex = 17;
            lblItemTotalCaption.Text = "Item Total:";
            // 
            // lblItemTotalValue
            // 
            lblItemTotalValue.AutoSize = true;
            lblItemTotalValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblItemTotalValue.Location = new System.Drawing.Point(252, 438);
            lblItemTotalValue.Name = "lblItemTotalValue";
            lblItemTotalValue.Size = new System.Drawing.Size(27, 15);
            lblItemTotalValue.TabIndex = 18;
            lblItemTotalValue.Text = "0.00";
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new System.Drawing.Point(346, 433);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new System.Drawing.Size(110, 28);
            btnAddToCart.TabIndex = 19;
            btnAddToCart.Text = "Add to Cart";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // lblCartHeading
            // 
            lblCartHeading.AutoSize = true;
            lblCartHeading.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblCartHeading.Location = new System.Drawing.Point(475, 52);
            lblCartHeading.Name = "lblCartHeading";
            lblCartHeading.Size = new System.Drawing.Size(88, 17);
            lblCartHeading.TabIndex = 20;
            lblCartHeading.Text = "Cart / Sale Items";
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colCartProdId,
            colCartProdName,
            colCartPrice,
            colCartQuantity,
            colCartTotal});
            dgvCart.Location = new System.Drawing.Point(475, 74);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new System.Drawing.Size(440, 260);
            dgvCart.TabIndex = 21;
            // 
            // colCartProdId
            // 
            colCartProdId.HeaderText = "Product ID";
            colCartProdId.Name = "colCartProdId";
            colCartProdId.ReadOnly = true;
            // 
            // colCartProdName
            // 
            colCartProdName.HeaderText = "Name";
            colCartProdName.Name = "colCartProdName";
            colCartProdName.ReadOnly = true;
            // 
            // colCartPrice
            // 
            colCartPrice.HeaderText = "Price";
            colCartPrice.Name = "colCartPrice";
            colCartPrice.ReadOnly = true;
            // 
            // colCartQuantity
            // 
            colCartQuantity.HeaderText = "Quantity";
            colCartQuantity.Name = "colCartQuantity";
            colCartQuantity.ReadOnly = true;
            // 
            // colCartTotal
            // 
            colCartTotal.HeaderText = "Total";
            colCartTotal.Name = "colCartTotal";
            colCartTotal.ReadOnly = true;
            // 
            // lblSaleTotalCaption
            // 
            lblSaleTotalCaption.AutoSize = true;
            lblSaleTotalCaption.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblSaleTotalCaption.Location = new System.Drawing.Point(475, 352);
            lblSaleTotalCaption.Name = "lblSaleTotalCaption";
            lblSaleTotalCaption.Size = new System.Drawing.Size(113, 20);
            lblSaleTotalCaption.TabIndex = 22;
            lblSaleTotalCaption.Text = "Total Amount:";
            // 
            // lblSaleTotalValue
            // 
            lblSaleTotalValue.AutoSize = true;
            lblSaleTotalValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblSaleTotalValue.Location = new System.Drawing.Point(595, 352);
            lblSaleTotalValue.Name = "lblSaleTotalValue";
            lblSaleTotalValue.Size = new System.Drawing.Size(37, 20);
            lblSaleTotalValue.TabIndex = 23;
            lblSaleTotalValue.Text = "0.00";
            // 
            // btnCreateSale
            // 
            btnCreateSale.Location = new System.Drawing.Point(475, 425);
            btnCreateSale.Name = "btnCreateSale";
            btnCreateSale.Size = new System.Drawing.Size(140, 36);
            btnCreateSale.TabIndex = 24;
            btnCreateSale.Text = "Create Sale";
            btnCreateSale.UseVisualStyleBackColor = true;
            btnCreateSale.Click += btnCreateSale_Click;
            // 
            // btnResetSale
            // 
            btnResetSale.Location = new System.Drawing.Point(625, 425);
            btnResetSale.Name = "btnResetSale";
            btnResetSale.Size = new System.Drawing.Size(140, 36);
            btnResetSale.TabIndex = 25;
            btnResetSale.Text = "Reset Cart";
            btnResetSale.UseVisualStyleBackColor = true;
            btnResetSale.Click += btnResetSale_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new System.Drawing.Point(775, 425);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(140, 36);
            btnClose.TabIndex = 26;
            btnClose.Text = "Back to Menu";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // SellProductsForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(934, 481);
            Controls.Add(btnClose);
            Controls.Add(btnResetSale);
            Controls.Add(btnCreateSale);
            Controls.Add(lblSaleTotalValue);
            Controls.Add(lblSaleTotalCaption);
            Controls.Add(dgvCart);
            Controls.Add(lblCartHeading);
            Controls.Add(btnAddToCart);
            Controls.Add(lblItemTotalValue);
            Controls.Add(lblItemTotalCaption);
            Controls.Add(txtQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(lblAvailableStockValue);
            Controls.Add(lblStockCaption);
            Controls.Add(lblUnitPriceValue);
            Controls.Add(lblUnitPriceCaption);
            Controls.Add(lblProductNameValue);
            Controls.Add(lblProductNameCaption);
            Controls.Add(lblProductIdValue);
            Controls.Add(lblProductIdCaption);
            Controls.Add(lblSelectedProductHeading);
            Controls.Add(dgvProducts);
            Controls.Add(lblAvailableProducts);
            Controls.Add(txtDate);
            Controls.Add(lblDate);
            Controls.Add(txtSaleId);
            Controls.Add(lblSaleId);
            Name = "SellProductsForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Sell Products - Create Sale";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSaleId;
        private System.Windows.Forms.TextBox txtSaleId;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.Label lblAvailableProducts;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdStock;
        private System.Windows.Forms.Label lblSelectedProductHeading;
        private System.Windows.Forms.Label lblProductIdCaption;
        private System.Windows.Forms.Label lblProductIdValue;
        private System.Windows.Forms.Label lblProductNameCaption;
        private System.Windows.Forms.Label lblProductNameValue;
        private System.Windows.Forms.Label lblUnitPriceCaption;
        private System.Windows.Forms.Label lblUnitPriceValue;
        private System.Windows.Forms.Label lblStockCaption;
        private System.Windows.Forms.Label lblAvailableStockValue;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblItemTotalCaption;
        private System.Windows.Forms.Label lblItemTotalValue;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Label lblCartHeading;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartProdId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartProdName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartTotal;
        private System.Windows.Forms.Label lblSaleTotalCaption;
        private System.Windows.Forms.Label lblSaleTotalValue;
        private System.Windows.Forms.Button btnCreateSale;
        private System.Windows.Forms.Button btnResetSale;
        private System.Windows.Forms.Button btnClose;
    }
}
