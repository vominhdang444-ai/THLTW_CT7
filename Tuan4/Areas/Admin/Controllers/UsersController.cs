using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tuan3.Areas.Admin.Models;
using Tuan3.Models;

namespace Tuan3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: /Admin/Users
        public async Task<IActionResult> Index(string? searchString)
        {
            var usersQuery = _userManager.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                usersQuery = usersQuery.Where(u =>
                    u.Email!.Contains(searchString) ||
                    u.FullName!.Contains(searchString));
            }

            var users = await usersQuery
                .OrderBy(u => u.Email)
                .ToListAsync();

            var model = new List<UserListViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Add(new UserListViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    Address = user.Address,
                    Age = user.Age,
                    EmailConfirmed = user.EmailConfirmed,
                    Roles = roles.Any() ? string.Join(", ", roles) : "Chưa có role",
                    IsLocked = user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.UtcNow
                });
            }

            ViewBag.SearchString = searchString;

            return View(model);
        }

        // GET: /Admin/Users/Edit/id
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var allRoles = await _roleManager.Roles
                .Select(r => r.Name!)
                .ToListAsync();

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Address = user.Address,
                Age = user.Age,
                EmailConfirmed = user.EmailConfirmed,
                SelectedRoles = userRoles.ToList(),
                AllRoles = allRoles
            };

            return View(model);
        }

        // POST: /Admin/Users/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);

            if (user.Id == currentUserId && !model.SelectedRoles.Contains("Admin"))
            {
                ModelState.AddModelError("", "Bạn không thể tự xóa quyền Admin của chính mình.");
            }

            if (!ModelState.IsValid)
            {
                model.AllRoles = await _roleManager.Roles
                    .Select(r => r.Name!)
                    .ToListAsync();

                return View(model);
            }

            user.FullName = model.FullName;
            user.Address = model.Address;
            user.Age = model.Age;
            user.EmailConfirmed = model.EmailConfirmed;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                model.AllRoles = await _roleManager.Roles
                    .Select(r => r.Name!)
                    .ToListAsync();

                return View(model);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (!removeResult.Succeeded)
            {
                foreach (var error in removeResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                model.AllRoles = await _roleManager.Roles
                    .Select(r => r.Name!)
                    .ToListAsync();

                return View(model);
            }

            if (model.SelectedRoles != null && model.SelectedRoles.Any())
            {
                var addResult = await _userManager.AddToRolesAsync(user, model.SelectedRoles);

                if (!addResult.Succeeded)
                {
                    foreach (var error in addResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }

                    model.AllRoles = await _roleManager.Roles
                        .Select(r => r.Name!)
                        .ToListAsync();

                    return View(model);
                }
            }

            TempData["Success"] = "Cập nhật người dùng thành công.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Users/ConfirmEmail
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmEmail(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Đã xác nhận email cho người dùng.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Users/Lock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Lock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);

            if (user.Id == currentUserId)
            {
                TempData["Error"] = "Bạn không thể khóa chính tài khoản của mình.";
                return RedirectToAction(nameof(Index));
            }

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));

            TempData["Success"] = "Đã khóa tài khoản người dùng.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Users/Unlock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            await _userManager.SetLockoutEndDateAsync(user, null);

            TempData["Success"] = "Đã mở khóa tài khoản người dùng.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Users/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);

            if (user.Id == currentUserId)
            {
                TempData["Error"] = "Bạn không thể xóa chính tài khoản của mình.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "Đã xóa người dùng.";
            }
            else
            {
                TempData["Error"] = "Không thể xóa người dùng này. Có thể tài khoản đang có dữ liệu liên quan.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}