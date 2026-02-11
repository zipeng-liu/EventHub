using Event.Core.Entities;
using Event.Core.Interfaces;
using Event.Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Event.Web.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IEventRepository _eventRepository;
        private readonly UserManager<User> _userManager;

        public BookingsController(
            IBookingRepository bookingRepository,
            IEventRepository eventRepository,
            UserManager<User> userManager)
        {
            _bookingRepository = bookingRepository;
            _eventRepository = eventRepository;
            _userManager = userManager;
        }

        // GET: Bookings
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var bookings = await _bookingRepository.GetUserBookingsAsync(userId);

            var viewModels = bookings.Select(b => new BookingViewModel
            {
                Id = b.Id,
                EventId = b.EventId,
                EventTitle = b.Event.Title,
                EventStartDate = b.Event.StartDate,
                EventEndDate = b.Event.EndDate,
                EventLocation = b.Event.Location,
                BookingDate = b.BookingDate,
                NumberOfTickets = b.NumberOfTickets,
                TotalPrice = b.TotalPrice,
                IsCancelled = b.IsCancelled
            }).ToList();

            return View(viewModels);
        }

        // GET: Bookings/Create/5
        public async Task<IActionResult> Create(int id)
        {
            var eventItem = await _eventRepository.GetByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            var availableSpots = eventItem.MaxAttendees - await _eventRepository.GetBookingsCountAsync(eventItem.Id);
            if (availableSpots <= 0)
            {
                TempData["ErrorMessage"] = "This event is fully booked.";
                return RedirectToAction("Details", "Events", new { id });
            }

            var viewModel = new BookingViewModel
            {
                EventId = eventItem.Id,
                EventTitle = eventItem.Title,
                EventStartDate = eventItem.StartDate,
                EventEndDate = eventItem.EndDate,
                EventLocation = eventItem.Location,
                NumberOfTickets = 1,
                TotalPrice = eventItem.Price
            };

            ViewBag.AvailableSpots = availableSpots;
            ViewBag.EventPrice = eventItem.Price;

            return View(viewModel);
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var eventItem = await _eventRepository.GetByIdAsync(viewModel.EventId);
                if (eventItem == null)
                {
                    return NotFound();
                }

                var availableSpots = eventItem.MaxAttendees - await _eventRepository.GetBookingsCountAsync(eventItem.Id);
                if (viewModel.NumberOfTickets > availableSpots)
                {
                    ModelState.AddModelError("NumberOfTickets", $"Only {availableSpots} spots available.");
                    ViewBag.AvailableSpots = availableSpots;
                    ViewBag.EventPrice = eventItem.Price;
                    return View(viewModel);
                }

                var userId = _userManager.GetUserId(User);

                var booking = new EventBooking
                {
                    EventId = viewModel.EventId,
                    UserId = userId,
                    BookingDate = DateTime.Now,
                    NumberOfTickets = viewModel.NumberOfTickets,
                    TotalPrice = eventItem.Price * viewModel.NumberOfTickets,
                    IsCancelled = false
                };

                await _bookingRepository.AddAsync(booking);
                await _bookingRepository.SaveChangesAsync();

                TempData["SuccessMessage"] = "Booking successful!";
                return RedirectToAction(nameof(Index));
            }

            // If we got this far, something failed, redisplay form
            var eventItem2 = await _eventRepository.GetByIdAsync(viewModel.EventId);
            var availableSpots2 = eventItem2.MaxAttendees - await _eventRepository.GetBookingsCountAsync(eventItem2.Id);
            ViewBag.AvailableSpots = availableSpots2;
            ViewBag.EventPrice = eventItem2.Price;

            return View(viewModel);
        }

        // POST: Bookings/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            if (booking.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var result = await _bookingRepository.CancelBookingAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Booking cancelled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel booking.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            if (booking.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var viewModel = new BookingViewModel
            {
                Id = booking.Id,
                EventId = booking.EventId,
                EventTitle = booking.Event.Title,
                EventStartDate = booking.Event.StartDate,
                EventEndDate = booking.Event.EndDate,
                EventLocation = booking.Event.Location,
                BookingDate = booking.BookingDate,
                NumberOfTickets = booking.NumberOfTickets,
                TotalPrice = booking.TotalPrice,
                IsCancelled = booking.IsCancelled
            };

            return View(viewModel);
        }

        // GET: Bookings/Manage (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var bookings = await _bookingRepository.GetAllAsync();

            var viewModels = new List<BookingViewModel>();
            foreach (var booking in bookings)
            {
                var eventItem = await _eventRepository.GetByIdAsync(booking.EventId);
                var user = await _userManager.FindByIdAsync(booking.UserId);

                viewModels.Add(new BookingViewModel
                {
                    Id = booking.Id,
                    EventId = booking.EventId,
                    EventTitle = eventItem?.Title ?? "Unknown Event",
                    EventStartDate = eventItem?.StartDate ?? DateTime.MinValue,
                    EventEndDate = eventItem?.EndDate ?? DateTime.MinValue,
                    EventLocation = eventItem?.Location ?? "Unknown Location",
                    BookingDate = booking.BookingDate,
                    NumberOfTickets = booking.NumberOfTickets,
                    TotalPrice = booking.TotalPrice,
                    IsCancelled = booking.IsCancelled,
                    UserEmail = user?.Email ?? "Unknown User"
                });
            }

            return View(viewModels);
        }
    }
}