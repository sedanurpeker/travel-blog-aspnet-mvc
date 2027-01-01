using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using TravelTripProje.Models.Siniflar;
using TravelTripProje.Security;

namespace TravelTripProje.Controllers
{
    public class GirisYapController : Controller
    {
        private readonly Context c = new Context();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string kullanici, string sifre)
        {
            var admin = c.Admins.FirstOrDefault(x => x.Kullanici == kullanici);
            bool eskiKayit = false;
            if (admin == null || !Sifreleme.Dogrula(admin.Sifre, sifre, out eskiKayit))
            {
                ViewBag.ErrorMessage = "Kullanıcı adı veya şifre yanlış.";
                return View();
            }
            if (eskiKayit)
            {
                // Düz metin saklanan eski şifre ilk girişte hash'e çevrilir.
                admin.Sifre = Sifreleme.Hashle(sifre);
                c.SaveChanges();
            }
            FormsAuthentication.SetAuthCookie(admin.Kullanici, false);
            return RedirectToAction("Index", "Admin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                c.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
