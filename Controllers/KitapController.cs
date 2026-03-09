using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sifirdan.Data;
using sifirdan.Models;
using System.Linq;
using System.Threading.Tasks;

namespace sifirdan.Controllers
{
    public class KitapController : Controller
    {
        private readonly AppDbContext _context;

        public KitapController(AppDbContext context)
        {
            _context = context;
        }

        // INDEX - Kitapları listele
        public async Task<IActionResult> Index()
        {
            var kitaplar = await _context.Kitaplar
                .Include(k => k.Kategori) // Navigation property yükleniyor
                .ToListAsync();
            return View(kitaplar);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            return View();
        }

        // CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Kitap kitap)
        {
            
            var kategori = await _context.Kategoriler
            .FirstOrDefaultAsync(k => k.Id == kitap.KategoriId);

            kitap.Kategori = kategori!; // Navigation property'yi manuel olarak atıyoruz
            // Kategori seçilmemişse ModelState hatası
            if (kitap.KategoriId == 0)
            {
                ModelState.AddModelError("KategoriId", "Lütfen bir kategori seçin.");
            }

            if (ModelState.IsValid)
            {
                _context.Kitaplar.Add(kitap); // EF sadece KategoriId ile kaydeder
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            return View(kitap);
        }
    }
}