using EventPlanningCompany.Models;
using EventPlanningCompany.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanningCompany.Controllers
{
    public class EventController : Controller
    {
        private readonly EventService service;

        public EventController()
        {
            service = new EventService();
        }

        public IActionResult GetEventList()
        {
            var events = service.ViewAllEvents();
            return View(events);
        }

        [HttpGet]
        public IActionResult CreateEvent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateEvent(Event events)
        {
            if (ModelState.IsValid)
            {
                service.CreateEvent(events);
                return RedirectToAction("GetEventList");
            }
            return View(events);
        }

        [HttpGet]
        public IActionResult EditEvent(int id)
        {
            var events = service.ViewEventById(id);
            if (events == null)
            {
                return NotFound();
            }
            return View(events);
        }

        [HttpPost]
        public IActionResult Edit(Event events)
        {
            if (ModelState.IsValid)
            {
                service.UpdateEvent(events);
                return RedirectToAction("GetEventList");
            }
            return View("EditEvent", events);
        }
    }
}
