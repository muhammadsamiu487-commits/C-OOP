using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ConsoleApp6_Desktop.Common;
using ConsoleApp6_Desktop.Model;
using ConsoleApp6_Desktop.Services;

namespace ConsoleApp6_Desktop.Forms
{
    public partial class SalesHistoryForm : Form
    {
        private readonly SaleService _saleService = new SaleService();
        private readonly SaleItemService _saleItemService = new SaleItemService();

        public SalesHistoryForm()
        {
            InitializeComponent();
            LoadAllSales();
        }

        private void LoadAllSales()
        {
            try
            {
                dgvSales.Rows.Clear();
                dgvSaleItems.Rows.Clear();

                List<SaleModel> sales = _saleService.GetAllSales();
                foreach (var sale in sales)
                {
                    dgvSales.Rows.Add(sale.SALE_ID, sale.DATE, sale.TOTAL_AMOUNT);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error loading sales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSaleItems(int saleId)
        {
            try
            {
                dgvSaleItems.Rows.Clear();
                List<SaleItemModel> items = _saleItemService.GetSaleItemsBySaleId(saleId);
                foreach (var item in items)
                {
                    dgvSaleItems.Rows.Add(item.SALE_ID, item.PRODUCT_ID, item.QUANTITY, item.PRICE, item.PRICE_CROSS_QUANTITY);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error loading sale items: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSales_SelectionChanged(object? sender, EventArgs e)
        {
            try
            {
                if (dgvSales.CurrentCell != null && dgvSales.CurrentCell.RowIndex >= 0)
                {
                    object? val = dgvSales.Rows[dgvSales.CurrentCell.RowIndex].Cells[0].Value;
                    if (val != null && int.TryParse(val.ToString(), out int saleId))
                    {
                        txtSaleId.Text = saleId.ToString();
                        LoadSaleItems(saleId);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtSaleId.Text.Trim(), out int saleId))
                {
                    MessageBox.Show("Please enter a valid integer Sale ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaleModel sale = _saleService.SearchSale(saleId);
                if (sale == null)
                {
                    MessageBox.Show("Sale not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dgvSales.Rows.Clear();
                dgvSales.Rows.Add(sale.SALE_ID, sale.DATE, sale.TOTAL_AMOUNT);
                LoadSaleItems(sale.SALE_ID);
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error searching sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowAll_Click(object? sender, EventArgs e)
        {
            try
            {
                LoadAllSales();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void btnDeleteSale_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtSaleId.Text.Trim(), out int saleId))
                {
                    MessageBox.Show("Please select or enter a valid integer Sale ID to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool deleted = _saleService.DeleteSale(saleId);
                if (deleted)
                {
                    MessageBox.Show("Sale deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSaleId.Text = "";
                    LoadAllSales();
                }
                else
                {
                    MessageBox.Show("Sale not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error deleting sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
