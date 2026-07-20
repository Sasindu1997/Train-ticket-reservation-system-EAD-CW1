using Microsoft.AspNetCore.Mvc;
using TrainTicketReservation.Models;
using TrainTicketReservation.Services;

namespace TrainTicketReservation.Controllers
{
    public class SchedulesController : Controller
    {
        private readonly IScheduleService _scheduleService;

        public SchedulesController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        public IActionResult Index()
        {
            var schedules = _scheduleService.GetAll();
            return View(schedules);
        }

        public IActionResult Details(int id)
        {
            var schedule = _scheduleService.GetById(id);
            if (schedule == null)
            {
                return NotFound();
            }
            return View(schedule);
        }

        public IActionResult Create()
        {
            return View(new TrainSchedule());
        }

        [HttpPost]
        public IActionResult Create(TrainSchedule schedule)
        {
            if (!ModelState.IsValid)
            {
                return View(schedule);
            }

            _scheduleService.Add(schedule);
            TempData["Message"] = "Schedule created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var schedule = _scheduleService.GetById(id);
            if (schedule == null)
            {
                return NotFound();
            }
            return View(schedule);
        }

        [HttpPost]
        public IActionResult Edit(TrainSchedule schedule)
        {
            if (!ModelState.IsValid)
            {
                return View(schedule);
            }

            try
            {
                _scheduleService.Update(schedule);
                TempData["Message"] = "Schedule updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return View(schedule);
            }
        }

        public IActionResult Delete(int id)
        {
            var schedule = _scheduleService.GetById(id);
            if (schedule == null)
            {
                return NotFound();
            }
            return View(schedule);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var success = _scheduleService.Delete(id);
            if (!success)
            {
                TempData["Message"] = "Cannot delete schedule with existing bookings.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Message"] = "Schedule deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
