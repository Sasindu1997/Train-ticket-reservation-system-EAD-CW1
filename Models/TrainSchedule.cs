using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainTicketReservation.Models
{
    public class TrainSchedule : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Train name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Train name must be between 2 and 100 characters")]
        [Display(Name = "Train Name")]
        public string TrainName { get; set; }

        [Required(ErrorMessage = "Origin station is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Origin must be between 2 and 100 characters")]
        public string Origin { get; set; }

        [Required(ErrorMessage = "Destination station is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Destination must be between 2 and 100 characters")]
        public string Destination { get; set; }

        [Required(ErrorMessage = "Departure time is required")]
        [Display(Name = "Departure Time")]
        public TimeSpan DepartureTime { get; set; }

        [Required(ErrorMessage = "Arrival time is required")]
        [Display(Name = "Arrival Time")]
        public TimeSpan ArrivalTime { get; set; }

        [Display(Name = "Operating Days")]
        public List<DayOfWeek> OperatingDays { get; set; } = new List<DayOfWeek>();

        [Required(ErrorMessage = "Total seats is required")]
        [Range(1, 2000, ErrorMessage = "Total seats must be between 1 and 2000")]
        [Display(Name = "Total Seats")]
        public int TotalSeats { get; set; }

        [Required(ErrorMessage = "Base price is required")]
        [Range(0.01, 1000000, ErrorMessage = "Base price must be between LKR 0.01 and LKR 1,000,000")]
        [Display(Name = "Base Price (LKR)")]
        [DisplayFormat(DataFormatString = "LKR {0:N2}", ApplyFormatInEditMode = false)]
        public decimal BasePrice { get; set; }

        [Display(Name = "Under Maintenance")]
        public bool IsUnderMaintenance { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        [NotMapped]
        public string RouteLabel => $"{Origin} to {Destination}";

        [NotMapped]
        public string OperatingDaysLabel => string.Join(", ", OperatingDays.OrderBy(d => d));

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Origin != null && Destination != null && Origin.Equals(Destination, StringComparison.OrdinalIgnoreCase))
            {
                yield return new ValidationResult("Origin and Destination cannot be the same", new[] { nameof(Destination) });
            }

            if (ArrivalTime <= DepartureTime)
            {
                yield return new ValidationResult("Arrival time must be after departure time", new[] { nameof(ArrivalTime) });
            }

            if (OperatingDays == null || OperatingDays.Count == 0)
            {
                yield return new ValidationResult("At least one operating day must be selected", new[] { nameof(OperatingDays) });
            }
        }
    }
}
