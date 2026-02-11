using Event.Core.Interfaces;
using Event.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Event.Web.ViewComponents
{
    public class UpcomingEventsViewComponent : ViewComponent
    {
        private readonly IEventRepository _eventRepository;

        public UpcomingEventsViewComponent(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 3)
        {
            var events = await _eventRepository.GetUpcomingEventsAsync();
            var upcomingEvents = events.Take(count).ToList();

            var viewModels = new List<EventViewModel>();
            foreach (var eventItem in upcomingEvents)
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
                    AvailableSpots = availableSpots
                });
            }

            return View(viewModels);
        }
    }
}