using System.Linq;
using System.Web.Mvc;
using TravelTripProje.Models.Siniflar;

namespace TravelTripProje.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly Context c = new Context();

        public ActionResult Index()
        {
            return View(c.Blogs.ToList());
        }

        [HttpGet]
        public ActionResult YeniBlog()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult YeniBlog([Bind(Include = "Baslik,Tarih,Aciklama,BlogImage")] Blog p)
        {
            if (string.IsNullOrWhiteSpace(p.Baslik) || string.IsNullOrWhiteSpace(p.Aciklama))
            {
                ModelState.AddModelError("", "Başlık ve açıklama zorunludur.");
                return View(p);
            }
            c.Blogs.Add(p);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BlogSil(int id)
        {
            var blog = c.Blogs.Find(id);
            if (blog == null)
            {
                return HttpNotFound();
            }
            c.Blogs.Remove(blog);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult BlogGetir(int id)
        {
            var blog = c.Blogs.Find(id);
            return blog == null ? (ActionResult)HttpNotFound() : View("BlogGetir", blog);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BlogGuncelle(Blog b)
        {
            var blog = c.Blogs.Find(b.ID);
            if (blog == null)
            {
                return HttpNotFound();
            }
            if (string.IsNullOrWhiteSpace(b.Baslik) || string.IsNullOrWhiteSpace(b.Aciklama))
            {
                ModelState.AddModelError("", "Başlık ve açıklama zorunludur.");
                return View("BlogGetir", b);
            }
            blog.Aciklama = b.Aciklama;
            blog.Baslik = b.Baslik;
            blog.BlogImage = b.BlogImage;
            blog.Tarih = b.Tarih;
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult YorumListesi()
        {
            return View(c.Yorumlars.ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult YorumSil(int id)
        {
            var yorum = c.Yorumlars.Find(id);
            if (yorum == null)
            {
                return HttpNotFound();
            }
            c.Yorumlars.Remove(yorum);
            c.SaveChanges();
            return RedirectToAction("YorumListesi");
        }

        [HttpGet]
        public ActionResult YorumGetir(int id)
        {
            var yorum = c.Yorumlars.Find(id);
            return yorum == null ? (ActionResult)HttpNotFound() : View("YorumGetir", yorum);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult YorumGuncelle(Yorumlar y)
        {
            var yorum = c.Yorumlars.Find(y.ID);
            if (yorum == null)
            {
                return HttpNotFound();
            }
            yorum.KullaniciAdi = y.KullaniciAdi;
            yorum.Mail = y.Mail;
            yorum.Yorum = y.Yorum;
            c.SaveChanges();
            return RedirectToAction("YorumListesi");
        }

        public ActionResult IletisimMesaj()
        {
            return View(c.Iletisims.ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MesajSil(int id)
        {
            var mesaj = c.Iletisims.Find(id);
            if (mesaj == null)
            {
                return HttpNotFound();
            }
            c.Iletisims.Remove(mesaj);
            c.SaveChanges();
            return RedirectToAction("IletisimMesaj");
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
