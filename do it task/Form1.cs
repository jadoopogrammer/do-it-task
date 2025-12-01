using do_it_task;
using SmartMartWinForms.Data;

using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace do_it_task
{
    public partial class Form1 : Form
    {
        private readonly AppDbContext _db;

        public Form1()
        {
            InitializeComponent();

            // fixed: use the declared field (_db) instead of undefined 'db'
            _db = new AppDbContext();

            // Optional: load into memory to avoid lazy loading surprises
            _db.Customers.Load();
            _db.Products.Load();
            _db.SalesRecords.Load();
        }

        // NOTE: method name must match the event handler wired in the Designer.
        // Designer wires: btnViewPurchases.Click += btnViewPurchases_Click;
        private void btnViewPurchases_Click(object sender, EventArgs e)
        {
            var query = from c in _db.Customers
                        join s in _db.SalesRecords on c.CustomerId equals s.CustomerId
                        join p in _db.Products on s.ProductId equals p.ProductId
                        select new PurchaseDto
                        {
                            CustomerName = c.Name,
                            City = c.City,
                            ProductName = p.ProductName,
                            SaleDate = s.SaleDate
                        };

            var list = query.OrderBy(x => x.CustomerName).ThenBy(x => x.SaleDate).ToList();
            dataGridView1.DataSource = list;
            FormatGridForPurchases();
        }

        private void btnNoPurchases_Click(object sender, EventArgs e)
        {
            var query = from c in _db.Customers
                        join s in _db.SalesRecords on c.CustomerId equals s.CustomerId into salesGroup
                        from sg in salesGroup.DefaultIfEmpty()
                        join p in _db.Products on (sg != null ? sg.ProductId : 0) equals p.ProductId into prodGroup
                        from pg in prodGroup.DefaultIfEmpty()
                        select new
                        {
                            Customer = c,
                            Sales = sg,
                            Product = pg
                        };

            // We want only customers who have no purchases at all:
            var noPurchaseCustomers = query
                .Where(x => x.Sales == null)
                .Select(x => new CustomerNoPurchaseDto
                {
                    CustomerName = x.Customer.Name,
                    City = x.Customer.City,
                    ProductName = "No Purchase"
                })
                .ToList();

            dataGridView1.DataSource = noPurchaseCustomers;
            FormatGridForNoPurchases();
        }

        private void btnSalesPerCustomer_Click(object sender, EventArgs e)
        {
            var query = from c in _db.Customers
                        join s in _db.SalesRecords on c.CustomerId equals s.CustomerId into salesGroup
                        select new CustomerCountDto
                        {
                            CustomerName = c.Name,
                            TotalPurchasedProducts = salesGroup.Count()
                        };

            var list = query.OrderByDescending(x => x.TotalPurchasedProducts).ToList();
            dataGridView1.DataSource = list;
            FormatGridForCounts();
        }

        private void btnSalesPerCategory_Click(object sender, EventArgs e)
        {
            var productSales = from p in _db.Products
                               join s in _db.SalesRecords on p.ProductId equals s.ProductId into salesGroup
                               select new
                               {
                                   p.Category,
                                   SalesCountForProduct = salesGroup.Count()
                               };

            // Group by Category because multiple products may share category
            var grouped = productSales
                .AsEnumerable() // bring into memory to group categories across products
                .GroupBy(x => x.Category)
                .Select(g => new CategoryCountDto
                {
                    Category = g.Key,
                    TotalSales = g.Sum(x => x.SalesCountForProduct)
                })
                .OrderByDescending(x => x.TotalSales)
                .ToList();

            dataGridView1.DataSource = grouped;
            FormatGridForCounts();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }
        #region Grid formatting helpers
        private void FormatGridForPurchases()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Optional: set column headers
            if (dataGridView1.Columns["CustomerName"] != null) dataGridView1.Columns["CustomerName"].HeaderText = "Customer Name";
            if (dataGridView1.Columns["City"] != null) dataGridView1.Columns["City"].HeaderText = "City";
            if (dataGridView1.Columns["ProductName"] != null) dataGridView1.Columns["ProductName"].HeaderText = "Product Name";
            if (dataGridView1.Columns["SaleDate"] != null) dataGridView1.Columns["SaleDate"].HeaderText = "Sale Date";
        }

        private void FormatGridForNoPurchases()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dataGridView1.Columns["CustomerName"] != null) dataGridView1.Columns["CustomerName"].HeaderText = "Customer Name";
            if (dataGridView1.Columns["City"] != null) dataGridView1.Columns["City"].HeaderText = "City";
            if (dataGridView1.Columns["ProductName"] != null) dataGridView1.Columns["ProductName"].HeaderText = "Product Name";
        }

        private void FormatGridForCounts()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // For counts, column names might be CustomerName / TotalPurchasedProducts or Category / TotalSales
        }
        #endregion
    }
}