using Event.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Event.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();
            var userViewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new UserViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    Gender = user.Gender,
                    City = user.City,
                    PostalCode = user.PostalCode,
                    Roles = string.Join(", ", roles)
                });
            }

            return View(userViewModels);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Get all roles
            var roles = _roleManager.Roles.ToList();
            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new UserRolesViewModel
            {
                UserId = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Roles = roles.Select(r => new RoleViewModel
                {
                    RoleId = r.Id,
                    RoleName = r.Name,
                    IsSelected = userRoles.Contains(r.Name)
                }).ToList()
            };

            return View(model);
        }

        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UserRolesViewModel model)
        {
            if (id != model.UserId)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Get user's current roles
            var userRoles = await _userManager.GetRolesAsync(user);

            // Selected role ids from the form
            var selectedRoles = model.Roles.Where(r => r.IsSelected).Select(r => r.RoleName).ToList();

            // Roles to add (selected roles that user doesn't already have)
            var rolesToAdd = selectedRoles.Except(userRoles);

            // Roles to remove (current roles that weren't selected)
            var rolesToRemove = userRoles.Except(selectedRoles);

            // Add new roles
            foreach (var role in rolesToAdd)
            {
                if (role == "Admin" && userRoles.Contains("Admin") && await IsLastAdmin(user))
                {
                    TempData["ErrorMessage"] = "Cannot remove the last admin user!";
                    return RedirectToAction(nameof(Edit), new { id });
                }

                await _userManager.AddToRoleAsync(user, role);
            }

            // Remove deselected roles
            foreach (var role in rolesToRemove)
            {
                if (role == "Admin" && await IsLastAdmin(user))
                {
                    TempData["ErrorMessage"] = "Cannot remove the last admin user!";
                    return RedirectToAction(nameof(Edit), new { id });
                }

                await _userManager.RemoveFromRoleAsync(user, role);
            }

            TempData["SuccessMessage"] = "User roles updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Helper method to check if this is the last admin
        private async Task<bool> IsLastAdmin(User user)
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            return admins.Count == 1 && admins.First().Id == user.Id;
        }
    }

    // View Models for user management
    public class UserViewModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Roles { get; set; }
    }

    public class UserRolesViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public List<RoleViewModel> Roles { get; set; }
    }

    public class RoleViewModel
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }
}