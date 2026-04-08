using System;
using System.Collections.Generic;

namespace VisaCenter.Models
{
    public sealed class Lead
    {
        public Lead()
        {
            Comments = new List<LeadComment>();
            Tasks = new List<LeadTask>();
            Attachments = new List<LeadAttachment>();
            ActivityLog = new List<ActivityLogEntry>();
        }

        public int Id { get; set; }

        public string FullName { get; set; }

        public string PhoneNumber { get; set; }

        public string LeadSource { get; set; }

        public string VisaType { get; set; }

        public string Country { get; set; }

        public string Notes { get; set; }

        public LeadStage Stage { get; set; }

        public int ManagerId { get; set; }

        public string ManagerName { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public List<LeadComment> Comments { get; set; }

        public List<LeadTask> Tasks { get; set; }

        public List<LeadAttachment> Attachments { get; set; }

        public List<ActivityLogEntry> ActivityLog { get; set; }
    }
}
