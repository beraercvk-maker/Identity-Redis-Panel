using Entities;
using Identity.Entities; 
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

// --- YENİ EKLENEN KÜTÜPHANELER ---
using Microsoft.Extensions.Caching.Distributed; 
using System.Text.Json; 

namespace Identity.Controllers;

// KİLİT BURADA: Sadece Adminler rol ekleyip görebilir!
[Authorize(Roles = "Admin")]
public class RoleController : Controller
{
    private readonly RoleManager<AppRole> _roleManager;
    private readonly IDistributedCache _distributedCache; // IMemoryCache yerine Redis arayüzü geldi!

    public RoleController(RoleManager<AppRole> roleManager, IDistributedCache distributedCache)
    {
        _roleManager = roleManager;
        _distributedCache = distributedCache;
    }

    // 1. Rolleri Listeleme Sayfası (Redis asenkron çalıştığı için metodu async Task yaptık)
    public async Task<IActionResult> Index()
    {
        List<AppRole> roles;
        string cacheKey = "all_roles";

        // Redis'ten "all_roles" verisini metin (JSON) olarak okumaya çalış
        string cachedRoles = await _distributedCache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedRoles))
        {
            // Veri varsa, JSON metnini List<AppRole> nesnesine çevir (Deserialize)
            roles = JsonSerializer.Deserialize<List<AppRole>>(cachedRoles);
        }
        else
        {
            // Veri Redis'te yoksa (veya süresi dolduysa) veritabanından çek
            roles = _roleManager.Roles.ToList();

            // Veritabanından gelen listeyi Redis'e kaydedebilmek için JSON metnine çevir (Serialize)
            string serializedRoles = JsonSerializer.Serialize(roles);

            // 5 dakikalık ömür biç
            var options = new DistributedCacheEntryOptions 
            { 
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) 
            };
            
            // JSON verisini Redis'e kaydet
            await _distributedCache.SetStringAsync(cacheKey, serializedRoles, options);
        }
        
        return View(roles);
    }

    // 2. Yeni Rol Ekleme Sayfası (GET)
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // 3. Yeni Rol Ekleme İşlemi (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name) 
    {
        if (string.IsNullOrEmpty(name))
        {
            ModelState.AddModelError("", "Rol adı boş olamaz.");
            return View((object)name);
        }

        var roleExists = await _roleManager.RoleExistsAsync(name);
        if (roleExists)
        {
            ModelState.AddModelError("", "Bu rol zaten mevcut.");
            return View((object)name);
        }

        var result = await _roleManager.CreateAsync(new AppRole { Name = name });

        if (result.Succeeded)
        {
            // KİLİT NOKTA: Yeni rol eklenince Redis'teki "bayat" listeyi siliyoruz!
            // Böylece bir sonraki Index sayfasına girişte güncel liste veritabanından çekilip tekrar Redis'e yazılacak.
            await _distributedCache.RemoveAsync("all_roles");
            
            return RedirectToAction("Index");
        }

        foreach (var error in result.Errors) 
        {
            ModelState.AddModelError("", error.Description);
        }

        return View((object)name);
    }
}