namespace VisaCenter.Models
{
    public sealed class LeadAttachment
    {
        public int Id { get; set; }

        public int LeadId { get; set; }

        public string FileName { get; set; }

        public string FilePath { get; set; }

        public override string ToString()
        {
            return FileName;
        }
    }
}
