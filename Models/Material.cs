namespace InventoryApi.Models
{
    public class Material
    {
        public int Id { get; set; }

        // Malzeme Adı (Örn: Alüminyum Profil)
        public required string Name { get; set; }

        // Benzersiz ürün kodu / Barkod (Örn: ALU-12345)
        public required string SKU { get; set; }

        // Mevcut stok miktarı
        public int StockQuantity { get; set; }

        // Uyarı seviyesi (Stok bu sayının altına düşerse uyarı vereceğiz)
        public int MinStockLevel { get; set; }

        // Yabancı Anahtar: (FK) - Bu malzeme hangi kategoriye ait
        public int CategoryId { get; set; }

        // İlişkisel bağlantıyı sağlayan özellik 
        public Category? Category { get; set; }
    }
}