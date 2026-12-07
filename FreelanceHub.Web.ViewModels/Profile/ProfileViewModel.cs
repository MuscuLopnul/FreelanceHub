namespace FreelanceHub.Web.ViewModels.Profile
{
    public class ProfileViewModel
    {
        public string FreelancerName { get; set; } = string.Empty;

        public string Profession { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? Skills { get; set; }

        public string? PortfolioUrl { get; set; }

        public decimal HourlyRate { get; set; }
    }
}