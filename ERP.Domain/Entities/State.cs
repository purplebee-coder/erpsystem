using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class State : BaseEntity
    {
        public int CountryId { get; set; }
        public Country Country { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
