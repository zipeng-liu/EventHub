using Event.Core.Interfaces;
using Event.Core.ViewModels;
using Event.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Event.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IEventRepository _eventRepository;
        private readonly ICategoryRepository _categoryRepository;

        public HomeController(
            ILogger<HomeController> logger,
            IEventRepository eventRepository,
            ICategoryRepository categoryRepository)
        {
            _logger = logger;
            _eventRepository = eventRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            // Change this line to use the new method
            var allEvents = await _eventRepository.GetAllEventsAsync();
            var featuredEvents = allEvents.Take(6).ToList();

            var viewModels = new List<EventViewModel>();
            foreach (var eventItem in featuredEvents)
            {
                var availableSpots = eventItem.MaxAttendees - await _eventRepository.GetBookingsCountAsync(eventItem.Id);

                viewModels.Add(new EventViewModel
                {
                    Id = eventItem.Id,
                    Title = eventItem.Title,
                    Description = eventItem.Description,
                    StartDate = eventItem.StartDate,
                    EndDate = eventItem.EndDate,
                    Location = eventItem.Location,
                    Price = eventItem.Price,
                    MaxAttendees = eventItem.MaxAttendees,
                    ImageUrl = eventItem.ImageUrl,
                    CategoryId = eventItem.CategoryId,
                    CategoryName = eventItem.Category?.Name ?? string.Empty,
                    AvailableSpots = availableSpots,
                    Tags = eventItem.EventTags?.Select(et => et.Tag.Name).ToList() ?? new List<string>()
                });
            }

            var categories = await _categoryRepository.GetAllAsync();

            ViewBag.Categories = categories;
            return View(viewModels);
        }

        // Other methods remain unchanged
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult CustomError()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}