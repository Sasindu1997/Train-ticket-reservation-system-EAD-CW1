using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public interface IScheduleService
    {
        List<TrainSchedule> GetAll();
        TrainSchedule GetById(int id);
        void Add(TrainSchedule schedule);
        void Update(TrainSchedule schedule);
        bool Delete(int id);
        int SeatsBookedOn(int scheduleId, DateTime date);
        int SeatsRemainingOn(int scheduleId, DateTime date);
    }
}
