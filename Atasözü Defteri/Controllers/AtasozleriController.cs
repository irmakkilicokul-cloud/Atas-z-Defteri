using AtasozuDefteri.Data;
using AtasozuDefteri.Models;
using Microsoft.AspNetCore.Mvc;
namespace AtasozuDefteri.Controllers
{
    public class AtasozleriController : Controller
    {
        private readonly UygulamaDbContext _context;
        // Constructor: Veritabanı bağlamını alıyoruz (Dependency Injection)
        public AtasozleriController(UygulamaDbContext context)
        {
            _context = context;
        }
        // 1. Listeleme (Okuma - Read)
        public IActionResult Index()
        {
            var atasozleri = _context.Atasozleri.ToList();
            return View(atasozleri);
        }
        // 2. Ekleme - Formu Gösterme
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }
        // 2. Ekleme - Formu Kaydetme (Create)
        [HttpPost]
        public IActionResult Ekle(Atasozu yeniAtasozu)
        {
            if (ModelState.IsValid)
            {
                _context.Atasozleri.Add(yeniAtasozu);

                _context.SaveChanges();
                return RedirectToAction("Index"); // Listeye geri dön

            }
            return View(yeniAtasozu); // Hata varsa aynı sayfayı geri göster
        }
        // 3. Düzenleme - Formu Gösterme
        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var atasozu = _context.Atasozleri.Find(id);
            if (atasozu == null)
            {
                return NotFound();
            }
            return View(atasozu);
        }
        // 3. Düzenleme - Veritabanını Güncelleme (Update)
        [HttpPost]
        public IActionResult Duzenle(Atasozu guncelAtasozu)

        {
            if (ModelState.IsValid)
            {
                _context.Atasozleri.Update(guncelAtasozu);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(guncelAtasozu);
        }
        // 4. SİL (Ekranı Göster)
        [HttpGet]
        public IActionResult Sil(int id)
        {
            var atasozu = _context.Atasozleri.Find(id);
            if (atasozu == null)
            {
                return NotFound();
            }
            return View(atasozu);
        }
        // 4. SİL (Veriyi Sil)
        [HttpPost, ActionName("Sil")]
        public IActionResult SilOnay(int id)
        {
            var atasozu = _context.Atasozleri.Find(id);
            if (atasozu != null)
            {
                _context.Atasozleri.Remove(atasozu);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}