using Event.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Event.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RolesController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<RolesController> _logger;

        public RolesController(
            RoleManager<IdentityRole> roleManager,
            UserManager<User> userManager,
            ILogger<RolesController> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Roles
        public IActionResult Index()
        {
            var roles = _roleManager.Roles;
            return View(roles);
        }

        // GET: Roles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Roles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                ModelState.AddModelError("", "Role name cannot be empty");
                return View();
            }

            var roleExists = await _roleManager.RoleExistsAsync(name);
            if (!roleExists)
            {
                var result = await _roleManager.CreateAsync(new IdentityRole(name));
                if (result.Succeeded)
                {
                    _logger.LogInformation("Created new role: {RoleName}", name);
                    TempData["SuccessMessage"] = "Role created successfully!";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            else
            {
                ModelState.AddModelError("", "Role already exists!");
            }

            return View();
        }

        // GET: Roles/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }

            ViewBag.RoleId = role.Id;
            ViewBag.RoleName = role.Name;

            return View();
        }

        // POST: Roles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string name)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(name))
            {
                ModelState.AddModelError("", "Role name cannot be empty");
                ViewBag.RoleId = role.Id;
                ViewBag.RoleName = role.Name;
                return View();
            }

            if (role.Name == "Admin" || role.Name == "User")
            {
                ModelState.AddModelError("", "Cannot modify default roles");
                ViewBag.RoleId = role.Id;
                ViewBag.RoleName = role.Name;
                return View();
            }

            role.Name = name;
            var result = await _roleManager.UpdateAsync(role);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Role updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            ViewBag.RoleId = role.Id;
            ViewBag.RoleName = role.Name;

            return View();
        }

        // GET: Roles/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }

            return View(role);
        }

        // POST: Roles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }

            // Check if this is a built-in role
            if (role.Name == "Admin" || role.Name == "User")
            {
                TempData["ErrorMessage"] = "Cannot delete built-in roles!";
                return RedirectToAction(nameof(Index));
            }

            var result = await _roleManager.DeleteAsync(role);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Role deleted successfully!";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                TempData["ErrorMessage"] = error.Description;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Roles/ManageUsers/5
        public async Task<IActionResult> ManageUsers(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }

            var usersInRole = new List<User>();
            var usersNotInRole = new List<User>();

            foreach (var user in _userManager.Users)
            {
                if (await _userManager.IsInRoleAsync(user, role.Name))
                {
                    usersInRole.Add(user);
                }
                else
                {
                    usersNotInRole.Add(user);
                }
            }

            ViewBag.Role = role;
            ViewBag.UsersInRole = usersInRole;
            ViewBag.UsersNotInRole = usersNotInRole;

            return View();
        }

        // POST: Roles/AddUserToRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUserToRole(string userId, string roleId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var role = await _roleManager.FindByIdAsync(roleId);

            if (user == null || role == null)
            {
                return NotFound();
            }

            var result = await _userManager.AddToRoleAsync(user, role.Name);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"User {user.Email} added to role {role.Name}!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to add user to role!";
            }

            return RedirectToAction(nameof(ManageUsers), new { id = roleId });
        }

        // POST: Roles/RemoveUserFromRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveUserFromRole(string userId, string roleId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var role = await _roleManager.FindByIdAsync(roleId);

            if (user == null || role == null)
            {
                return NotFound();
            }

            // Prevent removing the last admin
            if (role.Name == "Admin")
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count == 1 && admins.First().Id == userId)
                {
                    TempData["ErrorMessage"] = "Cannot remove the last admin!";
                    return RedirectToAction(nameof(ManageUsers), new { id = roleId });
                }
            }

            var result = await _userManager.RemoveFromRoleAsync(user, role.Name);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"User {user.Email} removed from role {role.Name}!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to remove user from role!";
            }

            return RedirectToAction(nameof(ManageUsers), new { id = roleId });
        }
    }
}