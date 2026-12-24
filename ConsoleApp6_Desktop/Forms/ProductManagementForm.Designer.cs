namespace ConsoleApp6_Desktop.Forms
{
    partial class ProductManagementForm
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
            grpProductDetails = new System.Windows.Forms.GroupBox();
            lblProductId = new System.Windows.Forms.Label();
            txtProductId = new System.Windows.Forms.TextBox();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            lblCategory = new System.Windows.Forms.Label();
            txtCategory = new System.Windows.Forms.TextBox();
            lblPrice = new System.Windows.Forms.Label();
            txtPrice = new System.Windows.Forms.TextBox();
            lblStock = new System.Windows.Forms.Label();
            txtStock = new System.Windows.Forms.TextBox();
            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClearFields = new System.Windows.Forms.Button();
            grpSearchAndFilter = new System.Windows.Forms.GroupBox();
            lblSearchId = new System.Windows.Forms.Label();
            txtSearchId = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            btnShowAll = new System.Windows.Forms.Button();
            lblFilterCategory = new System.Windows.Forms.Label();
            txtFilterCategory = new System.Windows.Forms.TextBox();
            lblFilterPrice = new System.Windows.Forms.Label();
            txtFilterPrice = new System.Windows.Forms.TextBox();
            lblComparison = new System.Windows.Forms.Label();
            cmbPriceComparison = new System.Windows.Forms.ComboBox();
            btnQuickFilter = new System.Windows.Forms.Button();
            lblFilterSummary = new System.Windows.Forms.Label();
            dgvProducts = new System.Windows.Forms.DataGridView();
            colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnDeleteAll = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();
            grpProductDetails.SuspendLayout();
            grpSearchAndFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // grpProductDetails
            // 
            grpProductDetails.Controls.Add(btnClearFields);
            grpProductDetails.Controls.Add(btnDelete);
            grpProductDetails.Controls.Add(btnUpdate);
            grpProductDetails.Controls.Add(btnAdd);
            grpProductDetails.Controls.Add(txtStock);
            grpProductDetails.Controls.Add(lblStock);
            grpProductDetails.Controls.Add(txtPrice);
            grpProductDetails.Controls.Add(lblPrice);
            grpProductDetails.Controls.Add(txtCategory);
            grpProductDetails.Controls.Add(lblCategory);
            grpProductDetails.Controls.Add(txtName);
            grpProductDetails.Controls.Add(lblName);
            grpProductDetails.Controls.Add(txtProductId);
            grpProductDetails.Controls.Add(lblProductId);
            grpProductDetails.Location = new System.Drawing.Point(16, 14);
            grpProductDetails.Name = "grpProductDetails";
            grpProductDetails.Size = new System.Drawing.Size(340, 260);
            grpProductDetails.TabIndex = 0;
            grpProductDetails.TabStop = false;
            grpProductDetails.Text = "Product Details (Add / Update / Delete)";
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Location = new System.Drawing.Point(16, 30);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new System.Drawing.Size(66, 15);
            lblProductId.TabIndex = 0;
            lblProductId.Text = "Product ID:";
            // 
            // txtProductId
            // 
            txtProductId.Location = new System.Drawing.Point(100, 27);
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new System.Drawing.Size(220, 23);
            txtProductId.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new System.Drawing.Point(16, 63);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(42, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new System.Drawing.Point(100, 60);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(220, 23);
            txtName.TabIndex = 3;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new System.Drawing.Point(16, 96);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new System.Drawing.Size(58, 15);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Category:";
            // 
            // txtCategory
            // 
            txtCategory.Location = new System.Drawing.Point(100, 93);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new System.Drawing.Size(220, 23);
            txtCategory.TabIndex = 5;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new System.Drawing.Point(16, 129);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new System.Drawing.Size(36, 15);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Price:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new System.Drawing.Point(100, 126);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new System.Drawing.Size(220, 23);
            txtPrice.TabIndex = 7;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new System.Drawing.Point(16, 162);
            lblStock.Name = "lblStock";
            lblStock.Size = new System.Drawing.Size(39, 15);
            lblStock.TabIndex = 8;
            lblStock.Text = "Stock:";
            // 
            // txtStock
            // 
            txtStock.Location = new System.Drawing.Point(100, 159);
            txtStock.Name = "txtStock";
            txtStock.Size = new System.Drawing.Size(220, 23);
            txtStock.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new System.Drawing.Point(16, 200);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(72, 32);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new System.Drawing.Point(94, 200);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(72, 32);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new System.Drawing.Point(172, 200);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(72, 32);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClearFields
            // 
            btnClearFields.Location = new System.Drawing.Point(250, 200);
            btnClearFields.Name = "btnClearFields";
            btnClearFields.Size = new System.Drawing.Size(70, 32);
            btnClearFields.TabIndex = 13;
            btnClearFields.Text = "Clear";
            btnClearFields.UseVisualStyleBackColor = true;
            btnClearFields.Click += btnClearFields_Click;
            // 
            // grpSearchAndFilter
            // 
            grpSearchAndFilter.Controls.Add(lblFilterSummary);
            grpSearchAndFilter.Controls.Add(btnQuickFilter);
            grpSearchAndFilter.Controls.Add(cmbPriceComparison);
            grpSearchAndFilter.Controls.Add(lblComparison);
            grpSearchAndFilter.Controls.Add(txtFilterPrice);
            grpSearchAndFilter.Controls.Add(lblFilterPrice);
            grpSearchAndFilter.Controls.Add(txtFilterCategory);
            grpSearchAndFilter.Controls.Add(lblFilterCategory);
            grpSearchAndFilter.Controls.Add(btnShowAll);
            grpSearchAndFilter.Controls.Add(btnSearch);
            grpSearchAndFilter.Controls.Add(txtSearchId);
            grpSearchAndFilter.Controls.Add(lblSearchId);
            grpSearchAndFilter.Location = new System.Drawing.Point(16, 284);
            grpSearchAndFilter.Name = "grpSearchAndFilter";
            grpSearchAndFilter.Size = new System.Drawing.Size(340, 210);
            grpSearchAndFilter.TabIndex = 1;
            grpSearchAndFilter.TabStop = false;
            grpSearchAndFilter.Text = "Search && Quick Filter";
            // 
            // lblSearchId
            // 
            lblSearchId.AutoSize = true;
            lblSearchId.Location = new System.Drawing.Point(16, 28);
            lblSearchId.Name = "lblSearchId";
            lblSearchId.Size = new System.Drawing.Size(62, 15);
            lblSearchId.TabIndex = 0;
            lblSearchId.Text = "Search ID:";
            // 
            // txtSearchId
            // 
            txtSearchId.Location = new System.Drawing.Point(100, 25);
            txtSearchId.Name = "txtSearchId";
            txtSearchId.Size = new System.Drawing.Size(80, 23);
            txtSearchId.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new System.Drawing.Point(188, 24);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(64, 25);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new System.Drawing.Point(258, 24);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new System.Drawing.Size(66, 25);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // lblFilterCategory
            // 
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Location = new System.Drawing.Point(16, 66);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new System.Drawing.Size(58, 15);
            lblFilterCategory.TabIndex = 4;
            lblFilterCategory.Text = "Category:";
            // 
            // txtFilterCategory
            // 
            txtFilterCategory.Location = new System.Drawing.Point(100, 63);
            txtFilterCategory.Name = "txtFilterCategory";
            txtFilterCategory.Size = new System.Drawing.Size(220, 23);
            txtFilterCategory.TabIndex = 5;
            // 
            // lblFilterPrice
            // 
            lblFilterPrice.AutoSize = true;
            lblFilterPrice.Location = new System.Drawing.Point(16, 98);
            lblFilterPrice.Name = "lblFilterPrice";
            lblFilterPrice.Size = new System.Drawing.Size(36, 15);
            lblFilterPrice.TabIndex = 6;
            lblFilterPrice.Text = "Price:";
            // 
            // txtFilterPrice
            // 
            txtFilterPrice.Location = new System.Drawing.Point(100, 95);
            txtFilterPrice.Name = "txtFilterPrice";
            txtFilterPrice.Size = new System.Drawing.Size(95, 23);
            txtFilterPrice.TabIndex = 7;
            // 
            // lblComparison
            // 
            lblComparison.AutoSize = true;
            lblComparison.Location = new System.Drawing.Point(200, 98);
            lblComparison.Name = "lblComparison";
            lblComparison.Size = new System.Drawing.Size(44, 15);
            lblComparison.TabIndex = 8;
            lblComparison.Text = "Option:";
            // 
            // cmbPriceComparison
            // 
            cmbPriceComparison.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPriceComparison.FormattingEnabled = true;
            cmbPriceComparison.Items.AddRange(new object[] {
            "Skip (All)",
            "Above (>=)",
            "Below (<=)"});
            cmbPriceComparison.Location = new System.Drawing.Point(246, 95);
            cmbPriceComparison.Name = "cmbPriceComparison";
            cmbPriceComparison.Size = new System.Drawing.Size(78, 23);
            cmbPriceComparison.TabIndex = 9;
            // 
            // btnQuickFilter
            // 
            btnQuickFilter.Location = new System.Drawing.Point(100, 126);
            btnQuickFilter.Name = "btnQuickFilter";
            btnQuickFilter.Size = new System.Drawing.Size(220, 28);
            btnQuickFilter.TabIndex = 10;
            btnQuickFilter.Text = "Quick Filter";
            btnQuickFilter.UseVisualStyleBackColor = true;
            btnQuickFilter.Click += btnQuickFilter_Click;
            // 
            // lblFilterSummary
            // 
            lblFilterSummary.Location = new System.Drawing.Point(16, 160);
            lblFilterSummary.Name = "lblFilterSummary";
            lblFilterSummary.Size = new System.Drawing.Size(308, 42);
            lblFilterSummary.TabIndex = 11;
            lblFilterSummary.Text = "Summary: -";
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colId,
            colName,
            colCategory,
            colPrice,
            colStock});
            dgvProducts.Location = new System.Drawing.Point(374, 20);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new System.Drawing.Size(530, 420);
            dgvProducts.TabIndex = 2;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colStock
            // 
            colStock.HeaderText = "Stock";
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            // 
            // btnDeleteAll
            // 
            btnDeleteAll.Location = new System.Drawing.Point(374, 456);
            btnDeleteAll.Name = "btnDeleteAll";
            btnDeleteAll.Size = new System.Drawing.Size(140, 36);
            btnDeleteAll.TabIndex = 3;
            btnDeleteAll.Text = "Delete All Products";
            btnDeleteAll.UseVisualStyleBackColor = true;
            btnDeleteAll.Click += btnDeleteAll_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new System.Drawing.Point(764, 456);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(140, 36);
            btnClose.TabIndex = 4;
            btnClose.Text = "Back to Menu";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ProductManagementForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(920, 510);
            Controls.Add(btnClose);
            Controls.Add(btnDeleteAll);
            Controls.Add(dgvProducts);
            Controls.Add(grpSearchAndFilter);
            Controls.Add(grpProductDetails);
            Name = "ProductManagementForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Product Management";
            grpProductDetails.ResumeLayout(false);
            grpProductDetails.PerformLayout();
            grpSearchAndFilter.ResumeLayout(false);
            grpSearchAndFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpProductDetails;
        private System.Windows.Forms.Label lblProductId;
        private System.Windows.Forms.TextBox txtProductId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClearFields;
        private System.Windows.Forms.GroupBox grpSearchAndFilter;
        private System.Windows.Forms.Label lblSearchId;
        private System.Windows.Forms.TextBox txtSearchId;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.TextBox txtFilterCategory;
        private System.Windows.Forms.Label lblFilterPrice;
        private System.Windows.Forms.TextBox txtFilterPrice;
        private System.Windows.Forms.Label lblComparison;
        private System.Windows.Forms.ComboBox cmbPriceComparison;
        private System.Windows.Forms.Button btnQuickFilter;
        private System.Windows.Forms.Label lblFilterSummary;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.Button btnDeleteAll;
        private System.Windows.Forms.Button btnClose;
    }
}
