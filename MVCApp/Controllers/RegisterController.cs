using System;
using CoreBusiness.DTO.Auth;
using CoreBusiness.DTO.Users;
using CoreBusiness.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Plugin.Datastore.SQL.Database;

namespace MVCApp.Controllers;

// REGISTER -------------------------------------------------------

[AllowAnonymous]
public class RegisterController(
                UserManager<IdentityUser> userManager,
                AppDbContext appDbContext,
                AppIdentityDbContext appIdentityDbContext) : Controller
{
    // VIEW IN MVC ----------------------------------------------------

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    // POST SUBMIT IN MVC -----------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitRegister(RegisterUserDto registerUserDto)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", registerUserDto);
        }

        if (registerUserDto.Password != registerUserDto.ConfirmPassword)
        {
            ModelState.AddModelError("ConfirmPassword", "Passwords tidak sama");
            return View("Index", registerUserDto);
        }

        using IDbContextTransaction transactions = await appIdentityDbContext.Database.BeginTransactionAsync();

        appDbContext.Database.SetDbConnection(appIdentityDbContext.Database.GetDbConnection());

        await appDbContext.Database.UseTransactionAsync(transactions.GetDbTransaction());

        var identityUser = new IdentityUser
        {
            Email = registerUserDto.Email,
            UserName = registerUserDto.Name
        };

        IdentityResult IdentityResult = await userManager.CreateAsync(identityUser, registerUserDto.Password);

        if (!IdentityResult.Succeeded)
        {
            foreach (var error in IdentityResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View("Index", registerUserDto);
        }

        User user = registerUserDto.ToEntity();

        user.IdentityId = identityUser.Id;

        appDbContext.Users.Add(user);

        await appDbContext.SaveChangesAsync();
        await transactions.CommitAsync();

        TempData["RegisterSuccess"] = "Akun Registrasi Berhasil. Please log in.";

        return RedirectToAction("Index", "Login");
    }
}
