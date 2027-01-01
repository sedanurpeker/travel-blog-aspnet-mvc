using System.Web.Mvc;
using TravelTripProje.Models.Siniflar;

namespace TravelTripProje.Controllers
{
    public class ContactController : Controller
    {
        private readonly Context c = new Context();

        [HttpGet]
        public ActionResult Index()
        {
            return View(new Iletisim());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendMessage([Bind(Include = "AdSoyad,Mail,Konu,Mesaj")] Iletisim iletisim)
        {
            if (string.IsNullOrWhiteSpace(iletisim.AdSoyad)
                || string.IsNullOrWhiteSpace(iletisim.Mail)
                || string.IsNullOrWhiteSpace(iletisim.Mesaj))
            {
                ModelState.AddModelError("", "Ad soyad, mail ve mesaj zorunludur.");
                return View("Index", iletisim);
            }
            c.Iletisims.Add(iletisim);
            c.SaveChanges();
            TempData["Mesaj"] = "Mesajın gönderildi.";
            return RedirectToAction("Index");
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
