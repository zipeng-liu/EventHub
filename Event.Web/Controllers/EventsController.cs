using Event.Core.Entities;
using Event.Core.Interfaces;
using Event.Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Event.Web.Controllers
{
    public class EventsController : Controller
    {
        private readonly IEventRepository _eventRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ITagRepository _tagRepository;

        public EventsController(
            IEventRepository eventRepository,
            ICategoryRepository categoryRepository,
            ITagRepository tagRepository)
        {
            _eventRepository = eventRepository;
            _categoryRepository = categoryRepository;
            _tagRepository = tagRepository;
        }

        // GET: Events
        public async Task<IActionResult> Index(int? categoryId)
        {
            IEnumerable<EventItem> events;

            if (categoryId.HasValue)
            {
                events = await _eventRepository.GetEventsByCategoryAsync(categoryId.Value);
                ViewBag.CategoryName = (await _categoryRepository.GetByIdAsync(categoryId.Value))?.Name;
            }
            else
            {
                // Change this line to use the new method
                events = await _eventRepository.GetAllEventsAsync();
                ViewBag.CategoryName = "All Events";
            }

            var viewModels = new List<EventViewModel>();

            foreach (var eventItem in events)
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

            // Pass categories to view for filtering
            ViewBag.Categories = await _categoryRepository.GetAllAsync();

            return View(viewModels);
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var eventItem = await _eventRepository.GetByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            var availableSpots = eventItem.MaxAttendees - await _eventRepository.GetBookingsCountAsync(eventItem.Id);

            var viewModel = new EventViewModel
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
            };

            return View(viewModel);
        }

        // GET: Events/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _categoryRepository.GetAllAsync(), "Id", "Name");
            ViewBag.Tags = new SelectList(await _tagRepository.GetAllAsync(), "Id", "Name");

            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(EventViewModel viewModel, int[] selectedTags)
        {
            if (ModelState.IsValid)
            {
                // If no image URL is provided, use a default
                if (string.IsNullOrEmpty(viewModel.ImageUrl))
                {
                    viewModel.ImageUrl = "https://via.placeholder.com/800x400?text=Event+Image";
                }

                // Map ViewModel to Entity
                var eventItem = new EventItem
                {
                    Title = viewModel.Title,
                    Description = viewModel.Description,
                    StartDate = viewModel.StartDate,
                    EndDate = viewModel.EndDate,
                    Location = viewModel.Location,
                    Price = viewModel.Price,
                    MaxAttendees = viewModel.MaxAttendees,
                    ImageUrl = viewModel.ImageUrl,
                    CategoryId = viewModel.CategoryId
                };

                // Add event to repository
                await _eventRepository.AddAsync(eventItem);
                await _eventRepository.SaveChangesAsync();

                // Add tags to event
                if (selectedTags != null && selectedTags.Length > 0)
                {
                    foreach (var tagId in selectedTags)
                    {
                        var eventTag = new EventTag
                        {
                            EventId = eventItem.Id,
                            TagId = tagId
                        };

                        // Note: In a real application, we would have a dedicated repository for EventTags
                        // For simplicity, we're directly accessing the DbContext here
                        // await _eventTagRepository.AddAsync(eventTag);
                    }

                    await _eventRepository.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            // If we got this far, something failed, redisplay form
            ViewBag.Categories = new SelectList(await _categoryRepository.GetAllAsync(), "Id", "Name", viewModel.CategoryId);
            ViewBag.Tags = new SelectList(await _tagRepository.GetAllAsync(), "Id", "Name");

            return View(viewModel);
        }

        // GET: Events/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var eventItem = await _eventRepository.GetByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            var viewModel = new EventViewModel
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
                Tags = eventItem.EventTags?.Select(et => et.Tag.Name).ToList() ?? new List<string>()
            };

            ViewBag.Categories = new SelectList(await _categoryRepository.GetAllAsync(), "Id", "Name", eventItem.CategoryId);

            // Get all tags and mark which ones are selected for this event
            var allTags = await _tagRepository.GetAllAsync();
            var selectedTagIds = eventItem.EventTags?.Select(et => et.TagId).ToList() ?? new List<int>();

            ViewBag.Tags = allTags.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.Name,
                Selected = selectedTagIds.Contains(t.Id)
            });

            return View(viewModel);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, EventViewModel viewModel, int[] selectedTags)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var eventItem = await _eventRepository.GetByIdAsync(id);
                    if (eventItem == null)
                    {
                        return NotFound();
                    }

                    // If no image URL is provided, keep the existing one
                    if (string.IsNullOrEmpty(viewModel.ImageUrl))
                    {
                        viewModel.ImageUrl = eventItem.ImageUrl;
                    }

                    // Update event properties
                    eventItem.Title = viewModel.Title;
                    eventItem.Description = viewModel.Description;
                    eventItem.StartDate = viewModel.StartDate;
                    eventItem.EndDate = viewModel.EndDate;
                    eventItem.Location = viewModel.Location;
                    eventItem.Price = viewModel.Price;
                    eventItem.MaxAttendees = viewModel.MaxAttendees;
                    eventItem.ImageUrl = viewModel.ImageUrl;
                    eventItem.CategoryId = viewModel.CategoryId;

                    // Update event in repository
                    _eventRepository.Update(eventItem);
                    await _eventRepository.SaveChangesAsync();

                    // Update tags
                    // Note: In a real application, we would have a dedicated repository for managing EventTags
                    // For simplicity, we're assuming direct access to the DbContext here
                    // Remove all existing tags for this event
                    // _context.EventTags.RemoveRange(_context.EventTags.Where(et => et.EventId == id));

                    // Add selected tags
                    // if (selectedTags != null && selectedTags.Length > 0)
                    // {
                    //     foreach (var tagId in selectedTags)
                    //     {
                    //         _context.EventTags.Add(new EventTag { EventId = id, TagId = tagId });
                    //     }
                    // }
                    // await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    // Log the error
                    ModelState.AddModelError("", "An error occurred while saving the event. Please try again.");
                }
            }

            // If we got this far, something failed, redisplay form
            ViewBag.Categories = new SelectList(await _categoryRepository.GetAllAsync(), "Id", "Name", viewModel.CategoryId);
            var allTags = await _tagRepository.GetAllAsync();
            ViewBag.Tags = allTags.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.Name,
                Selected = selectedTags?.Contains(t.Id) ?? false
            });

            return View(viewModel);
        }

        // GET: Events/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var eventItem = await _eventRepository.GetByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            var viewModel = new EventViewModel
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
                CategoryName = eventItem.Category?.Name ?? string.Empty
            };

            return View(viewModel);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventItem = await _eventRepository.GetByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            // Note: In a real application, we should check if there are any bookings for this event
            // and handle them accordingly (e.g., cancel them, prevent deletion, etc.)

            await _eventRepository.RemoveAsync(id);
            await _eventRepository.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Events/Category/5
        public async Task<IActionResult> Category(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var events = await _eventRepository.GetEventsByCategoryAsync(id);
            var viewModels = new List<EventViewModel>();

            foreach (var eventItem in events)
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
                    CategoryName = category.Name,
                    AvailableSpots = availableSpots,
                    Tags = eventItem.EventTags?.Select(et => et.Tag.Name).ToList() ?? new List<string>()
                });
            }

            ViewBag.CategoryName = category.Name;
            ViewBag.Categories = await _categoryRepository.GetAllAsync();

            return View("Index", viewModels);
        }

        // This action will be called via AJAX to load filtered events
        public async Task<IActionResult> GetFilteredEvents(int? categoryId)
        {
            IEnumerable<EventItem> events;

            if (categoryId.HasValue)
            {
                events = await _eventRepository.GetEventsByCategoryAsync(categoryId.Value);
                ViewBag.CategoryName = (await _categoryRepository.GetByIdAsync(categoryId.Value))?.Name;
                ViewBag.SelectedCategoryId = categoryId;
            }
            else
            {
                events = await _eventRepository.GetAllEventsAsync();
                ViewBag.CategoryName = "All Events";
                ViewBag.SelectedCategoryId = null;
            }

            var viewModels = new List<EventViewModel>();

            foreach (var eventItem in events)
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

            // Only return the partial view for AJAX requests
            return PartialView("_EventList", viewModels);
        }

        // GET: Events/SPA
        public IActionResult SPA()
        {
            return View();
        }
    }
}