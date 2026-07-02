using System;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateTime DOB { get; set; }
        public DateTime JoiningDate { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public int DesignationId { get; set; }
        public Designation Designation { get; set; }

        public decimal Salary { get; set; }
        public string Status { get; set; } // "Active", "Inactive"
        public string? UserId { get; set; } // Link to AspNetUsers table
    }
}
