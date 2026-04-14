namespace TravelCompanyApp.Models
{
    public class Client
    {
        public int ClientID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string PassportData { get; set; } = string.Empty;
        public string ForeignPassportData { get; set; } = string.Empty;
    }
}