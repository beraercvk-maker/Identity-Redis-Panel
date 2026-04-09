using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Identity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

// YENİ EKLENEN KÜTÜPHANELER
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json; 

namespace Identity.Controllers;

// Redis'e nesne atıp çekerken düzgün çalışması için ufak bir model oluşturduk
public class HomeCacheData 
{
    public DateTime LoadTime { get; set; }
    public string PageName { get; set; }
}

public class HomeController : Controller
{
    // IMemoryCache GİTTİ, IDistributedCache GELDİ!
    private readonly IDistributedCache _distributedCache;

    public HomeController(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }
    
    // Asenkron işlemlere geçtiğimiz için async Task yapıyoruz
    public async Task<IActionResult> Index()
    {
        HomeCacheData cachedData;

        // 1. Redis'te "home_page_data" adında bir veri var mı diye soruyoruz
        string cachedString = await _distributedCache.GetStringAsync("home_page_data");

        if (!string.IsNullOrEmpty(cachedString))
        {
            // 2. Eğer veri varsa, gelen JSON metnini tekrar bizim nesnemize çeviriyoruz (Deserialize)
            cachedData = JsonSerializer.Deserialize<HomeCacheData>(cachedString);
        }
        else
        {
            // 3. Eğer Redis'te yoksa yeni verimizi oluşturuyoruz
            cachedData = new HomeCacheData { LoadTime = DateTime.Now, PageName = "Home" };
            
            // 4. Bu nesneyi Redis'e gönderebilmek için metne (JSON) çeviriyoruz (Serialize)
            string serializedData = JsonSerializer.Serialize(cachedData);

            // 5. 20 dakikalık ömür ayarını yapıyoruz
            var cacheOptions = new DistributedCacheEntryOptions 
            { 
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(20) 
            };
            
            // 6. JSON verisini ayarlarla birlikte Redis'e kaydediyoruz
            await _distributedCache.SetStringAsync("home_page_data", serializedData, cacheOptions);
        }
        
       return View(cachedData);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}