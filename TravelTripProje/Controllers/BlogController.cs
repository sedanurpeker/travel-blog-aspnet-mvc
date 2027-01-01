using System.Linq;
using System.Web.Mvc;
using TravelTripProje.Models.Siniflar;

namespace TravelTripProje.Controllers
{
    public class BlogController : Controller
    {
        private readonly Context c = new Context();

        public ActionResult Index()
        {
            return View(new BlogYorum
            {
                Deger1 = c.Blogs.ToList(),
                Deger3 = SonBloglar()
            });
        }

        public ActionResult BlogDetay(int id)
        {
            var blog = c.Blogs.Where(x => x.ID == id).ToList();
            if (blog.Count == 0)
            {
                return HttpNotFound();
            }
            return View(new BlogYorum
            {
                Deger1 = blog,
                Deger2 = c.Yorumlars.Where(x => x.BlogId == id).ToList(),
                Deger3 = SonBloglar()
            });
        }

        [ChildActionOnly]
        public PartialViewResult YorumFormu(int id)
        {
            ViewBag.deger = id;
            return PartialView("YorumYap");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult YorumYap([Bind(Include = "KullaniciAdi,Mail,Yorum,BlogId")] Yorumlar y)
        {
            if (!c.Blogs.Any(x => x.ID == y.BlogId))
            {
                return HttpNotFound();
            }
            if (string.IsNullOrWhiteSpace(y.KullaniciAdi) || string.IsNullOrWhiteSpace(y.Yorum))
            {
                TempData["YorumHata"] = "Kullanıcı adı ve yorum zorunludur.";
            }
            else
            {
                c.Yorumlars.Add(y);
                c.SaveChanges();
                TempData["YorumMesaj"] = "Yorumun eklendi.";
            }
            return RedirectToAction("BlogDetay", new { id = y.BlogId });
        }

        private System.Collections.Generic.List<Blog> SonBloglar()
        {
            return c.Blogs.OrderByDescending(x => x.ID).Take(3).ToList();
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
