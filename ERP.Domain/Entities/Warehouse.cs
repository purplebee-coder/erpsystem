using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Warehouse : BaseEntity
    {
        public int BranchId { get; set; }
        public Branch Branch { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
    }
}
