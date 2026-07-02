using System;
using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Quotation : BaseEntity
    {
        public string QuotationNumber { get; set; }
        public DateTime QuotationDate { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }

        public string Status { get; set; } // "Draft", "Approved", "Rejected", "Converted"
        public string Remarks { get; set; }

        public ICollection<QuotationDetail> Details { get; set; } = new List<QuotationDetail>();
    }

    public class QuotationDetail : BaseEntity
    {
        public int QuotationId { get; set; }
        public Quotation Quotation { get; set; }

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
