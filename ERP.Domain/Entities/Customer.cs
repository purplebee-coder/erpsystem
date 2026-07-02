using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string CompanyName { get; set; }
        public string GST { get; set; }
        public string PAN { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string BillingAddress { get; set; }
        public string ShippingAddress { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal Outstanding { get; set; }
        public decimal OpeningBalance { get; set; }
        public string CustomerType { get; set; } // "Retail", "Wholesale", "Corporate"
    }
}
