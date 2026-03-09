using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sifirdan.Data;
using sifirdan.Models; // AppDbContext'in namespace'i


public class KategoriController : Controller
{
    private readonly AppDbContext _context;

    public KategoriController(AppDbContext context)
    {
        _context = context;
    }

    // INDEX - Listeleme
    public async Task<IActionResult> Index()
    {
        var kategoriler = await _context.Kategoriler.ToListAsync();
        return View(kategoriler);
    }

    // EKLE GET
    public IActionResult Create()
    {
        return View();
    }

    // EKLE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Kategori kategori)
    {
        if (ModelState.IsValid)
        {
            _context.Kategoriler.Add(kategori);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(kategori);
    }

    // GÜNCELLE GET
    public async Task<IActionResult> Edit(int id)
    {
        var kategori = await _context.Kategoriler.FindAsync(id);
        if (kategori == null) return NotFound();
        return View(kategori);
    }

    // GÜNCELLE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Kategori kategori)
    {
        if (ModelState.IsValid)
        {
            _context.Kategoriler.Update(kategori);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(kategori);
    }

    // SİL
    public async Task<IActionResult> Delete(int id)
    {
        var kategori = await _context.Kategoriler.FindAsync(id);
        if (kategori != null)
        {
            _context.Kategoriler.Remove(kategori);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}