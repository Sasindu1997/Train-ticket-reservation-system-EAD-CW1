using TrainTicketReservation.Models;

namespace TrainTicketReservation.Data
{
    public class InMemoryDataStore
    {
        private static readonly object _lock = new object();

        public List<TrainSchedule> Schedules { get; private set; }
        public List<Booking> Bookings { get; private set; }
        public List<SpecialRequest> SpecialRequests { get; private set; }

        private int _scheduleIdCounter = 1;
        private int _bookingIdCounter = 1;
        private int _requestIdCounter = 1;

        public InMemoryDataStore()
        {
            Schedules = new List<TrainSchedule>();
            Bookings = new List<Booking>();
            SpecialRequests = new List<SpecialRequest>();
            SeedData();
        }

        public int GetNextScheduleId()
        {
            lock (_lock)
            {
                return _scheduleIdCounter++;
            }
        }

        public int GetNextBookingId()
        {
            lock (_lock)
            {
                return _bookingIdCounter++;
            }
        }

        public int GetNextRequestId()
        {
            lock (_lock)
            {
                return _requestIdCounter++;
            }
        }

        private void SeedData()
        {
            Schedules.Add(new TrainSchedule
            {
                Id = GetNextScheduleId(),
                TrainName = "London Express",
                Origin = "London",
                Destination = "Manchester",
                DepartureTime = new TimeSpan(8, 30, 0),
                ArrivalTime = new TimeSpan(11, 45, 0),
                OperatingDays = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday },
                TotalSeats = 200,
                BasePrice = 45.50m,
                IsUnderMaintenance = false
            });

            Schedules.Add(new TrainSchedule
            {
                Id = GetNextScheduleId(),
                TrainName = "Weekend Traveller",
                Origin = "Birmingham",
                Destination = "Edinburgh",
                DepartureTime = new TimeSpan(9, 0, 0),
                ArrivalTime = new TimeSpan(14, 30, 0),
                OperatingDays = new List<DayOfWeek> { DayOfWeek.Saturday, DayOfWeek.Sunday },
                TotalSeats = 150,
                BasePrice = 65.00m,
                IsUnderMaintenance = false
            });

            Schedules.Add(new TrainSchedule
            {
                Id = GetNextScheduleId(),
                TrainName = "Coastal Line",
                Origin = "Brighton",
                Destination = "Portsmouth",
                DepartureTime = new TimeSpan(10, 15, 0),
                ArrivalTime = new TimeSpan(11, 45, 0),
                OperatingDays = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday, DayOfWeek.Sunday },
                TotalSeats = 80,
                BasePrice = 18.75m,
                IsUnderMaintenance = false
            });

            var today = DateTime.Today;

            Bookings.Add(new Booking
            {
                Id = GetNextBookingId(),
                PassengerName = "John Smith",
                TrainScheduleId = 1,
                TravelDate = today.AddDays(5),
                SeatsBooked = 2,
                PricePaid = 91.00m,
                IsRecurring = false,
                Recurrence = BookingRecurrence.None,
                Status = BookingStatus.Confirmed,
                CreatedAt = DateTime.Now.AddDays(-2)
            });

            Bookings.Add(new Booking
            {
                Id = GetNextBookingId(),
                PassengerName = "Emma Watson",
                TrainScheduleId = 1,
                TravelDate = today.AddDays(-14),
                SeatsBooked = 1,
                PricePaid = 45.50m,
                IsRecurring = true,
                Recurrence = BookingRecurrence.Weekly,
                RecurrenceEndDate = today.AddDays(14),
                SpecialRequestNotes = "Weekly commute to Manchester",
                Status = BookingStatus.Confirmed,
                CreatedAt = DateTime.Now.AddDays(-20)
            });

            Bookings.Add(new Booking
            {
                Id = GetNextBookingId(),
                PassengerName = "Michael Brown",
                TrainScheduleId = 2,
                TravelDate = today.AddDays(-3),
                SeatsBooked = 4,
                PricePaid = 260.00m,
                IsRecurring = false,
                Recurrence = BookingRecurrence.None,
                Status = BookingStatus.Completed,
                CreatedAt = DateTime.Now.AddDays(-10)
            });

            Bookings.Add(new Booking
            {
                Id = GetNextBookingId(),
                PassengerName = "Sarah Johnson",
                TrainScheduleId = 3,
                TravelDate = today.AddDays(3),
                SeatsBooked = 1,
                PricePaid = 18.75m,
                IsRecurring = false,
                Recurrence = BookingRecurrence.None,
                Status = BookingStatus.Confirmed,
                CreatedAt = DateTime.Now.AddDays(-1)
            });

            Bookings.Add(new Booking
            {
                Id = GetNextBookingId(),
                PassengerName = "David Wilson",
                TrainScheduleId = 1,
                TravelDate = today.AddDays(1),
                SeatsBooked = 3,
                PricePaid = 136.50m,
                IsRecurring = false,
                Recurrence = BookingRecurrence.None,
                Status = BookingStatus.Confirmed,
                CreatedAt = DateTime.Now
            });

            SpecialRequests.Add(new SpecialRequest
            {
                Id = GetNextRequestId(),
                BookingId = 1,
                Type = SpecialRequestType.WindowSeat,
                Details = "Two window seats together if possible",
                Status = SpecialRequestStatus.Pending,
                CreatedAt = DateTime.Now.AddDays(-2)
            });

            SpecialRequests.Add(new SpecialRequest
            {
                Id = GetNextRequestId(),
                BookingId = 3,
                Type = SpecialRequestType.ExtraLuggage,
                Details = "Family bringing 6 large suitcases",
                Status = SpecialRequestStatus.Fulfilled,
                CreatedAt = DateTime.Now.AddDays(-9)
            });
        }
    }
}
