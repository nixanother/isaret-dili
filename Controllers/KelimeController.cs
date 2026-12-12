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

        public IActionResult Index()
        {
            var kelimeler = _context.Kelimeler.Include(k => k.Kategori).ToList();
            return View(kelimeler);
        }
    }
}