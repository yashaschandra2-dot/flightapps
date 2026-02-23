using Flight.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Flight.Controllers
{
    public class FlightController : Controller
    {
        private readonly FlightContext context;

        // Pre-defined city list for dropdowns
        private static readonly List<string> Cities = new()
        {
            "Chicago",
            "New York",
            "Dubai",
            "London",
            "Hong Kong",
            "San Francisco",
            "Los Angeles",
            "Dallas"
        };

        public FlightController(FlightContext ctx)
        {
            context = ctx;
        }

        private void LoadCityLists(string? from = null, string? to = null)
        {
            ViewBag.FromList = new SelectList(Cities, from);
            ViewBag.ToList = new SelectList(Cities, to);
        }

        // LIST
        public IActionResult Index()
        {
            var flights = context.Flights.OrderBy(f => f.Date).ToList();
            return View(flights);
        }

        // ADD - GET
        [HttpGet]
        public IActionResult Add()
        {
            LoadCityLists();
            return View("AddEdit", new Flight.Models.Flight());
        }

        // ADD - POST
        [HttpPost]
        public IActionResult Add(Flight.Models.Flight flight)
        {
            if (!ModelState.IsValid)
            {
                LoadCityLists(flight.From, flight.To);
                return View("AddEdit", flight);
            }

            // prevent duplicates by primary key
            var existing = context.Flights.Find(flight.FlightNumber);
            if (existing != null)
            {
                ModelState.AddModelError(nameof(flight.FlightNumber), "Flight Number already exists.");
                LoadCityLists(flight.From, flight.To);
                return View("AddEdit", flight);
            }

            context.Flights.Add(flight);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        // EDIT - GET (slug is optional and just for URL)
        [HttpGet]
        public IActionResult Edit(string id, string? slug)
        {
            var flight = context.Flights.Find(id);
            if (flight == null) return NotFound();

            LoadCityLists(flight.From, flight.To);
            return View("AddEdit", flight);
        }

        // EDIT - POST (FlightNumber must NOT change)
        [HttpPost]
        public IActionResult Edit(Flight.Models.Flight flight)
        {
            var existing = context.Flights.Find(flight.FlightNumber);
            if (existing == null) return NotFound();

            if (!ModelState.IsValid)
            {
                LoadCityLists(flight.From, flight.To);
                return View("AddEdit", flight);
            }

            existing.From = flight.From;
            existing.To = flight.To;
            existing.Date = flight.Date;
            existing.Price = flight.Price;

            context.SaveChanges();
            return RedirectToAction("Index");
        }

        // DELETE CONFIRM - GET
        [HttpGet]
        public IActionResult Delete(string id, string? slug)
        {
            var flight = context.Flights.Find(id);
            if (flight == null) return NotFound();

            return View(flight);
        }

        // DELETE - POST
        [HttpPost]
        public IActionResult DeleteConfirmed(string id)
        {
            var flight = context.Flights.Find(id);
            if (flight == null) return NotFound();

            context.Flights.Remove(flight);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}