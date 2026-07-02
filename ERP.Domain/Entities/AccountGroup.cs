using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class AccountGroup : BaseEntity
    {
        public string Name { get; set; }
        public int? ParentGroupId { get; set; }
        public AccountGroup ParentGroup { get; set; }
        public string Nature { get; set; } // "Asset", "Liability", "Equity", "Revenue", "Expense"

        public ICollection<AccountGroup> SubGroups { get; set; } = new List<AccountGroup>();
        public ICollection<Ledger> Ledgers { get; set; } = new List<Ledger>();
    }
}
