using Microsoft.AspNetCore.Mvc;
using TrainTicketReservation.Models;
using TrainTicketReservation.Services;
using TrainTicketReservation.ViewModels;

namespace TrainTicketReservation.Controllers
{
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IScheduleService _scheduleService;
        private readonly ISpecialRequestService _requestService;

        public BookingsController(IBookingService bookingService, IScheduleService scheduleService,
            ISpecialRequestService requestService)
        {
            _bookingService = bookingService;
            _scheduleService = scheduleService;
            _requestService = requestService;
        }

        public IActionResult Index()
        {
            var bookings = _bookingService.GetAll();
            return View(bookings);
        }

        public IActionResult Details(int id)
        {
            var booking = _bookingService.GetById(id);
            if (booking == null)
            {
                return NotFound();
            }

            ViewBag.Schedule = _scheduleService.GetById(booking.TrainScheduleId);
            ViewBag.SpecialRequests = _requestService.GetByBookingId(booking.Id);
            return View(booking);
        }

        public IActionResult Create()
        {
            var model = new BookingFormViewModel
            {
                Booking = new Booking
                {
                    TravelDate = DateTime.Today.AddDays(1),
                    SeatsBooked = 1
                },
                AvailableSchedules = _scheduleService.GetAll()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(Booking booking)
        {
            var schedule = _scheduleService.GetById(booking.TrainScheduleId);
            if (schedule != null)
            {
                var expectedPrice = schedule.BasePrice * booking.SeatsBooked;
                if (Math.Abs(booking.PricePaid - expectedPrice) > 0.01m)
                {
                    booking.PricePaid = expectedPrice;
                }
            }

            if (booking.SeatsBooked < 1)
            {
                ModelState.AddModelError("Booking.SeatsBooked", "At least 1 seat must be booked");
            }

            if (booking.SeatsBooked > 10)
            {
                ModelState.AddModelError("Booking.SeatsBooked", "Maximum 10 seats allowed per booking");
            }

            if (!ModelState.IsValid)
            {
                var model = new BookingFormViewModel
                {
                    Booking = booking,
                    AvailableSchedules = _scheduleService.GetAll()
                };
                return View(model);
            }

            var result = _bookingService.Add(booking);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                var model = new BookingFormViewModel
                {
                    Booking = booking,
                    AvailableSchedules = _scheduleService.GetAll()
                };
                return View(model);
            }

            TempData["Message"] = "Booking created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var booking = _bookingService.GetById(id);
            if (booking == null)
            {
                return NotFound();
            }

            var model = new BookingFormViewModel
            {
                Booking = booking,
                AvailableSchedules = _scheduleService.GetAll()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                var model = new BookingFormViewModel
                {
                    Booking = booking,
                    AvailableSchedules = _scheduleService.GetAll()
                };
                return View(model);
            }

            var result = _bookingService.Update(booking);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                var model = new BookingFormViewModel
                {
                    Booking = booking,
                    AvailableSchedules = _scheduleService.GetAll()
                };
                return View(model);
            }

            TempData["Message"] = "Booking updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var booking = _bookingService.GetById(id);
            if (booking == null)
            {
                return NotFound();
            }

            ViewBag.Schedule = _scheduleService.GetById(booking.TrainScheduleId);
            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _bookingService.Delete(id);
            TempData["Message"] = "Booking deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CheckAvailability(int scheduleId, DateTime date)
        {
            var remaining = _scheduleService.SeatsRemainingOn(scheduleId, date);
            return Json(new { availableSeats = remaining });
        }
    }
}
