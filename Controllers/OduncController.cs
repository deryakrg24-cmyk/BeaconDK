using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeaconDK.Data;
using BeaconDK.Models;

namespace BeaconDK.Controllers
{
    public class OduncController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OduncController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var girisYapanKullanici = User.Identity?.Name;

            if (User.IsInRole("Admin") || girisYapanKullanici == "deryakrg24@gmail.com")
            {
                var tumOduncListesi = await _context.Oduncler
                    .Include(o => o.Kitap)
                    .ToListAsync();
                return View(tumOduncListesi);
            }

            var sadeceKendiListesi = await _context.Oduncler
                .Where(o => o.KullaniciAdi == girisYapanKullanici)
                .Include(o => o.Kitap)
                .ToListAsync();

            return View(sadeceKendiListesi);
        }

        [Authorize]
        public IActionResult Ekle(int kitapId)
        {
            ViewBag.KitapId = kitapId;
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(Odunc odunc)
        {
            odunc.OduncTarihi = DateTime.Now;
            odunc.Iade = false;
            ModelState.Remove("Kitap");

            if (ModelState.IsValid)
            {
                var kitap = await _context.Kitaplar.FindAsync(odunc.KitapId);
                if (kitap == null || kitap.StokAdedi <= 0)
                {
                    TempData["Hata"] = "Bu kitabın stoğu tükenmiştir!";
                    return RedirectToAction("Index", "Kitap");
                }

                kitap.StokAdedi--;
                _context.Add(odunc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(odunc);
        }

        [Authorize]
        public async Task<IActionResult> IadeAl(int id)
        {
            var odunc = await _context.Oduncler.FindAsync(id);
            if (odunc == null) return NotFound();

            if (!User.IsInRole("Admin") && User.Identity?.Name != "deryakrg24@gmail.com" && odunc.KullaniciAdi != User.Identity?.Name)
            {
                return Forbid();
            }

            var kitap = await _context.Kitaplar.FindAsync(odunc.KitapId);
            if (kitap != null)
            {
                kitap.StokAdedi++;
            }

            _context.Oduncler.Remove(odunc);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}