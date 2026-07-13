namespace TrainTicketReservation.Services
{
    public class BookingResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }

        public static BookingResult Ok()
        {
            return new BookingResult { Success = true };
        }

        public static BookingResult Fail(string message)
        {
            return new BookingResult { Success = false, ErrorMessage = message };
        }
    }
}
