namespace VisaCenter.Services
{
    public sealed class LeadQuery
    {
        public string SearchText { get; set; }

        public string Source { get; set; }

        public string VisaType { get; set; }

        public string ManagerName { get; set; }

        public int? ManagerId { get; set; }
    }
}
