#nullable disable

using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Tuan3.Models;

namespace Tuan3.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nh?p email")]
            [EmailAddress(ErrorMessage = "Email không h?p l?")]
            [Display(Name = "Email")]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);

            if (user == null)
            {
                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            var callbackUrl = Url.Page(
                "/Account/ResetPassword",
                pageHandler: null,
                values: new
                {
                    area = "Identity",
                    code = code,
                    email = Input.Email
                },
                protocol: Request.Scheme);

            await _emailSender.SendEmailAsync(
                Input.Email,
                "??t l?i m?t kh?u TechStore",
                $"Vui lòng ??t l?i m?t kh?u b?ng cách <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>b?m vào ?ây</a>.");

            /*
               Dòng này giúp b?n test trên máy local.
               Sau này làm g?i email th?t thì có th? xóa dòng TempData này.
            */
            TempData["ResetLink"] = callbackUrl;

            return RedirectToPage("./ForgotPasswordConfirmation");
        }
    }
}