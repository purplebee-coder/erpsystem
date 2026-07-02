using System;

namespace ERP.Domain.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Action { get; set; } // "CREATE", "UPDATE", "DELETE"
        public string TableName { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string KeyValues { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
    }
}
