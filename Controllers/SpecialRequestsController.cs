using Microsoft.AspNetCore.Mvc;
using TrainTicketReservation.Models;
using TrainTicketReservation.Services;

namespace TrainTicketReservation.Controllers
{
    public class SpecialRequestsController : Controller
    {
        private readonly ISpecialRequestService _requestService;
        private readonly IBookingService _bookingService;
        private readonly IScheduleService _scheduleService;

        public SpecialRequestsController(ISpecialRequestService requestService, IBookingService bookingService,
            IScheduleService scheduleService)
        {
            _requestService = requestService;
            _bookingService = bookingService;
            _scheduleService = scheduleService;
        }

        public IActionResult Index()
        {
            var requests = _requestService.GetAll();
            return View(requests);
        }

        public IActionResult Details(int id)
        {
            var request = _requestService.GetById(id);
            if (request == null)
            {
                return NotFound();
            }

            ViewBag.Booking = _bookingService.GetById(request.BookingId);
            return View(request);
        }

        public IActionResult Create(int? bookingId)
        {
            var model = new SpecialRequest();
            if (bookingId.HasValue)
            {
                model.BookingId = bookingId.Value;
            }

            ViewBag.Bookings = _bookingService.GetAll();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(SpecialRequest request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Bookings = _bookingService.GetAll();
                return View(request);
            }

            var success = _requestService.Add(request);
            if (!success)
            {
                ModelState.AddModelError("", "Booking not found.");
                ViewBag.Bookings = _bookingService.GetAll();
                return View(request);
            }

            TempData["Message"] = "Special request created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var request = _requestService.GetById(id);
            if (request == null)
            {
                return NotFound();
            }

            ViewBag.Bookings = _bookingService.GetAll();
            return View(request);
        }

        [HttpPost]
        public IActionResult Edit(SpecialRequest request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Bookings = _bookingService.GetAll();
                return View(request);
            }

            _requestService.Update(request);
            TempData["Message"] = "Special request updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var request = _requestService.GetById(id);
            if (request == null)
            {
                return NotFound();
            }

            ViewBag.Booking = _bookingService.GetById(request.BookingId);
            return View(request);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _requestService.Delete(id);
            TempData["Message"] = "Special request deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
