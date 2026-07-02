using System;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Lead : BaseEntity
    {
        public string Title { get; set; }
        public string Source { get; set; } // "Web", "Referral", "Cold Call"
        public string Status { get; set; } // "New", "Contacted", "Qualified", "Lost"
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Description { get; set; }
    }

    public class LeadFollowUp : BaseEntity
    {
        public int LeadId { get; set; }
        public Lead Lead { get; set; }
        public DateTime FollowUpDate { get; set; }
        public string Remarks { get; set; }
        public DateTime? NextFollowUpDate { get; set; }
    }

    public class CRMTask : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } // "Pending", "Completed"
        public string AssignedToEmployee { get; set; }
    }

    public class CRMNote : BaseEntity
    {
        public string EntityType { get; set; } // "Lead", "Customer"
        public int EntityId { get; set; }
        public string Content { get; set; }
    }
}
