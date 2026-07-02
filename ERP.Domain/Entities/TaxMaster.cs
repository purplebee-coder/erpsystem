using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class TaxMaster : BaseEntity
    {
        public string Name { get; set; }
        public decimal Percentage { get; set; }
    }
}
