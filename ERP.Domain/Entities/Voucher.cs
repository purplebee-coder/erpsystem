using System;
using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Voucher : BaseEntity
    {
        public string VoucherNumber { get; set; }
        public DateTime VoucherDate { get; set; }
        public string VoucherType { get; set; } // "Journal", "Payment", "Receipt", "Contra", "DebitNote", "CreditNote"
        public string ReferenceNumber { get; set; }
        public string Narration { get; set; }

        public ICollection<VoucherDetail> Details { get; set; } = new List<VoucherDetail>();
    }

    public class VoucherDetail : BaseEntity
    {
        public int VoucherId { get; set; }
        public Voucher Voucher { get; set; }

        public int LedgerId { get; set; }
        public Ledger Ledger { get; set; }

        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
    }
}
