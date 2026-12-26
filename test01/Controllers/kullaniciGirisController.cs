using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using test01.Models;

namespace test01.Controllers
{
    public class kullaniciGirisController : Controller
    {
    
 
            private readonly IhaleDbContext _Db;

            public kullaniciGirisController(IhaleDbContext context)
            {
            _Db = context;
            }

            [HttpGet]
            public IActionResult giris()
            {
                return View();
            }



        [HttpPost] 
        public IActionResult Cikis()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("giris", "kullaniciGiris");
        }

        [HttpPost]
        public IActionResult giris(kullanici uye , String islem)
            {
                if (islem == "giris")
                {
                var kullanici = _Db.Kullanicilar.FirstOrDefault(u => u.kullaniciAd == uye.kullaniciAd && u.sifre == uye.sifre);
                    if (kullanici != null)
                    {

                    var rol = string.IsNullOrWhiteSpace(kullanici.Role) ? "User" : kullanici.Role.Trim();
                    HttpContext.Session.SetString("KullaniciAdi", kullanici.kullaniciAd);
                    HttpContext.Session.SetString("Rol", rol);

                    if (string.Equals(rol, "Admin", StringComparison.OrdinalIgnoreCase))
                        return RedirectToAction("Index", "Ihaleler");
                  
                    return RedirectToAction("teklifver", "Ihaleler");

                }
                else
                    {
                        ModelState.AddModelError("", "Kullanıcı adı veya şifre yanlış.");
                    }
                }
            else if (islem == "kayit")
            {
                if (_Db.Kullanicilar.Any(u => u.kullaniciAd == uye.kullaniciAd))
                {
                    ModelState.AddModelError("", "Bu kullanıcı adı zaten kayıtlı.");
                    return View(uye);
                }

                _Db.Kullanicilar.Add(uye);
                _Db.SaveChanges();
                ViewBag.Mesaj = "Kayıt eklendi, şimdi giriş yapabilirsiniz.";
            }

            return View(uye);
        }


    }


    
   }
