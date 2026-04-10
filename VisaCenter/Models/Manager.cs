namespace VisaCenter.Models
{
    public sealed class Manager
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string RoleName { get; set; }

        public bool IsActive { get; set; }

        public override string ToString()
        {
            return FullName;
        }
    }
}
