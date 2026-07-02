using System;
using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class SalesOrder : BaseEntity
    {
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int? QuotationId { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }

        public string Status { get; set; } // "Pending", "Approved", "Invoiced", "Cancelled"
        public string Remarks { get; set; }

        public ICollection<SalesOrderDetail> Details { get; set; } = new List<SalesOrderDetail>();
    }

    public class SalesOrderDetail : BaseEntity
    {
        public int SalesOrderId { get; set; }
        public SalesOrder SalesOrder { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Total { get; set; }
    }
}
