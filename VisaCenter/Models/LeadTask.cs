using System;

namespace VisaCenter.Models
{
    public sealed class LeadTask
    {
        public int Id { get; set; }

        public int LeadId { get; set; }

        public string Title { get; set; }

        public DateTime DueAt { get; set; }

        public bool IsCompleted { get; set; }

        public string AssignedTo { get; set; }

        public override string ToString()
        {
            return string.Format("{0}{1} ({2:dd.MM HH:mm})", IsCompleted ? "[Выполнено] " : string.Empty, Title, DueAt);
        }
    }
}
