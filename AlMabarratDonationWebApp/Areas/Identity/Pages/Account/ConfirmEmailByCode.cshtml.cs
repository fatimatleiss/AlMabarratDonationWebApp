using AlMabarratDonationWebApp.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using System.ComponentModel.DataAnnotations;
using System.Text;

public class ConfirmEmailByCodeModel : PageModel
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ILogger<ConfirmEmailByCodeModel> _logger;

    public ConfirmEmailByCodeModel(
        UserManager<AppUser> userManager,
        ILogger<ConfirmEmailByCodeModel> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; }

    [TempData]
    public string StatusMessage { get; set; }

    public string ReturnUrl { get; set; }

    public class InputModel
    {
        //[Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Confirmation Code")]
        public string Code { get; set; }
    }

    public void OnGet(string email, string returnUrl = null)
    {
        ReturnUrl = returnUrl;
        Input = new InputModel
        {
            Email = email
        };
    }

    public async Task<IActionResult> OnPostAsync(string returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await _userManager.FindByEmailAsync(Input.Email);
        if (user == null)
        {
            _logger.LogWarning("Confirmation attempt for non-existent email: {Email}", Input.Email);
            StatusMessage = "Error: Invalid email address.";
            return Page();
        }

        if (user.EmailConfirmed)
        {
            _logger.LogWarning("Attempt to confirm already confirmed email: {Email}", Input.Email);
            StatusMessage = "Error: This email is already confirmed.";
            return Page();
        }

        var decodedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Input.Code));
        var result = await _userManager.ConfirmEmailAsync(user, decodedCode);

        if (result.Succeeded)
        {
            _logger.LogInformation("Email confirmed successfully for user: {UserId}", user.Id);
            StatusMessage = "Thank you for confirming your email. You can now log in.";

            return RedirectToPage("/Account/Login", new { ReturnUrl = returnUrl });
        }

        _logger.LogWarning("Invalid confirmation code for user: {UserId}", user.Id);
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        StatusMessage = "Error: Invalid confirmation code. Please try again.";
        return Page();
    }
}
