using System;

namespace ERP.Domain.Entities
{
    public class LoginHistory
    {
        public int Id { get; set; }
        public string UserEmail { get; set; }
        public DateTime LoginTime { get; set; } = DateTime.UtcNow;
        public string IPAddress { get; set; }
        public string UserAgent { get; set; }
        public bool IsSuccess { get; set; }
    }
}
