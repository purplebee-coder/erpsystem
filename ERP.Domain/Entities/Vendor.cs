using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Vendor : BaseEntity
    {
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
        public string GST { get; set; }
        public string PAN { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public decimal OpeningBalance { get; set; }
        public string PaymentTerms { get; set; } // e.g. "Net 30", "COD"
    }
}
