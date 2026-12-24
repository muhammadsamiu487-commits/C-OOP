using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ConsoleApp6_Desktop.Common;
using ConsoleApp6_Desktop.Model;
using ConsoleApp6_Desktop.Services;

namespace ConsoleApp6_Desktop.Forms
{
    public partial class LowStockForm : Form
    {
        private readonly ProductService _productService = new ProductService();

        public LowStockForm()
        {
            InitializeComponent();
            LoadLowStockProducts();
        }

        private void LoadLowStockProducts()
        {
            try
            {
                dgvLowStock.Rows.Clear();
                List<ProductModel> products = _productService.Product_list();

                int count = 0;
                foreach (var product in products)
                {
                    if (product.STOCK <= 5)
                    {
                        dgvLowStock.Rows.Add(product.ID, product.NAME, product.CATEGORY, product.PRICE, product.STOCK);
                        count++;
                    }
                }

                lblStatus.Text = count > 0
                    ? $"Low stock products found: {count}"
                    : "No low stock products found.";
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error checking low stock: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            try
            {
                LoadLowStockProducts();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            try
            {
                Close();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }
    }
}
