using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ConsoleApp6_Desktop.Common;
using ConsoleApp6_Desktop.Model;
using ConsoleApp6_Desktop.Services;

namespace ConsoleApp6_Desktop.Forms
{
    public partial class SellProductsForm : Form
    {
        private readonly SaleService _saleService = new SaleService();
        private SaleModel? _currentSale;

        public SellProductsForm()
        {
            InitializeComponent();
            InitializeSaleHeader();
            LoadProducts();
        }

        private void InitializeSaleHeader()
        {
            try
            {
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtSaleId.Text = GetNextSuggestedSaleId().ToString();
                txtSaleId.ReadOnly = false;
                txtDate.ReadOnly = false;
                _currentSale = null;
                dgvCart.Rows.Clear();
                lblSaleTotalValue.Text = "0.00";
                txtQuantity.Text = "0";
                lblItemTotalValue.Text = "0.00";
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error initializing sale form: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetNextSuggestedSaleId()
        {
            int maxId = 0;
            foreach (var sale in _saleService.GetAllSales())
            {
                if (sale.SALE_ID > maxId)
                {
                    maxId = sale.SALE_ID;
                }
            }
            return maxId + 1;
        }

        private void LoadProducts()
        {
            try
            {
                dgvProducts.Rows.Clear();
                List<ProductModel> products = _saleService.GetAllProducts();

                foreach (var product in products)
                {
                    dgvProducts.Rows.Add(product.ID, product.NAME, product.CATEGORY, product.PRICE, product.STOCK);
                }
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
                    lblProductIdValue.Text = row.Cells[0].Value?.ToString() ?? "-";
                    lblProductNameValue.Text = row.Cells[1].Value?.ToString() ?? "-";
                    lblUnitPriceValue.Text = row.Cells[3].Value?.ToString() ?? "0";
                    lblAvailableStockValue.Text = row.Cells[4].Value?.ToString() ?? "0";
                    UpdateLiveItemTotal();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void UpdateLiveItemTotal()
        {
            try
            {
                if (float.TryParse(lblUnitPriceValue.Text, out float price) &&
                    int.TryParse(txtQuantity.Text.Trim(), out int quantity) &&
                    quantity > 0)
                {
                    float total = price * quantity;
                    lblItemTotalValue.Text = total.ToString("0.##");
                }
                else
                {
                    lblItemTotalValue.Text = "0.00";
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                lblItemTotalValue.Text = "0.00";
            }
        }

        private void txtQuantity_KeyUp(object? sender, KeyEventArgs e)
        {
            try
            {
                UpdateLiveItemTotal();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void dgvProducts_KeyDown(object? sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    txtQuantity.Focus();
                    txtQuantity.SelectAll();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void txtQuantity_KeyDown(object? sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    AddCartItem();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void btnAddToCart_Click(object? sender, EventArgs e)
        {
            try
            {
                AddCartItem();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error adding item: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddCartItem()
        {
            if (dgvProducts.CurrentCell == null || dgvProducts.CurrentCell.RowIndex < 0)
            {
                MessageBox.Show("Please select a product first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentSale == null)
            {
                if (!int.TryParse(txtSaleId.Text.Trim(), out int saleId) || !_saleService.ValidSaleIdOrNot(saleId))
                {
                    MessageBox.Show("Please enter a valid positive Sale ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSaleId.Focus();
                    return;
                }

                if (!_saleService.UniqueSaleIdOrNot(saleId))
                {
                    MessageBox.Show("This Sale ID already exists. Please enter a unique Sale ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSaleId.Focus();
                    return;
                }

                string date = txtDate.Text.Trim();
                if (string.IsNullOrEmpty(date))
                {
                    MessageBox.Show("Please enter a date (yyyy-MM-dd).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDate.Focus();
                    return;
                }

                _currentSale = new SaleModel(saleId, date);
                txtSaleId.ReadOnly = true;
                txtDate.ReadOnly = true;
            }

            if (!int.TryParse(lblProductIdValue.Text, out int productId))
            {
                MessageBox.Show("Invalid selected product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity))
            {
                MessageBox.Show("Please enter a valid integer quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            bool added = _saleService.AddSaleItemToCart(_currentSale, productId, quantity);
            if (!added)
            {
                MessageBox.Show("Invalid product, invalid quantity, or insufficient stock.", "Cannot Add Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            SaleItemModel lastItem = _currentSale.LIST_OF_ITEMS[_currentSale.LIST_OF_ITEMS.Count - 1];
            dgvCart.Rows.Add(
                lastItem.PRODUCT_ID,
                lblProductNameValue.Text,
                lastItem.PRICE,
                lastItem.QUANTITY,
                lastItem.PRICE_CROSS_QUANTITY);

            _currentSale.TotalAmountCalculate();
            lblSaleTotalValue.Text = _currentSale.TOTAL_AMOUNT.ToString("0.##");

            txtQuantity.Text = "0";
            lblItemTotalValue.Text = "0.00";
            dgvProducts.Focus();
        }

        private void btnCreateSale_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_currentSale == null || _currentSale.LIST_OF_ITEMS.Count == 0)
                {
                    MessageBox.Show("Cart is empty. Add at least one item first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool created = _saleService.CreateSale(_currentSale);
                if (created)
                {
                    MessageBox.Show(
                        $"Sale created successfully!\nTotal Amount: {_currentSale.TOTAL_AMOUNT:0.##}",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadProducts();
                    InitializeSaleHeader();
                }
                else
                {
                    MessageBox.Show("Sale could not be created. Check Sale ID and product stock.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error creating sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResetSale_Click(object? sender, EventArgs e)
        {
            try
            {
                InitializeSaleHeader();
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
