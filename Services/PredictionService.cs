using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TrainTicketReservation.Data;
using TrainTicketReservation.ViewModels;

namespace TrainTicketReservation.Services
{
    public class PredictionService : IPredictionService
    {
        private readonly TrainReservationDbContext _context;
        private readonly IScheduleService _scheduleService;

        public PredictionService(TrainReservationDbContext context, IScheduleService scheduleService)
        {
            _context = context;
            _scheduleService = scheduleService;
        }

        public async Task<PredictionViewModel> PredictOccupancyAndPriceAsync(int scheduleId, DateTime targetDate)
        {
            var schedule = await _scheduleService.GetByIdAsync(scheduleId);
            if (schedule == null)
            {
                return new PredictionViewModel
                {
                    PredictedOccupancy = 0,
                    SuggestedPrice = 0,
                    Explanation = "Schedule not found"
                };
            }

            if (schedule.IsUnderMaintenance)
            {
                return new PredictionViewModel
                {
                    PredictedOccupancy = 0,
                    SuggestedPrice = 0,
                    Explanation = "This train is currently under maintenance and not accepting bookings."
                };
            }

            if (!schedule.OperatingDays.Contains(targetDate.DayOfWeek))
            {
                return new PredictionViewModel
                {
                    PredictedOccupancy = 0,
                    SuggestedPrice = 0,
                    Explanation = $"This train does not operate on {targetDate.DayOfWeek}s."
                };
            }

            var historicalStartDate = targetDate.AddDays(-84);
            var historicalOccupancies = new List<double>();

            for (var date = historicalStartDate; date < targetDate; date = date.AddDays(7))
            {
                if (date.DayOfWeek == targetDate.DayOfWeek)
                {
                    var booked = await _scheduleService.SeatsBookedOnAsync(scheduleId, date);
                    var occupancy = (double)booked / schedule.TotalSeats;
                    historicalOccupancies.Add(occupancy);
                }
            }

            double baseOccupancy = 0.3;
            if (historicalOccupancies.Any())
            {
                baseOccupancy = historicalOccupancies.Average();
            }

            double trendAdjustment = 0;
            if (historicalOccupancies.Count >= 4)
            {
                var midpoint = historicalOccupancies.Count / 2;
                var olderHalf = historicalOccupancies.Take(midpoint).Average();
                var recentHalf = historicalOccupancies.Skip(midpoint).Average();
                trendAdjustment = (recentHalf - olderHalf) * 0.5;
            }

            double peakDayBump = 0;
            if (targetDate.DayOfWeek == DayOfWeek.Friday || targetDate.DayOfWeek == DayOfWeek.Saturday || targetDate.DayOfWeek == DayOfWeek.Sunday)
            {
                peakDayBump = 0.15;
            }

            var currentBooked = await _scheduleService.SeatsBookedOnAsync(scheduleId, targetDate);
            var currentOccupancy = (double)currentBooked / schedule.TotalSeats;

            var predictedOccupancy = Math.Max(currentOccupancy, Math.Min(1.0, baseOccupancy + trendAdjustment + peakDayBump));

            decimal suggestedPrice = schedule.BasePrice;
            if (predictedOccupancy >= 0.9)
            {
                suggestedPrice *= 1.25m;
            }
            else if (predictedOccupancy >= 0.7)
            {
                suggestedPrice *= 1.12m;
            }
            else if (predictedOccupancy <= 0.25)
            {
                suggestedPrice *= 0.9m;
            }

            var explanation = $"Predicted occupancy for {schedule.TrainName} on {targetDate:dddd, MMMM dd, yyyy} is {predictedOccupancy:P0}. ";
            explanation += $"Historical average over the last 12 weeks for {targetDate.DayOfWeek}s was {baseOccupancy:P0}. ";

            if (trendAdjustment > 0.05)
            {
                explanation += "Recent bookings show an upward trend. ";
            }
            else if (trendAdjustment < -0.05)
            {
                explanation += "Recent bookings show a downward trend. ";
            }

            if (peakDayBump > 0)
            {
                explanation += "Weekend demand typically increases occupancy. ";
            }

            explanation += $"Currently {currentBooked} seats are booked ({currentOccupancy:P0}). ";
            explanation += $"Suggested price: LKR {suggestedPrice:F2} (base price: LKR {schedule.BasePrice:F2}).";

            return new PredictionViewModel
            {
                PredictedOccupancy = predictedOccupancy * 100,
                SuggestedPrice = suggestedPrice,
                Explanation = explanation
            };
        }

        public async Task<string> AnswerAsync(string userMessage)
        {
            DateTime? targetDate = null;
            var dateMatch = Regex.Match(userMessage, @"(\d{1,2})/(\d{1,2})/(\d{4})");
            if (dateMatch.Success)
            {
                if (DateTime.TryParseExact(dateMatch.Value, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                {
                    targetDate = parsedDate;
                }
            }

            if (targetDate == null)
            {
                targetDate = DateTime.Today.AddDays(7);
            }

            var schedules = await _scheduleService.GetAllAsync();
            var messageLower = userMessage.ToLower();

            var matchedSchedule = schedules.FirstOrDefault(s =>
                messageLower.Contains(s.TrainName.ToLower()) ||
                messageLower.Contains(s.Origin.ToLower()) ||
                messageLower.Contains(s.Destination.ToLower())
            );

            if (matchedSchedule == null && schedules.Any())
            {
                matchedSchedule = schedules.First();
            }

            if (matchedSchedule == null)
            {
                return "I couldn't find any train schedules in the system.";
            }

            var prediction = await PredictOccupancyAndPriceAsync(matchedSchedule.Id, targetDate.Value);
            return $"**{matchedSchedule.TrainName}** ({matchedSchedule.RouteLabel})\n\n{prediction.Explanation}";
        }

        // Synchronous wrapper methods 
        public PredictionViewModel PredictOccupancyAndPrice(int scheduleId, DateTime targetDate)
            => PredictOccupancyAndPriceAsync(scheduleId, targetDate).Result;

        public string Answer(string userMessage) => AnswerAsync(userMessage).Result;
    }
}
