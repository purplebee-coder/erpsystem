using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Branch : BaseEntity
    {
        public int CompanyId { get; set; }
        public Company Company { get; set; }

        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }

        public ICollection<Location> Locations { get; set; } = new List<Location>();
        public ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
