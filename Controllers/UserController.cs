using Entities;
using Identity.Context;
using Identity.Entities;
using Identity.Models; 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Identity.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly AppDbContext _context;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // --- KULLANICI LİSTESİ (INDEX) ---
        public async Task<IActionResult> Index()
        {
            int dislanacakRolId = 3; // Listede görmek istemediğin Rolün ID'si

            var users = await _context.Users
                .Where(user => !_context.UserRoles.Any(ur => ur.UserId == user.Id && ur.RoleId == dislanacakRolId))
                .ToListAsync();

            var userList = new List<UserListModel>(); // Senin modelinin adı UserListModel

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                
                userList.Add(new UserListModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = roles
                });
            }

            return View(userList);
        }

        // --- YENİ KULLANICI EKLEME (GET) ---
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // --- YENİ KULLANICI EKLEME (POST) --- 
        // (Yanlışlıkla silinen kısmı geri getirdim)
        [HttpPost]
        public async Task<IActionResult> Create(UserCreateModel model)
        {
            if (ModelState.IsValid)
            {
                AppUser newUser = new AppUser
                {
                    UserName = model.Username,
                    Email = model.Email,
                    Gender = model.Gender,
                    ImagePath = "default-profile.png"
                };

                var result = await _userManager.CreateAsync(newUser, model.Password);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }



      // --- ROL ATAMA SAYFASINI GETİR (GET) ---
[HttpGet]
public async Task<IActionResult> AssignRole(string id)
{
    var user = await _userManager.FindByIdAsync(id); // Kullanıcıyı ID'siyle buluyoruz
    if (user == null)
    {
        return NotFound("Kullanıcı bulunamadı.");
    }

    var roles = await _roleManager.Roles.ToListAsync(); // Tüm rolleri çekiyoruz
    var userRoles = await _userManager.GetRolesAsync(user); // Kullanıcının hangi rollere sahip olduğunu öğreniyoruz

    // SENİN YENİ MODELİNİ BURADA OLUŞTURUYORUZ
    var model = new RoleAssignSendModel // Artık RoleAssignSendModel kullanıyoruz, içinde UserId ve List<RoleAssignListModel> var
    {
        UserId = user.Id.ToString(), // UserId'yi modelin içine attık, böylece TempData'ya gerek kalmadı
        Roles = new List<RoleAssignListModel>() // Boş bir liste oluşturuyoruz, içine döngüyle dolduracağız
    };

    foreach (var role in roles)
    {
        model.Roles.Add(new RoleAssignListModel // Her rol için RoleAssignListModel oluşturup listeye ekliyoruz
        {
            RoleId = role.Id.ToString(), // Rolün ID'sini string olarak ekliyoruz, böylece checkbox'ın value'su olarak kullanacağız
            Name = role.Name, // Rolün adını da ekliyoruz, böylece checkbox'ın yanında gözükecek
            HasRole = userRoles.Contains(role.Name) // Kullanıcının bu role sahip olup olmadığını kontrol ediyoruz, checkbox'ı buna göre işaretleyeceğiz
        });
    }

    ViewBag.UserName = user.UserName; 
    return View(model);
}

// --- SEÇİLEN ROLLERİ KAYDET (POST) ---
[HttpPost]
public async Task<IActionResult> AssignRole(RoleAssignSendModel model) // Artık direkt senin modelini karşılıyoruz
{
    // Modelin içindeki UserId sayesinde TempData'ya gerek kalmadı!
    var user = await _userManager.FindByIdAsync(model.UserId); // Kullanıcıyı ID'siyle buluyoruz

    if (user == null)
    {
        return NotFound("Kullanıcı bulunamadı.");
    }

    foreach (var item in model.Roles)
    {
        if (item.HasRole) // Checkbox işaretli ise
        {
            if (!await _userManager.IsInRoleAsync(user, item.Name)) // Eğer kullanıcı bu role sahip değilse ekliyoruz
            {
                await _userManager.AddToRoleAsync(user, item.Name);
            }
        }
        else 
        {
            if (await _userManager.IsInRoleAsync(user, item.Name))
            {
                await _userManager.RemoveFromRoleAsync(user, item.Name);
            }
        }
    }

    return RedirectToAction("Index");
}
    }
}