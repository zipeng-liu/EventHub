using Event.Core.Entities;
using Event.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Event.Web.Controllers
{
    [Route("api")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly IEventRepository _eventRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ApiController(
            IEventRepository eventRepository,
            ICategoryRepository categoryRepository)
        {
            _eventRepository = eventRepository;
            _categoryRepository = categoryRepository;
        }

        [HttpGet("events")]
        public async Task<IActionResult> GetEvents(int? categoryId = null, string? search = null)
        {
            IEnumerable<EventItem> events;

            if (categoryId.HasValue)
            {
                events = await _eventRepository.GetEventsByCategoryAsync(categoryId.Value);
            }
            else
            {
                events = await _eventRepository.GetAllEventsAsync();
            }

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                events = events.Where(e =>
                    e.Title.ToLower().Contains(search) ||
                    e.Description.ToLower().Contains(search) ||
                    e.Location.ToLower().Contains(search));
            }

            var result = new List<object>();
            foreach (var eventItem in events)
            {
                var availableSpots = eventItem.MaxAttendees - await _eventRepository.GetBookingsCountAsync(eventItem.Id);

                result.Add(new
                {
                    id = eventItem.Id,
                    title = eventItem.Title,
                    description = eventItem.Description,
                    startDate = eventItem.StartDate,
                    endDate = eventItem.EndDate,
                    location = eventItem.Location,
                    price = eventItem.Price,
                    maxAttendees = eventItem.MaxAttendees,
                    imageUrl = eventItem.ImageUrl,
                    categoryId = eventItem.CategoryId,
                    categoryName = eventItem.Category?.Name ?? string.Empty,
                    availableSpots = availableSpots,
                    tags = eventItem.EventTags?.Select(et => et.Tag.Name).ToList() ?? new List<string>()
                });
            }

            return Ok(result);
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();

            var result = categories.Select(c => new
            {
                id = c.Id,
                name = c.Name,
                description = c.Description
            });

            return Ok(result);
        }

        [HttpGet("events/{id}")]
        public async Task<IActionResult> GetEvent(int id)
        {
            var eventItem = await _eventRepository.GetByIdAsync(id);

            if (eventItem == null)
            {
                return NotFound();
            }

            var availableSpots = eventItem.MaxAttendees - await _eventRepository.GetBookingsCountAsync(eventItem.Id);

            var result = new
            {
                id = eventItem.Id,
                title = eventItem.Title,
                description = eventItem.Description,
                startDate = eventItem.StartDate,
                endDate = eventItem.EndDate,
                location = eventItem.Location,
                price = eventItem.Price,
                maxAttendees = eventItem.MaxAttendees,
                imageUrl = eventItem.ImageUrl,
                categoryId = eventItem.CategoryId,
                categoryName = eventItem.Category?.Name ?? string.Empty,
                availableSpots = availableSpots,
                tags = eventItem.EventTags?.Select(et => et.Tag.Name).ToList() ?? new List<string>()
            };

            return Ok(result);
        }
    }
}