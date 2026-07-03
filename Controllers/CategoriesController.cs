using InventoryApi.Models;
using InventoryApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Categories (Tüm kategorileri ve içindeki malzemeleri getirir)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            // İlişkisel Veritabanı Mantığı: Include() metodu sayesinde 
            // kategoriyi çekerken o kategoriye ait tüm malzemeleri de beraberinde getiriyoruz.
            return await _context.Categories.Include(c => c.Materials).ToListAsync();
        }

        // POST: api/Categories (Yeni bir kategori ekler)
        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategories), new { id = category.Id }, category);            
        }

    }
}