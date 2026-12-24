namespace ConsoleApp6_Desktop.Forms
{
    partial class SalesHistoryForm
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
            lblSearchSaleId = new System.Windows.Forms.Label();
            txtSaleId = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            btnShowAll = new System.Windows.Forms.Button();
            btnDeleteSale = new System.Windows.Forms.Button();
            lblSalesHeading = new System.Windows.Forms.Label();
            dgvSales = new System.Windows.Forms.DataGridView();
            colSaleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTotalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblSaleItemsHeading = new System.Windows.Forms.Label();
            dgvSaleItems = new System.Windows.Forms.DataGridView();
            colItemSaleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colItemProductId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colItemQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colItemPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colItemSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaleItems).BeginInit();
            SuspendLayout();
            // 
            // lblSearchSaleId
            // 
            lblSearchSaleId.AutoSize = true;
            lblSearchSaleId.Location = new System.Drawing.Point(16, 20);
            lblSearchSaleId.Name = "lblSearchSaleId";
            lblSearchSaleId.Size = new System.Drawing.Size(48, 15);
            lblSearchSaleId.TabIndex = 0;
            lblSearchSaleId.Text = "Sale ID:";
            // 
            // txtSaleId
            // 
            txtSaleId.Location = new System.Drawing.Point(75, 17);
            txtSaleId.Name = "txtSaleId";
            txtSaleId.Size = new System.Drawing.Size(110, 23);
            txtSaleId.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new System.Drawing.Point(195, 15);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(90, 27);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search Sale";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new System.Drawing.Point(295, 15);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new System.Drawing.Size(90, 27);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnDeleteSale
            // 
            btnDeleteSale.Location = new System.Drawing.Point(395, 15);
            btnDeleteSale.Name = "btnDeleteSale";
            btnDeleteSale.Size = new System.Drawing.Size(95, 27);
            btnDeleteSale.TabIndex = 4;
            btnDeleteSale.Text = "Delete Sale";
            btnDeleteSale.UseVisualStyleBackColor = true;
            btnDeleteSale.Click += btnDeleteSale_Click;
            // 
            // lblSalesHeading
            // 
            lblSalesHeading.AutoSize = true;
            lblSalesHeading.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblSalesHeading.Location = new System.Drawing.Point(16, 56);
            lblSalesHeading.Name = "lblSalesHeading";
            lblSalesHeading.Size = new System.Drawing.Size(40, 17);
            lblSalesHeading.TabIndex = 5;
            lblSalesHeading.Text = "Sales";
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colSaleId,
            colDate,
            colTotalAmount});
            dgvSales.Location = new System.Drawing.Point(16, 78);
            dgvSales.MultiSelect = false;
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersVisible = false;
            dgvSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new System.Drawing.Size(370, 320);
            dgvSales.TabIndex = 6;
            dgvSales.SelectionChanged += dgvSales_SelectionChanged;
            // 
            // colSaleId
            // 
            colSaleId.HeaderText = "Sale ID";
            colSaleId.Name = "colSaleId";
            colSaleId.ReadOnly = true;
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colTotalAmount
            // 
            colTotalAmount.HeaderText = "Total Amount";
            colTotalAmount.Name = "colTotalAmount";
            colTotalAmount.ReadOnly = true;
            // 
            // lblSaleItemsHeading
            // 
            lblSaleItemsHeading.AutoSize = true;
            lblSaleItemsHeading.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblSaleItemsHeading.Location = new System.Drawing.Point(404, 56);
            lblSaleItemsHeading.Name = "lblSaleItemsHeading";
            lblSaleItemsHeading.Size = new System.Drawing.Size(134, 17);
            lblSaleItemsHeading.TabIndex = 7;
            lblSaleItemsHeading.Text = "Selected Sale Items";
            // 
            // dgvSaleItems
            // 
            dgvSaleItems.AllowUserToAddRows = false;
            dgvSaleItems.AllowUserToDeleteRows = false;
            dgvSaleItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSaleItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSaleItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colItemSaleId,
            colItemProductId,
            colItemQuantity,
            colItemPrice,
            colItemSubtotal});
            dgvSaleItems.Location = new System.Drawing.Point(404, 78);
            dgvSaleItems.MultiSelect = false;
            dgvSaleItems.Name = "dgvSaleItems";
            dgvSaleItems.ReadOnly = true;
            dgvSaleItems.RowHeadersVisible = false;
            dgvSaleItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSaleItems.Size = new System.Drawing.Size(480, 320);
            dgvSaleItems.TabIndex = 8;
            // 
            // colItemSaleId
            // 
            colItemSaleId.HeaderText = "Sale ID";
            colItemSaleId.Name = "colItemSaleId";
            colItemSaleId.ReadOnly = true;
            // 
            // colItemProductId
            // 
            colItemProductId.HeaderText = "Product ID";
            colItemProductId.Name = "colItemProductId";
            colItemProductId.ReadOnly = true;
            // 
            // colItemQuantity
            // 
            colItemQuantity.HeaderText = "Quantity";
            colItemQuantity.Name = "colItemQuantity";
            colItemQuantity.ReadOnly = true;
            // 
            // colItemPrice
            // 
            colItemPrice.HeaderText = "Price";
            colItemPrice.Name = "colItemPrice";
            colItemPrice.ReadOnly = true;
            // 
            // colItemSubtotal
            // 
            colItemSubtotal.HeaderText = "Subtotal";
            colItemSubtotal.Name = "colItemSubtotal";
            colItemSubtotal.ReadOnly = true;
            // 
            // btnClose
            // 
            btnClose.Location = new System.Drawing.Point(744, 412);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(140, 34);
            btnClose.TabIndex = 9;
            btnClose.Text = "Back to Menu";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // SalesHistoryForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 462);
            Controls.Add(btnClose);
            Controls.Add(dgvSaleItems);
            Controls.Add(lblSaleItemsHeading);
            Controls.Add(dgvSales);
            Controls.Add(lblSalesHeading);
            Controls.Add(btnDeleteSale);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearch);
            Controls.Add(txtSaleId);
            Controls.Add(lblSearchSaleId);
            Name = "SalesHistoryForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Sales History & Management";
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaleItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSearchSaleId;
        private System.Windows.Forms.TextBox txtSaleId;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnDeleteSale;
        private System.Windows.Forms.Label lblSalesHeading;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalAmount;
        private System.Windows.Forms.Label lblSaleItemsHeading;
        private System.Windows.Forms.DataGridView dgvSaleItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemSaleId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemProductId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemSubtotal;
        private System.Windows.Forms.Button btnClose;
    }
}
