using System;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class StockLedger : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; }

        public decimal Quantity { get; set; } // Positive for inward, negative for outward
        public string TransactionType { get; set; } // "Purchase", "Sales", "Adjustment", etc.
        public int TransactionHeaderId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string ReferenceNumber { get; set; }
    }
}
