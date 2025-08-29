using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OishiBite.Models;
using OishiBite.Models.AuthModels;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace OishiBite.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Users> _userManager;
        private readonly SignInManager<Users> _signInManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountController(UserManager<Users> userManager, SignInManager<Users> signInManager, IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Register
        public IActionResult Register()
        {
            var model = new RegisterViewModel
            {
                CountryList = GetCountryList()
            };

            return View(model);
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            model.CountryList = GetCountryList();

            if (string.IsNullOrEmpty(model.Country))
            {
                ModelState.AddModelError("Country", "Country cannot be empty.");
            }
            else if (model.Country != "Nepal")
            {
                ModelState.AddModelError("Country", "This service is only available in Nepal.");
            }

            if (ModelState.IsValid)
            {
                var user = new Users
                {
                    UserName = model.Username,
                    Email = model.Email,
                    FullName = model.FullName!,
                    Country = model.Country!,
                    PhoneNumber = model.MobileNumber,
                    ShippingAddress = "Default Address"
                };

                var result = await _userManager.CreateAsync(user, model.Password!);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "User");
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        private List<SelectListItem> GetCountryList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Nepal", Value = "Nepal" },
                new SelectListItem { Text = "India", Value = "India" },
                new SelectListItem { Text = "USA", Value = "USA" }
            };
        }

        // GET: Login
        public IActionResult Login() => View(new LoginViewModel());

        // POST: Login
        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var loginInput = model.Input.Username!;
                var user = await _userManager.FindByEmailAsync(loginInput)
                           ?? await _userManager.FindByNameAsync(loginInput);

                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(
                        user.UserName!,
                        model.Input.Password!,
                        model.Input.RememberMe,
                        lockoutOnFailure: false
                    );

                    if (result.Succeeded)
                    {
                        // Check the role and redirect accordingly
                        if (await _userManager.IsInRoleAsync(user, "Admin"))
                        {
                            return RedirectToAction("Index", "Admin");
                        }
                        else if (await _userManager.IsInRoleAsync(user, "Staff"))
                        {
                            return RedirectToAction("ViewOrder", "Staff");
                        }
                        else
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (ModelState.IsValid)
            {
                user.FullName = model.FullName;
                user.Email = model.Email;
                user.ShippingAddress = model.ShippingAddress;
                user.PhoneNumber = model.PhoneNumber;

                if (model.ProfilePicture != null)
                {
                    // Delete old image
                    if (!string.IsNullOrEmpty(user.ProfilePicturePath))
                    {
                        var oldPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", user.ProfilePicturePath);
                        if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                    }

                    // Save new image
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ProfilePicture.FileName);
                    var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadPath);
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ProfilePicture.CopyToAsync(stream);
                    }

                    user.ProfilePicturePath = fileName;
                }

                await _userManager.UpdateAsync(user);
                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

    }
}
