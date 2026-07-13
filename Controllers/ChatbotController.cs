using Microsoft.AspNetCore.Mvc;
using TrainTicketReservation.Services;

namespace TrainTicketReservation.Controllers
{
    public class ChatbotController : Controller
    {
        private readonly IPredictionService _predictionService;
        private readonly IScheduleService _scheduleService;

        public ChatbotController(IPredictionService predictionService, IScheduleService scheduleService)
        {
            _predictionService = predictionService;
            _scheduleService = scheduleService;
        }

        public IActionResult Index()
        {
            ViewBag.Schedules = _scheduleService.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Ask(string message)
        {
            var response = _predictionService.Answer(message);
            return Json(new { response });
        }

        [HttpPost]
        public IActionResult AskStructured(int scheduleId, DateTime date)
        {
            var prediction = _predictionService.PredictOccupancyAndPrice(scheduleId, date);
            return Json(prediction);
        }
    }
}
