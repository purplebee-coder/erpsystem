using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Ledger : BaseEntity
    {
        public string Name { get; set; }
        public int AccountGroupId { get; set; }
        public AccountGroup AccountGroup { get; set; }

        public decimal OpeningBalance { get; set; }
        public string OpeningBalanceType { get; set; } // "Dr", "Cr"
        public decimal CurrentBalance { get; set; }

        public string Description { get; set; }
    }
}
