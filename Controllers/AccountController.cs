using Identity.Entities;
using Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Microsoft.Extensions.Caching.Memory;

namespace Identity.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManager; 
    private readonly SignInManager<AppUser> _signInManager;
    private readonly IMemoryCache _memoryCache;
    
    public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IMemoryCache memoryCache)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _memoryCache = memoryCache;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateModel model)
    {
        // 2. DÜZELTME: Başına ünlem (!) eklendi. "Eğer formda HATA VARSA View'a dön" demektir.
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new AppUser
        {
            UserName = model.Username,
            Email = model.Email,
            ImagePath = string.Empty,
            Gender = model.Gender
        };

        var identityResult = await _userManager.CreateAsync(user, model.Password);
        if (identityResult.Succeeded)
        {
            // Kayıt başarılı olunca giriş yapması için Login'e yönlendiriyoruz
            return RedirectToAction("Login");
        }

        foreach (var error in identityResult.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(UserLoginModel model)
    {
        
        if (ModelState.IsValid)
        {
            var signInresult = await _signInManager.PasswordSignInAsync(model.Username, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (signInresult.Succeeded) //giriş başarılıysa anasayfaya yönlendir
            {
                
                    var user = await _userManager.FindByNameAsync(model.Username);
                    var roles = await _userManager.GetRolesAsync(user);
                    
                    // Kullanıcı bilgilerini cache'e kaydet (10 dakika geçerlilik)
                    _memoryCache.Set($"user_{user.Id}", user, new MemoryCacheEntryOptions 
                    { 
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) 
                    });
                    
                    if (roles.Contains("Admin")) // Kullanıcı bulunduysa rol kontrolü yap
                    { 
                        return RedirectToAction("Index", "Admin");
                    }
                    else {
                        return RedirectToAction("Index", "Home");
                    }

                    



            }
            else if (signInresult.IsLockedOut) //lockedout hesabın kilitlenip kilitlenmediğini kontrol eder
            {
                ModelState.AddModelError(string.Empty, "Hesabınız geçici olarak kilitlenmiştir. Lütfen daha sonra tekrar deneyiniz.");
            }
            else if (signInresult.IsNotAllowed) //notallowed hesabın giriş yapmaya uygun olup olmadığını kontrol eder (örneğin email onayı yapılmamışsa)
            {
                ModelState.AddModelError(string.Empty, "Bu hesap için giriş izni verilmemiştir.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre yanlış.");
            }
        }

      

       
      
       
        return View(model);
    }
      public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        } 



}