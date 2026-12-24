namespace ConsoleApp6_Desktop.Forms
{
    partial class HomeForm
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
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            btnProductManagement = new System.Windows.Forms.Button();
            btnSellProducts = new System.Windows.Forms.Button();
            btnViewSalesHistory = new System.Windows.Forms.Button();
            btnCheckLowStock = new System.Windows.Forms.Button();
            btnExit = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(130, 35);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(320, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Shop Management System";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblSubtitle.Location = new System.Drawing.Point(210, 75);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(145, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Choose an option:";
            // 
            // btnProductManagement
            // 
            btnProductManagement.Location = new System.Drawing.Point(165, 115);
            btnProductManagement.Name = "btnProductManagement";
            btnProductManagement.Size = new System.Drawing.Size(250, 40);
            btnProductManagement.TabIndex = 2;
            btnProductManagement.Text = "1. Product Management";
            btnProductManagement.UseVisualStyleBackColor = true;
            btnProductManagement.Click += btnProductManagement_Click;
            // 
            // btnSellProducts
            // 
            btnSellProducts.Location = new System.Drawing.Point(165, 167);
            btnSellProducts.Name = "btnSellProducts";
            btnSellProducts.Size = new System.Drawing.Size(250, 40);
            btnSellProducts.TabIndex = 3;
            btnSellProducts.Text = "2. Sell Products";
            btnSellProducts.UseVisualStyleBackColor = true;
            btnSellProducts.Click += btnSellProducts_Click;
            // 
            // btnViewSalesHistory
            // 
            btnViewSalesHistory.Location = new System.Drawing.Point(165, 219);
            btnViewSalesHistory.Name = "btnViewSalesHistory";
            btnViewSalesHistory.Size = new System.Drawing.Size(250, 40);
            btnViewSalesHistory.TabIndex = 4;
            btnViewSalesHistory.Text = "3. View Sales History";
            btnViewSalesHistory.UseVisualStyleBackColor = true;
            btnViewSalesHistory.Click += btnViewSalesHistory_Click;
            // 
            // btnCheckLowStock
            // 
            btnCheckLowStock.Location = new System.Drawing.Point(165, 271);
            btnCheckLowStock.Name = "btnCheckLowStock";
            btnCheckLowStock.Size = new System.Drawing.Size(250, 40);
            btnCheckLowStock.TabIndex = 5;
            btnCheckLowStock.Text = "4. Check Low Stock";
            btnCheckLowStock.UseVisualStyleBackColor = true;
            btnCheckLowStock.Click += btnCheckLowStock_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new System.Drawing.Point(165, 323);
            btnExit.Name = "btnExit";
            btnExit.Size = new System.Drawing.Size(250, 40);
            btnExit.TabIndex = 6;
            btnExit.Text = "5. Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(580, 400);
            Controls.Add(btnExit);
            Controls.Add(btnCheckLowStock);
            Controls.Add(btnViewSalesHistory);
            Controls.Add(btnSellProducts);
            Controls.Add(btnProductManagement);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "HomeForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Shop Management System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnProductManagement;
        private System.Windows.Forms.Button btnSellProducts;
        private System.Windows.Forms.Button btnViewSalesHistory;
        private System.Windows.Forms.Button btnCheckLowStock;
        private System.Windows.Forms.Button btnExit;
    }
}
