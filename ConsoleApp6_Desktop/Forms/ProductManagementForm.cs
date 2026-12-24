using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ConsoleApp6_Desktop.Common;
using ConsoleApp6_Desktop.Model;
using ConsoleApp6_Desktop.Services;

namespace ConsoleApp6_Desktop.Forms
{
    public partial class ProductManagementForm : Form
    {
        private readonly ProductService _productService = new ProductService();

        public ProductManagementForm()
        {
            InitializeComponent();
            cmbPriceComparison.SelectedIndex = 0;
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                dgvProducts.Rows.Clear();
                List<ProductModel> products = _productService.Product_list();

                foreach (var product in products)
                {
                    dgvProducts.Rows.Add(product.ID, product.NAME, product.CATEGORY, product.PRICE, product.STOCK);
                }
                lblFilterSummary.Text = $"Summary: Total Products = {products.Count}";
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            try
            {
                if (dgvProducts.CurrentCell != null && dgvProducts.CurrentCell.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvProducts.Rows[dgvProducts.CurrentCell.RowIndex];
                    txtProductId.Text = row.Cells[0].Value?.ToString() ?? "";
                    txtName.Text = row.Cells[1].Value?.ToString() ?? "";
                    txtCategory.Text = row.Cells[2].Value?.ToString() ?? "";
                    txtPrice.Text = row.Cells[3].Value?.ToString() ?? "";
                    txtStock.Text = row.Cells[4].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtProductId.Text.Trim(), out int id))
                {
                    MessageBox.Show("Please enter a valid integer Product ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!float.TryParse(txtPrice.Text.Trim(), out float price))
                {
                    MessageBox.Show("Please enter a valid numeric Price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtStock.Text.Trim(), out int stock))
                {
                    MessageBox.Show("Please enter a valid integer Stock.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductModel product = new ProductModel(id, txtName.Text.Trim(), txtCategory.Text.Trim(), price, stock);
                bool added = _productService.CreateProduct(product);

                if (added)
                {
                    MessageBox.Show("Product added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Product not added due to invalid details or duplicate ID.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error adding product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtProductId.Text.Trim(), out int productId))
                {
                    MessageBox.Show("Please enter a valid integer Product ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!float.TryParse(txtPrice.Text.Trim(), out float price))
                {
                    MessageBox.Show("Please enter a valid numeric Price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtStock.Text.Trim(), out int stock))
                {
                    MessageBox.Show("Please enter a valid integer Stock.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool updated = _productService.Update(productId, txtName.Text.Trim(), txtCategory.Text.Trim(), price, stock);

                if (updated)
                {
                    MessageBox.Show("Product Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show("Product not updated. Check ID and product details.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error updating product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtProductId.Text.Trim(), out int productId))
                {
                    MessageBox.Show("Please select or enter a valid Product ID to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductModel found = _productService.SearchAProduct(productId);
                if (found == null)
                {
                    MessageBox.Show("Product does not exist.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _productService.Delete(found);
                MessageBox.Show("Product deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
                ClearInputs();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error deleting product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteAll_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_productService.Product_list().Count == 0)
                {
                    MessageBox.Show("No product exists.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete all products?",
                    "Confirm Delete All",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    _productService.ClearAllProducts();
                    MessageBox.Show("All products are cleared.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error clearing products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_productService.Product_list().Count == 0)
                {
                    MessageBox.Show("No product exists.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!int.TryParse(txtSearchId.Text.Trim(), out int productId))
                {
                    MessageBox.Show("Please enter a valid integer Search ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductModel found = _productService.SearchAProduct(productId);
                if (found != null)
                {
                    dgvProducts.Rows.Clear();
                    dgvProducts.Rows.Add(found.ID, found.NAME, found.CATEGORY, found.PRICE, found.STOCK);
                    lblFilterSummary.Text = $"Summary: Found Product ID {found.ID}";
                }
                else
                {
                    MessageBox.Show("Product does not exist.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error searching product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowAll_Click(object? sender, EventArgs e)
        {
            try
            {
                LoadProducts();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void btnQuickFilter_Click(object? sender, EventArgs e)
        {
            try
            {
                string category = txtFilterCategory.Text.Trim();
                int option = cmbPriceComparison.SelectedIndex; // 0: Skip, 1: Above (>=), 2: Below (<=)

                float price = 0;
                if (option != 0 && !float.TryParse(txtFilterPrice.Text.Trim(), out price))
                {
                    MessageBox.Show("Please enter a valid numeric price for comparison.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<ProductModel> list = _productService.Product_list();
                dgvProducts.Rows.Clear();

                float sum = 0;
                int count = 0;
                bool found = false;

                foreach (var product in list)
                {
                    if (category.ToLower() == product.CATEGORY.ToLower())
                    {
                        bool matches =
                            (option == 1 && product.PRICE >= price) ||
                            (option == 2 && product.PRICE <= price) ||
                            (option == 0);

                        if (matches)
                        {
                            dgvProducts.Rows.Add(product.ID, product.NAME, product.CATEGORY, product.PRICE, product.STOCK);
                            sum += product.PRICE;
                            count++;
                            found = true;
                        }
                    }
                }

                if (!found)
                {
                    lblFilterSummary.Text = "Summary: No record found.";
                    MessageBox.Show("No record found.", "Quick Filter", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    float max = float.MinValue;
                    float min = float.MaxValue;
                    foreach (var product in list)
                    {
                        if (product.PRICE > max) max = product.PRICE;
                        if (product.PRICE < min) min = product.PRICE;
                    }

                    lblFilterSummary.Text = $"Records: {count} | Total Price: {sum:0.##} | Highest: {max:0.##} | Lowest: {min:0.##}";
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error filtering products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearFields_Click(object? sender, EventArgs e)
        {
            try
            {
                ClearInputs();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void ClearInputs()
        {
            txtProductId.Text = "";
            txtName.Text = "";
            txtCategory.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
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
