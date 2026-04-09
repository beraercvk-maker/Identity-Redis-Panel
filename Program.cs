using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Identity.Context;
using Identity.Entities;
using Entities;
using Microsoft.Extensions.DependencyInjection;
using Identity.CustomDescriber;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı Bağlantısı
// Not: SQL Server 2022+ kullanıyorsan "TrustServerCertificate=True" eklemek hata almamanı sağlar.
// 1. Veritabanı Bağlantısı
// Veritabanı bağlantısı (Yeni sınıf ismiyle: AppDbContext)
builder.Services.AddDbContext<AppDbContext>(opt => 
    opt.UseSqlServer("Server=(localdb)\\mssqllocaldb; Database=IdentityDb; Trusted_Connection=True; TrustServerCertificate=True;"));

// Identity Servisleri (Yeni sınıf ismiyle: AppDbContext)
builder.Services.AddIdentity<AppUser, AppRole>(opt => 
{
    opt.Password.RequireDigit = false;
    opt.Password.RequiredLength = 1;
    opt.Password.RequireUppercase = false;
    opt.Password.RequireLowercase = false;
    opt.Password.RequireNonAlphanumeric = false;
    
    // Lockout ayarları (AccessFailedCount için)
    opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); // 5 dakika kilitleme
    opt.Lockout.MaxFailedAccessAttempts = 5; // 5 başarısız denemeden sonra kilitle
    opt.Lockout.AllowedForNewUsers = true; // Yeni kullanıcılar için de aktif
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders().AddErrorDescriber<CustomErrorDescriber>(); // Özel hata mesajları için CustomErrorDescriber ekliyoruz


// Identity ayarlarının hemen ALTINA ekliyoruz:

builder.Services.ConfigureApplicationCookie(opt =>
{
    // Çerezin (Cookie) adı. Tarayıcıda bu isimle görünür.
    opt.Cookie.Name = "IdentityApp.Auth"; 
    
    // Güvenlik: Çereze JavaScript ile (XSS saldırıları) ulaşılamasın, sadece HTTP istekleriyle okunsun.
    opt.Cookie.HttpOnly = true; 

    // Çerezin ömrü. (Örneğin: 30 gün boyunca sistemde oturum açık kalmasını sağlar)
    opt.ExpireTimeSpan = TimeSpan.FromDays(30); 

    // SlidingExpiration: Kullanıcı siteyi aktif kullanıyorsa süreyi baştan başlatır.
    opt.SlidingExpiration = true; 

    // --- YÖNLENDİRME YOLLARI (En önemli kısım burası) ---

    // 1. Giriş yapmamış biri korumalı bir sayfaya girmeye çalışırsa buraya atar:
    opt.LoginPath = "/Account/Login"; 
    
    // 2. Çıkış yapıldığında çalışacak varsayılan yol:
    opt.LogoutPath = "/Account/Logout"; 
    
    // 3. Giriş yapmış ama YETKİSİ OLMAYAN (örn: Admin olmayan) biri girmeye çalışırsa buraya atar:
    opt.AccessDeniedPath = "/Account/AccessDenied"; 
});
builder.Services.AddControllersWithViews();
//builder.Services.AddMemoryCache(); 
// Bellek içi önbellekleme servisi ekliyoruz


// Sisteme "Dağıtık Ön Bellek (Distributed Cache) olarak Redis kullanacağım" diyoruz.
builder.Services.AddStackExchangeRedisCache(options =>
{
    // Kendi bilgisayarındaki yerel Redis sunucusunun adresi ve portu
    options.Configuration = "localhost:1453"; // Redis'in çalıştığı portu belirt (1453 gibi)
    // Redis içindeki verilerin başına karışmasın diye bu ismi ekler (Örn: IdentityApp_home_page_data)
    options.InstanceName = "IdentityApp_"; 
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();                 
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    RequestPath = "/node_modules"  ,// node_modules klasörünü statik dosya olarak sunmak için
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "node_modules"))
});

app.UseRouting();



// 3. Kimlik Doğrulama Sıralaması (SIRALAMA ÇOK ÖNEMLİ)
app.UseAuthentication(); // Kimsin?
app.UseAuthorization();  // Yetkin var mı?

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();