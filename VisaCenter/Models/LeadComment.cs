using System;

namespace VisaCenter.Models
{
    public sealed class LeadComment
    {
        public int Id { get; set; }

        public int LeadId { get; set; }

        public string AuthorName { get; set; }

        public string CommentText { get; set; }

        public DateTime CreatedAt { get; set; }

        public override string ToString()
        {
            return string.Format("{0:dd.MM.yyyy HH:mm} - {1}: {2}", CreatedAt, AuthorName, CommentText);
        }
    }
}
