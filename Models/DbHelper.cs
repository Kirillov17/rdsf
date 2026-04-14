using System.Data;
using System.Data.SqlClient;
using TravelCompanyApp.Models;

namespace TravelCompanyApp.Database
{
    public class DbHelper
    {
        // ВАША рабочая строка подключения (скопирована из appsettings.json)
        private readonly string _connectionString = "Server=WIN-AQGQ1650J0K\\SQLEXPRESS;Database=TravelCompany;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False;TrustServerCertificate=True";

        public DbHelper()
        {
            // Проверяем подключение при создании
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    Console.WriteLine("Подключение к БД успешно!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подключения: {ex.Message}");
                throw new Exception($"Не удалось подключиться к БД.\nДетали: {ex.Message}");
            }
        }

        // Получить туры за указанный период
        public List<Tour> GetToursByDateRange(DateTime startDate, DateTime endDate)
        {
            var tours = new List<Tour>();
            var query = @"
                SELECT 
                    t.TourID,
                    p.CompanyName AS Organizer,
                    c.CountryName AS Country,
                    e.FullName AS Manager,
                    t.AvailableSeats,
                    t.BookingStartDate,
                    t.BookingEndDate,
                    t.Duration,
                    t.OrganizerINN,
                    t.CountryID,
                    t.ManagerID
                FROM Tours t
                JOIN Partners p ON t.OrganizerINN = p.INN
                JOIN Countries c ON t.CountryID = c.CountryID
                JOIN Employees e ON t.ManagerID = e.EmployeeID
                WHERE t.BookingStartDate <= @EndDate 
                  AND t.BookingEndDate >= @StartDate
                ORDER BY t.BookingStartDate";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tours.Add(new Tour
                            {
                                TourID = reader.GetInt32(0),
                                Organizer = reader.GetString(1),
                                Country = reader.GetString(2),
                                Manager = reader.GetString(3),
                                AvailableSeats = reader.GetInt32(4),
                                BookingStartDate = reader.GetDateTime(5),
                                BookingEndDate = reader.GetDateTime(6),
                                Duration = reader.GetInt32(7),
                                OrganizerINN = reader.GetString(8),
                                CountryID = reader.GetInt32(9),
                                ManagerID = reader.GetInt32(10)
                            });
                        }
                    }
                }
            }
            return tours;
        }

        // Получить клиентов по туру
        public List<Client> GetClientsByTourId(int tourId)
        {
            var clients = new List<Client>();
            var query = @"
                SELECT 
                    cl.ClientID,
                    cl.FullName,
                    cl.Age,
                    cl.PassportData,
                    cl.ForeignPassportData
                FROM Applications a
                JOIN Clients cl ON a.ClientID = cl.ClientID
                WHERE a.TourID = @TourId";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TourId", tourId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clients.Add(new Client
                            {
                                ClientID = reader.GetInt32(0),
                                FullName = reader.GetString(1),
                                Age = reader.GetInt32(2),
                                PassportData = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                ForeignPassportData = reader.IsDBNull(4) ? "" : reader.GetString(4)
                            });
                        }
                    }
                }
            }
            return clients;
        }

        // Обновить тур
        public bool UpdateTour(Tour tour)
        {
            var query = @"
                UPDATE Tours 
                SET AvailableSeats = @AvailableSeats,
                    BookingStartDate = @BookingStartDate,
                    BookingEndDate = @BookingEndDate,
                    Duration = @Duration
                WHERE TourID = @TourID";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TourID", tour.TourID);
                    cmd.Parameters.AddWithValue("@AvailableSeats", tour.AvailableSeats);
                    cmd.Parameters.AddWithValue("@BookingStartDate", tour.BookingStartDate);
                    cmd.Parameters.AddWithValue("@BookingEndDate", tour.BookingEndDate);
                    cmd.Parameters.AddWithValue("@Duration", tour.Duration);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        // Получить все страны
        public List<Country> GetAllCountries()
        {
            var countries = new List<Country>();
            var query = "SELECT CountryID, CountryName FROM Countries ORDER BY CountryName";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            countries.Add(new Country
                            {
                                CountryID = reader.GetInt32(0),
                                CountryName = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            return countries;
        }

        // Получить всех сотрудников
        public List<Employee> GetAllEmployees()
        {
            var employees = new List<Employee>();
            var query = "SELECT EmployeeID, FullName FROM Employees ORDER BY FullName";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(new Employee
                            {
                                EmployeeID = reader.GetInt32(0),
                                FullName = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            return employees;
        }

        // Получить всех партнёров
        public List<Partner> GetAllPartners()
        {
            var partners = new List<Partner>();
            var query = "SELECT INN, CompanyName FROM Partners ORDER BY CompanyName";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            partners.Add(new Partner
                            {
                                INN = reader.GetString(0),
                                CompanyName = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            return partners;
        }

        public bool TestConnection()
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TestConnection failed: {ex.Message}");
                return false;
            }
        }
    }
}