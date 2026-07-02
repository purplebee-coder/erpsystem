using System;
using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Company : BaseEntity
    {
        public string Name { get; set; }
        public string GSTNumber { get; set; }
        public string PAN { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string LogoPath { get; set; }
        public DateTime FinancialYearStart { get; set; }
        public DateTime FinancialYearEnd { get; set; }

        public ICollection<Branch> Branches { get; set; } = new List<Branch>();
    }
}
