namespace TravelCompanyApp.Models
{
    public class Tour
    {
        public int TourID { get; set; }
        public string Organizer { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Manager { get; set; } = string.Empty;
        public int AvailableSeats { get; set; }
        public DateTime BookingStartDate { get; set; }
        public DateTime BookingEndDate { get; set; }
        public int Duration { get; set; }

        // Для редактирования (ID-поля)
        public string OrganizerINN { get; set; } = string.Empty;
        public int CountryID { get; set; }
        public int ManagerID { get; set; }
    }
}