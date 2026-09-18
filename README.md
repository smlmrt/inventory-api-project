# InventoryApi – Stok Yönetimi API'si

Kategoriler ve malzemeler üzerinden stok takibi yapan bir ASP.NET Core Web API projesi. İlişkisel veritabanı (bire-çok ilişki), sayfalama ve düşük stok uyarısı içerir.

## Özellikler

- Kategori – Malzeme arasında bire-çok ilişki (EF Core `Include`)
- Malzeme listesinde sayfalama (`pageNumber`, `pageSize`)
- Minimum stok seviyesinin altına düşen malzemeleri listeleme
- Malzeme eklerken yabancı anahtar (kategori) kontrolü
- JSON döngüsel referanslarının `ReferenceHandler.IgnoreCycles` ile engellenmesi

## Teknolojiler

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core 10 (SQLite)
- Swagger (Swashbuckle)

## Veri Modeli

**Category:** `Id`, `Name`, `Materials`

**Material:** `Id`, `Name`, `SKU`, `StockQuantity`, `MinStockLevel`, `CategoryId`, `Category`

## API Uç Noktaları

| Metot | Adres | Açıklama |
|-------|-------|----------|
| GET | `/api/Categories` | Kategorileri malzemeleriyle birlikte listeler |
| POST | `/api/Categories` | Yeni kategori ekler |
| GET | `/api/Materials?pageNumber=1&pageSize=20` | Malzemeleri sayfalı listeler |
| GET | `/api/Materials/low-stock` | Stoğu kritik seviyenin altındaki malzemeler |
| POST | `/api/Materials` | Yeni malzeme ekler |

Örnek istek:

```json
POST /api/Materials
{
  "name": "Alüminyum Profil",
  "sku": "ALU-12345",
  "stockQuantity": 8,
  "minStockLevel": 10,
  "categoryId": 1
}
```

## Kurulum ve Çalıştırma

```bash
git clone https://github.com/smlmrt/inventory-api-project.git
cd inventory-api-project
dotnet restore
dotnet ef database update
dotnet run
```

Uygulama varsayılan olarak `http://localhost:5141` adresinde çalışır. Swagger arayüzü: `http://localhost:5141/swagger`

## Proje Yapısı

```
InventoryApi/
├── Controllers/
│   ├── CategoriesController.cs
│   └── MaterialsController.cs
├── Data/AppDbContext.cs
├── Models/
│   ├── Category.cs
│   └── Material.cs
├── Migrations/
└── Program.cs
```
