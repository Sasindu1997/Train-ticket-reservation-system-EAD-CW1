using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainTicketReservation.Models
{
    public class Booking : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Passenger name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Passenger name must be between 2 and 100 characters")]
        [Display(Name = "Passenger Name")]
        public string PassengerName { get; set; }

        [Required(ErrorMessage = "Please select a train schedule")]
        [Display(Name = "Train Schedule")]
        public int TrainScheduleId { get; set; }

        [Required(ErrorMessage = "Travel date is required")]
        [Display(Name = "Travel Date")]
        [DataType(DataType.Date)]
        public DateTime TravelDate { get; set; }

        [Required(ErrorMessage = "Number of seats is required")]
        [Range(1, 10, ErrorMessage = "Please book between 1 and 10 seats")]
        [Display(Name = "Seats Booked")]
        public int SeatsBooked { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000000, ErrorMessage = "Price must be between LKR 0.01 and LKR 10,000,000")]
        [Display(Name = "Price Paid (LKR)")]
        [DisplayFormat(DataFormatString = "LKR {0:N2}", ApplyFormatInEditMode = false)]
        public decimal PricePaid { get; set; }

        [Display(Name = "Recurring Booking")]
        public bool IsRecurring { get; set; }

        [Display(Name = "Recurrence Pattern")]
        public BookingRecurrence Recurrence { get; set; }

        [Display(Name = "Recurrence End Date")]
        [DataType(DataType.Date)]
        public DateTime? RecurrenceEndDate { get; set; }

        [StringLength(500, ErrorMessage = "Special request notes cannot exceed 500 characters")]
        [Display(Name = "Special Request Notes")]
        public string? SpecialRequestNotes { get; set; }

        [Display(Name = "Booking Status")]
        public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        // Navigation properties
        public virtual TrainSchedule? TrainSchedule { get; set; }
        public virtual ICollection<SpecialRequest> SpecialRequests { get; set; } = new List<SpecialRequest>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (TravelDate.Date < DateTime.Today)
            {
                yield return new ValidationResult("Cannot book tickets for past dates. Please select today or a future date.", new[] { nameof(TravelDate) });
            }

            if (IsRecurring)
            {
                if (Recurrence == BookingRecurrence.None)
                {
                    yield return new ValidationResult("Recurrence type is required for recurring bookings.", new[] { nameof(Recurrence) });
                }

                if (RecurrenceEndDate == null)
                {
                    yield return new ValidationResult("Recurrence end date is required for recurring bookings.", new[] { nameof(RecurrenceEndDate) });
                }
                else if (RecurrenceEndDate <= TravelDate)
                {
                    yield return new ValidationResult("Recurrence end date must be after travel date.", new[] { nameof(RecurrenceEndDate) });
                }
                else if ((RecurrenceEndDate.Value - TravelDate).TotalDays > 365)
                {
                    yield return new ValidationResult("Recurring bookings cannot span more than 365 days.", new[] { nameof(RecurrenceEndDate) });
                }
            }
        }

        public List<DateTime> GetOccurrences(DateTime rangeStart, DateTime rangeEnd)
        {
            var occurrences = new List<DateTime>();

            if (!IsRecurring || Recurrence == BookingRecurrence.None)
            {
                if (TravelDate >= rangeStart && TravelDate <= rangeEnd)
                {
                    occurrences.Add(TravelDate);
                }
                return occurrences;
            }

            var endDate = RecurrenceEndDate ?? TravelDate;
            var currentDate = TravelDate;

            while (currentDate <= endDate && currentDate <= rangeEnd)
            {
                if (currentDate >= rangeStart)
                {
                    occurrences.Add(currentDate);
                }

                if (Recurrence == BookingRecurrence.Daily)
                {
                    currentDate = currentDate.AddDays(1);
                }
                else if (Recurrence == BookingRecurrence.Weekly)
                {
                    currentDate = currentDate.AddDays(7);
                }
            }

            return occurrences;
        }
    }
}
