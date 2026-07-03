using InventoryApi.Data;
using InventoryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MaterialsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Materials (SAYFALAMA - Pagination Mantığı)
        // 1000 ürünü tek seferde değil, sayfa sayfa (örn: 20'şerli) çekeriz.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Material>>> GetMaterials(int pageNumber = 1, int pageSize = 20)
        {
            var materials = await _context.Materials
                .Include(m => m.Category)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return materials;
        }


        // GET: api/Materials/low-stock (STOK UYARISI)
        // Sadece stoğu, minimum seviyenin altına düşen acil malzemeleri getirir.
        [HttpGet("low-stock")]
        public async Task<ActionResult<IEnumerable<Material>>> GetLowStockMaterials()
        {
            var lowstockMaterials = await _context.Materials
                .Include(m => m.Category)
                .Where(m => m.StockQuantity < m.MinStockLevel)
                .ToListAsync();
            
            return lowstockMaterials;
        }

        // POST: api/Materials (YENİ MALZEME EKLEME)
        [HttpPost]
        public async Task<ActionResult<Material>> PostMaterial(Material material)
        {
            // YABANCI ANAHTAR (Foreign Key) KONTROLÜ
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == material.CategoryId);
            
            if (!categoryExists)
            {
                return BadRequest("HATA: Belirtilen kategori bulunamadı. Lütfen var olan bir CategoryId girin.");
            }

            _context.Materials.Add(material);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMaterials), new { id = material.Id }, material);
        }


    }
}