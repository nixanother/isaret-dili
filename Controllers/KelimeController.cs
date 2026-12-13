using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IsaretDili.Data;

namespace IsaretDili.Controllers
{
    public class KelimeController : Controller
    {
        private readonly AppDbContext _context;

        public KelimeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? kategoriId)
{
    var sorgu = _context.Kelimeler.Include(k => k.Kategori).AsQueryable();

    if (kategoriId != null)
    {
        sorgu = sorgu.Where(k => k.KategoriId == kategoriId);
    }
ViewBag.Kategoriler = _context.Kategoriler.ToList();
    return View(sorgu.ToList());
}
    }
}