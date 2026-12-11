using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TokoKita.Infrastructure.Identity;
using TokoKita.Web.Models;
using TokoKita.Web.Services;

namespace TokoKita.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    private readonly UserManager<ApplicationUser> _userManager;

    private readonly JwtTokenService _tokenService;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        JwtTokenService tokenService)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _tokenService = tokenService;
    }

    // =====================================
    // LOGIN PAGE
    // =====================================

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Products");
        }

        ViewData["ReturnUrl"] = returnUrl;

        return View(new LoginRequest());
    }

    // =====================================
    // LOGIN PROCESS
    // =====================================

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginRequest request,
        string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var user = await _userManager
            .FindByEmailAsync(request.Email);

        if (user is not null)
        {
            var result = await _signInManager
                .PasswordSignInAsync(
                    user,
                    request.Password,
                    request.RememberMe,
                    lockoutOnFailure: true
                );

            if (result.Succeeded)
            {
                if (Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl!);
                }

                return RedirectToAction(
                    "Index",
                    "Products"
                );
            }
        }

        ModelState.AddModelError(
            string.Empty,
            "Login gagal. Periksa email dan password Anda."
        );

        return View(request);
    }

    // =====================================
    // LOGOUT
    // =====================================

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction(nameof(Login));
    }

    // =====================================
    // ACCESS DENIED
    // =====================================

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;

        return View();
    }

    // =====================================
    // TOKEN UNTUK FRONTEND
    // =====================================

    [HttpPost]
    [Authorize(AuthenticationSchemes = "Identity.Application")]
    [ValidateAntiForgeryToken]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Token()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user is null ||
            await _userManager.IsLockedOutAsync(user))
        {
            return Unauthorized();
        }

        return Json(
            await _tokenService.GenerateAsync(user)
        );
    }
}