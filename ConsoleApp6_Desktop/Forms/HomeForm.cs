using System;
using System.Windows.Forms;
using ConsoleApp6_Desktop.Common;

namespace ConsoleApp6_Desktop.Forms
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
        }

        private void btnProductManagement_Click(object? sender, EventArgs e)
        {
            try
            {
                using (ProductManagementForm productForm = new ProductManagementForm())
                {
                    productForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error opening Product Management: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSellProducts_Click(object? sender, EventArgs e)
        {
            try
            {
                using (SellProductsForm sellForm = new SellProductsForm())
                {
                    sellForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error opening Sell Products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewSalesHistory_Click(object? sender, EventArgs e)
        {
            try
            {
                using (SalesHistoryForm salesForm = new SalesHistoryForm())
                {
                    salesForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error opening Sales History: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCheckLowStock_Click(object? sender, EventArgs e)
        {
            try
            {
                using (LowStockForm lowStockForm = new LowStockForm())
                {
                    lowStockForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error opening Low Stock check: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            try
            {
                Application.Exit();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }
    }
}
