using System;
using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class PurchaseEntry : BaseEntity
    {
        public string SupplierInvoiceNumber { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int VendorId { get; set; }
        public Vendor Vendor { get; set; }

        public int? PurchaseOrderId { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }

        public string Remarks { get; set; }

        public ICollection<PurchaseEntryDetail> Details { get; set; } = new List<PurchaseEntryDetail>();
    }

    public class PurchaseEntryDetail : BaseEntity
    {
        public int PurchaseEntryId { get; set; }
        public PurchaseEntry PurchaseEntry { get; set; }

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
