using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using websiteProject.Models;

namespace websiteProject.Controllers
{
    public class UserController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly HttpClient _httpClient;

        public UserController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            IHttpClientFactory factory)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7011/");
        }

        [HttpGet]
        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(VW_Login model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.User_Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt. Please check your email and password.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                model.User_Password,
                isPersistent: false,
                lockoutOnFailure: true
            );

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Your account is locked. Please contact the administrator.");
                return View(model);
            }

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt. Please check your email and password.");
                return View(model);
            }

            var loginRequest = new
            {
                username = model.User_Email,
                password = model.User_Password
            };

            try
            {
                var apiResponse = await _httpClient.PostAsJsonAsync("api/Auth/login", loginRequest);

                if (apiResponse.IsSuccessStatusCode)
                {
                    var apiJson = await apiResponse.Content.ReadAsStringAsync();

                    using var doc = System.Text.Json.JsonDocument.Parse(apiJson);

                    if (doc.RootElement.TryGetProperty("token", out var tokenElement))
                    {
                        var token = tokenElement.GetString();

                        if (!string.IsNullOrEmpty(token))
                        {
                            HttpContext.Session.SetString("Jwt", token);
                        }
                    }
                }
                else
                {
                    TempData["JwtError"] = "Logged into MVC successfully, but API token was not generated.";
                }
            }
            catch
            {
                TempData["JwtError"] = "Logged into MVC successfully, but an error occurred while generating the API token.";
            }

            if (await _userManager.IsInRoleAsync(user, "admin") || await _userManager.IsInRoleAsync(user, "owner"))
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(VW_User_Account model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName = model.User_Email,
                Email = model.User_Email
            };

            var result = await _userManager.CreateAsync(user, model.User_Password);

            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }

                return View(model);
            }

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> ManageRoles(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new UserRoleVM
            {
                UserID = user.Id,
                Email = user.Email
            };

            var roles = await _roleManager.Roles.ToListAsync();

            foreach (var role in roles)
            {
                model.Roles.Add(new RoleCheackboxVM
                {
                    RoleName = role.Name,
                    IsSelected = await _userManager.IsInRoleAsync(user, role.Name!)
                });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageRoles(UserRoleVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.UserID);
            if (user == null)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var role in model.Roles)
            {
                if (role.IsSelected && !userRoles.Contains(role.RoleName!))
                {
                    await _userManager.AddToRoleAsync(user, role.RoleName!);
                }
                else if (!role.IsSelected && userRoles.Contains(role.RoleName!))
                {
                    await _userManager.RemoveFromRoleAsync(user, role.RoleName!);
                }
            }

            await _signInManager.RefreshSignInAsync(user);

            return RedirectToAction(nameof(Index));
        }
    }
}