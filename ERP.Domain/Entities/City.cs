using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class City : BaseEntity
    {
        public int StateId { get; set; }
        public State State { get; set; }
        public string Name { get; set; }
    }
}
