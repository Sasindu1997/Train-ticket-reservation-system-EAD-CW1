using TrainTicketReservation.Models;

namespace TrainTicketReservation.Services
{
    public interface IScheduleService
    {
        Task<List<TrainSchedule>> GetAllAsync();
        Task<TrainSchedule?> GetByIdAsync(int id);
        Task AddAsync(TrainSchedule schedule);
        Task UpdateAsync(TrainSchedule schedule);
        Task<bool> DeleteAsync(int id);
        Task<int> SeatsBookedOnAsync(int scheduleId, DateTime date);
        Task<int> SeatsRemainingOnAsync(int scheduleId, DateTime date);

        List<TrainSchedule> GetAll();
        TrainSchedule? GetById(int id);
        void Add(TrainSchedule schedule);
        void Update(TrainSchedule schedule);
        bool Delete(int id);
        int SeatsBookedOn(int scheduleId, DateTime date);
        int SeatsRemainingOn(int scheduleId, DateTime date);
    }
}
