using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace do_it_task
{
    
    
        public class PurchaseDto
        {
            public string CustomerName { get; set; } = string.Empty;
            public string City { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public DateTime SaleDate { get; set; }
        }

        public class CustomerNoPurchaseDto
        {
            public string CustomerName { get; set; } = string.Empty;
            public string City { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty; // "No Purchase" if none
        }

        public class CustomerCountDto
        {
            public string CustomerName { get; set; } = string.Empty;
            public int TotalPurchasedProducts { get; set; }
        }

        public class CategoryCountDto
        {
            public string Category { get; set; } = string.Empty;
            public int TotalSales { get; set; }
        }
    }


