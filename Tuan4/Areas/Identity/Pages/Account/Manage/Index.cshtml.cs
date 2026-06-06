#nullable disable

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tuan3.Models;

namespace Tuan3.Areas.Identity.Pages.Account.Manage
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public IndexModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _webHostEnvironment = webHostEnvironment;
        }

        [TempData]
        public string StatusMessage { get; set; }

        public string Email { get; set; }

        public string AvatarUrl { get; set; }

        public IList<string> Roles { get; set; } = new List<string>();

        [BindProperty]
        public InputModel Input { get; set; }

        [BindProperty]
        public IFormFile? AvatarFile { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập họ tên")]
            [Display(Name = "Họ tên")]
            public string FullName { get; set; }

            [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
            [Display(Name = "Số điện thoại")]
            public string PhoneNumber { get; set; }

            [Display(Name = "Địa chỉ")]
            public string Address { get; set; }

            [Display(Name = "Tuổi")]
            public string Age { get; set; }
        }

        private async Task LoadAsync(ApplicationUser user)
        {
            Email = user.Email;
            AvatarUrl = user.AvatarUrl;
            Roles = await _userManager.GetRolesAsync(user);

            Input = new InputModel
            {
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Age = user.Age
            };
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound("Không tìm thấy người dùng.");
            }

            await LoadAsync(user);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound("Không tìm thấy người dùng.");
            }

            if (!ModelState.IsValid)
            {
                await LoadAsync(user);
                return Page();
            }

            user.FullName = Input.FullName;
            user.PhoneNumber = Input.PhoneNumber;
            user.Address = Input.Address;
            user.Age = Input.Age;

            if (AvatarFile != null && AvatarFile.Length > 0)
            {
                var saveResult = await SaveAvatarAsync(AvatarFile);

                if (!saveResult.Success)
                {
                    ModelState.AddModelError(string.Empty, saveResult.ErrorMessage);
                    await LoadAsync(user);
                    return Page();
                }

                DeleteOldAvatar(user.AvatarUrl);

                user.AvatarUrl = saveResult.FileUrl;
            }

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                await LoadAsync(user);
                return Page();
            }

            await _signInManager.RefreshSignInAsync(user);

            StatusMessage = "Cập nhật hồ sơ thành công.";

            return RedirectToPage();
        }

        private async Task<(bool Success, string FileUrl, string ErrorMessage)> SaveAvatarAsync(IFormFile avatar)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(avatar.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                return (false, null, "Chỉ cho phép tải ảnh JPG, JPEG, PNG hoặc WEBP.");
            }

            var maxSize = 2 * 1024 * 1024;

            if (avatar.Length > maxSize)
            {
                return (false, null, "Dung lượng ảnh không được vượt quá 2MB.");
            }

            var uploadFolder = Path.Combine(
                _webHostEnvironment.WebRootPath,
                "images",
                "avatars"
            );

            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var fileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await avatar.CopyToAsync(stream);
            }

            var fileUrl = "/images/avatars/" + fileName;

            return (true, fileUrl, null);
        }

        private void DeleteOldAvatar(string? oldAvatarUrl)
        {
            if (string.IsNullOrEmpty(oldAvatarUrl))
            {
                return;
            }

            if (!oldAvatarUrl.StartsWith("/images/avatars/"))
            {
                return;
            }

            var oldFilePath = Path.Combine(
                _webHostEnvironment.WebRootPath,
                oldAvatarUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
        }
    }
}