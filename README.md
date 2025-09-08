OnlineDers Backend (.NET 8)

Proje katmanları:
- OnlineDers.API (ASP.NET Core Web API)
- OnlineDers.Business (Service katmanı)
- OnlineDers.Data (EF Core, Repository/UnitOfWork)
- OnlineDers.Entities (Entity + Fluent API)
- OnlineDers.DTOs (istek/yanıt modelleri)
- OnlineDers.Common (Result, Exceptions, JwtOptions)

Çalıştırma:
1) Build: `dotnet build`
2) appsettings.Development.json bağlantı dizesi örneği:
   Server=(localdb)\\MSSQLLocalDB;Database=OnlineDersProjesi;Trusted_Connection=True;TrustServerCertificate=True
3) İlk migrasyon ve DB güncelleme:
   `dotnet ef migrations add Initial -p .\\OnlineDers.Data\\OnlineDers.Data.csproj -s .\\OnlineDers.API\\OnlineDers.API.csproj`
   `dotnet ef database update -p .\\OnlineDers.Data\\OnlineDers.Data.csproj -s .\\OnlineDers.API\\OnlineDers.API.csproj`
4) API’yi çalıştır: `dotnet run --project .\\OnlineDers.API\\OnlineDers.API.csproj`
   Swagger: http://localhost:5046/swagger

Not: DB’de daha önce oluşturulmuş tablolar varsa güncelleme sorunlarında yeni DB adı kullanın veya temizleyin.

