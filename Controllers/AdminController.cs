using System.Data.Common;
using Identity.Entities; // AppUser sınıfının olduğu yeri buraya eklediğinden emin ol (Models veya Entities klasörü)
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Identity.Controllers
{
    // KİLİDİ BURAYA ALDIK: Artık bu sınıftaki hiçbir metoda Admin olmayan giremez.
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IMemoryCache _memoryCache;
        private readonly UserManager<AppUser> _userManager; // Kullanıcı yönetimi için eklendi

        // Constructor (Kurucu Metot) güncellendi
        public AdminController(IMemoryCache memoryCache, UserManager<AppUser> userManager)
        {
            _memoryCache = memoryCache;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // Admin dashboard verilerini cache'den kontrol et
            if (!_memoryCache.TryGetValue("admin_dashboard_data", out var cachedData))
            {
                cachedData = new { LoadTime = DateTime.Now, Message = "Admin Dashboard Loaded" };
                _memoryCache.Set("admin_dashboard_data", cachedData, new MemoryCacheEntryOptions 
                { 
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15) 
                });
            }
            
            // Tüm kullanıcıları veritabanından çekip View'a gönderelim ki kimleri banlayacağımızı görelim
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        } 

        // KULLANICIYI BANLAMA METODU
        [HttpPost]
        public async Task<IActionResult> LockUser(string userId) // userId, Admin sayfasında her kullanıcının yanında olacak "Banla" butonundan gelecek
        {
            var user = await _userManager.FindByIdAsync(userId); // Veritabanından kullanıcıyı buluyoruz
            if (user != null) // Eğer kullanıcı varsa
            {
                // Kullanıcıyı 100 yıllığına (sınırsız) kilitliyoruz.
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
            }
            return RedirectToAction("Index");
        }

        // KULLANICININ BANINI AÇMA METODU
        [HttpPost]
        public async Task<IActionResult> UnlockUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                // Kilit süresini şu ana çekerek kilidi iptal ediyoruz
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow);
                // Yanlış giriş sayacını da sıfırlıyoruz ki hemen tekrar kilitlenmesin
                await _userManager.ResetAccessFailedCountAsync(user);
            }
            return RedirectToAction("Index");
        }
    }
}