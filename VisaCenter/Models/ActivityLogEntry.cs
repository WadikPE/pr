using System;

namespace VisaCenter.Models
{
    public sealed class ActivityLogEntry
    {
        public int Id { get; set; }

        public int LeadId { get; set; }

        public string ActionType { get; set; }

        public string Description { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public override string ToString()
        {
            return string.Format("{0:dd.MM.yyyy HH:mm} - {1}", CreatedAt, Description);
        }
    }
}
