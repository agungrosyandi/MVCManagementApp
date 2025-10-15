using CoreBusiness.DTO.Auth;
using CoreBusiness.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Plugin.Datastore.SQL.Database;

namespace MVCApp.Controllers;

public class LoginController(
                UserManager<IdentityUser> userManager,
                SignInManager<IdentityUser> signInManager,
                AppDbContext appDbContext,
                AppIdentityDbContext appIdentityDbContext) : Controller
{
    // LOGIN -------------------------------------------------------

    [HttpGet]
    public IActionResult Index(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitLogin(LoginUserDto loginUserDto, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", loginUserDto);
        }

        using IDbContextTransaction transaction = await appIdentityDbContext.Database.BeginTransactionAsync();

        // Share the same connection

        appDbContext.Database.SetDbConnection(appIdentityDbContext.Database.GetDbConnection());

        await appDbContext.Database.UseTransactionAsync(transaction.GetDbTransaction());

        var identityUser = await userManager.FindByEmailAsync(loginUserDto.Email);

        if (identityUser is null || !await userManager.CheckPasswordAsync(identityUser, loginUserDto.Password))
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View("Index", loginUserDto);
        }

        var result = await signInManager.PasswordSignInAsync(
            identityUser,
            loginUserDto.Password,
            isPersistent: loginUserDto.RememberMe,
            lockoutOnFailure: false
        );

        if (result.Succeeded)
        {
            User? domainUser = await appDbContext.Users.FirstOrDefaultAsync(u => u.IdentityId == identityUser.Id);

            if (domainUser is not null)
            {
                TempData["UserName"] = domainUser.Name;
            }

            await transaction.CommitAsync();

            return RedirectToLocal(returnUrl);
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Account locked out.");
            return View("Index", loginUserDto);
        }

        ModelState.AddModelError(string.Empty, "Invalid login attempt.");

        return View("Index", loginUserDto);
    }

    // LOGOUT -------------------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}
