using System;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class CollectionEntry : BaseEntity
    {
        public string ReceiptNumber { get; set; }
        public DateTime CollectionDate { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public decimal Amount { get; set; }
        public string PaymentMode { get; set; } // "Cash", "Cheque", "Bank Transfer"
        public string ChequeNumber { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string ChequeStatus { get; set; } // "Pending", "Cleared", "Bounced"
        public DateTime? ClearanceDate { get; set; }

        public string Remarks { get; set; }
    }
}
