using TrainTicketReservation.ViewModels;

namespace TrainTicketReservation.Services
{
    public interface IPredictionService
    {
        // Async methods
        Task<PredictionViewModel> PredictOccupancyAndPriceAsync(int scheduleId, DateTime targetDate);
        Task<string> AnswerAsync(string userMessage);

        // Synchronous methods 
        PredictionViewModel PredictOccupancyAndPrice(int scheduleId, DateTime targetDate);
        string Answer(string userMessage);
    }
}
