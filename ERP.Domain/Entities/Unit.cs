using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Unit : BaseEntity
    {
        public string Name { get; set; }
        public string Code { get; set; }
    }
}
