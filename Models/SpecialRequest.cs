using System.ComponentModel.DataAnnotations;

namespace TrainTicketReservation.Models
{
    public class SpecialRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Booking ID is required")]
        [Display(Name = "Booking")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Request type is required")]
        [Display(Name = "Request Type")]
        public SpecialRequestType Type { get; set; }

        [Required(ErrorMessage = "Details are required")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Details must be between 5 and 1000 characters")]
        public string Details { get; set; }

        [Display(Name = "Request Status")]
        public SpecialRequestStatus Status { get; set; } = SpecialRequestStatus.Pending;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual Booking? Booking { get; set; }
    }
}
