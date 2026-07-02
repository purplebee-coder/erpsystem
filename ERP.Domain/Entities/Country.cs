using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Country : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<State> States { get; set; } = new List<State>();
    }
}
