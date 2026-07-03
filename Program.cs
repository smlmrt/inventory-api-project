using InventoryApi.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı bağlantımızı (AppDbContext) sisteme tanıtıyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Projemizin API uç noktaları (Controller) ile çalışacağını ve 
//    JSON dönüşümlerinde sonsuz döngüleri (Object Cycle) yoksayacağını belirtiyoruz.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// 3. Test edebilmemiz için Swagger arayüzünü sisteme dahil ediyoruz
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. HTTP istek hattı (Pipeline) ayarları
if (app.Environment.IsDevelopment())
{
    // Geliştirme ortamında Swagger'ı aktif et
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// 5. Dış dünyadan gelen istekleri bizim Controllers klasörüne yönlendir
app.MapControllers();

app.Run();