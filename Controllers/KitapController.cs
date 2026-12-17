using BeaconDK.Data;
using BeaconDK.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeaconDK.Controllers
{
    [Authorize]
    public class KitapController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KitapController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
           var kitaplar = await _context.Kitaplar.OrderBy(k => k.Baslik).ToListAsync();
            return View(kitaplar);
        }

        public IActionResult Ekle() => View();

        [HttpPost]
        public async Task<IActionResult> Ekle(Kitap kitap)
        {
            if (ModelState.IsValid)
            {
                _context.Kitaplar.Add(kitap);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kitap);
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            var kitap = await _context.Kitaplar.FindAsync(id);
            if (kitap == null) return NotFound();
            return View(kitap);
        }

        [HttpPost]
        public async Task<IActionResult> Duzenle(Kitap kitap)
        {
            if (ModelState.IsValid)
            {
                _context.Kitaplar.Update(kitap);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kitap);
        }

        public async Task<IActionResult> Sil(int id)
        {
            var kitap = await _context.Kitaplar.FindAsync(id);
            if (kitap == null) return NotFound();
            _context.Kitaplar.Remove(kitap);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}