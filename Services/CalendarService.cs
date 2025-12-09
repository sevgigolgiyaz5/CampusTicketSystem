using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CampusTicketSystem.Services
{
    public class CalendarService : ICalendarService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<CalendarService> _logger;
        private readonly HttpClient _httpClient;
        private readonly string? _calendarApiUrl;

        public CalendarService(
            IConfiguration configuration,
            ILogger<CalendarService> logger,
            HttpClient httpClient)
        {
            _configuration = configuration;
            _logger = logger;
            _httpClient = httpClient;
            _calendarApiUrl = _configuration["Calendar:ApiUrl"]; // Mock API URL
        }

        public Task<bool> CheckIfAppointmentRelatedAsync(string description)
        {
            var keywords = new[] { "randevu", "appointment", "meeting", "görüşme", "danışman", "advisor", "consultation" };
            var lowerDescription = description.ToLowerInvariant();
            var result = keywords.Any(keyword => lowerDescription.Contains(keyword));
            return Task.FromResult(result);
        }

        public async Task<List<CalendarSlot>> GetAvailableSlotsAsync(DateTime startDate, DateTime endDate, string? department = null)
        {
            try
            {
                _logger.LogInformation("Calendar Service: Getting available slots from {StartDate} to {EndDate}", startDate, endDate);

                // Mock implementation - gerçek API yerine simüle edilmiş slot'lar döndürüyoruz
                if (string.IsNullOrEmpty(_calendarApiUrl))
                {
                    _logger.LogInformation("Calendar Service: Using mock calendar slots (API URL not configured)");
                    return GetMockSlots(startDate, endDate, department);
                }

                // Gerçek API çağrısı yapılabilir
                var response = await _httpClient.GetAsync($"{_calendarApiUrl}/slots?start={startDate:yyyy-MM-dd}&end={endDate:yyyy-MM-dd}&department={department}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("Calendar Service: Successfully retrieved slots from API");
                    // JSON deserialize edilebilir
                    return GetMockSlots(startDate, endDate, department); // Şimdilik mock döndürüyoruz
                }

                _logger.LogWarning("Calendar Service: API call failed, using mock slots");
                return GetMockSlots(startDate, endDate, department);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Calendar Service: Error getting available slots");
                return GetMockSlots(startDate, endDate, department);
            }
        }

        public async Task<CalendarEvent?> CreateEventAsync(CreateCalendarEventRequest request)
        {
            try
            {
                _logger.LogInformation("Calendar Service: Creating calendar event: {Title} at {StartTime}", request.Title, request.StartTime);

                if (string.IsNullOrEmpty(_calendarApiUrl))
                {
                    _logger.LogInformation("Calendar Service: Using mock event creation (API URL not configured)");
                    return new CalendarEvent
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = request.Title,
                        StartTime = request.StartTime,
                        EndTime = request.EndTime,
                        Description = request.Description,
                        AttendeeEmail = request.AttendeeEmail
                    };
                }

                // Gerçek API çağrısı
                var json = System.Text.Json.JsonSerializer.Serialize(request);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_calendarApiUrl}/events", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("Calendar Service: Successfully created event via API");
                    // JSON deserialize edilebilir
                    return new CalendarEvent
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = request.Title,
                        StartTime = request.StartTime,
                        EndTime = request.EndTime,
                        Description = request.Description,
                        AttendeeEmail = request.AttendeeEmail
                    };
                }

                _logger.LogWarning("Calendar Service: API call failed, using mock event");
                return new CalendarEvent
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = request.Title,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    Description = request.Description,
                    AttendeeEmail = request.AttendeeEmail
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Calendar Service: Error creating calendar event");
                return null;
            }
        }

        private List<CalendarSlot> GetMockSlots(DateTime startDate, DateTime endDate, string? department)
        {
            var slots = new List<CalendarSlot>();
            var currentDate = startDate.Date;

            while (currentDate <= endDate.Date)
            {
                // Her gün için 9:00-17:00 arası saat başı slot'lar oluştur
                for (int hour = 9; hour < 17; hour++)
                {
                    var slotStart = currentDate.AddHours(hour);
                    var slotEnd = slotStart.AddHours(1);

                    // Bazı slot'ları dolu göster (mock)
                    var isAvailable = (hour + (int)currentDate.DayOfWeek) % 3 != 0;

                    slots.Add(new CalendarSlot
                    {
                        StartTime = slotStart,
                        EndTime = slotEnd,
                        IsAvailable = isAvailable,
                        Department = department
                    });
                }

                currentDate = currentDate.AddDays(1);
            }

            return slots.Where(s => s.IsAvailable).ToList();
        }
    }
}

