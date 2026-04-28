using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

public class EventController : Controller
{
    private static List<EventModel> events = new List<EventModel>();
    public IActionResult EventList()
    {
        return View(events);
    }

    public IActionResult AddEvent()
    {
        EventModel eventModel = new EventModel();
        return View(eventModel);
    }

    [HttpPost]
    public IActionResult AddEvent(EventModel eventModel)
    {
        if (!ModelState.IsValid)
            return View("AddEvent", eventModel);
        eventModel.Id = events.Count + 1;
        events.Add(eventModel);
        return RedirectToAction("EventList");
    }

    public IActionResult EditEvent(int id)
    {
        EventModel eventModel = events[id-1];
        return View(eventModel);
    }

    [HttpPost]
    public IActionResult EditEvent(EventModel eventModel)
    {
        if (!ModelState.IsValid)
            return View("EditEvent", eventModel);
        events[eventModel.Id-1] = eventModel;
        return RedirectToAction("EventList");
    }

    public IActionResult DeleteEvent(int id)
    {
        events.RemoveAt(id);
        return RedirectToAction("EventList");
    }
}