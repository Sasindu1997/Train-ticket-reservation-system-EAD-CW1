using TrainTicketReservation.ViewModels;

namespace TrainTicketReservation.Services
{
    public interface IPredictionService
    {
        PredictionViewModel PredictOccupancyAndPrice(int scheduleId, DateTime targetDate);
        string Answer(string userMessage);
    }
}
