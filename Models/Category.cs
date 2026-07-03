namespace InventoryApi.Models
{
    public class Category
    {
        public int Id { get; set; }

        // Kategorinin adı (Zorunlu Alan)
        public required string Name { get; set; }

        // Bire-Çok ilişki: Bir kategorinin BİRDEN FAZLA malzemesi olabilir
        public List<Material> Materials { get; set; } = new List<Material>(); 
    }
}