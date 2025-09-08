# Deployment (Same Origin SPA + API)

## Frontend (Vite)
- Development: VITE_API_URL=http://localhost:5269
- Production: VITE_API_URL boş bırakılır (aynı origin)

Build + copy to API:
- cd OnlineDers-frontend
- npm ci
- npm run build:prod

## Backend (ASP.NET Core)
- appsettings.json ve appsettings.Production.json hazır.
- EF migrate her ortamda, seeder sadece Development.
- Production + ServeSpa=true iken static files ve MapFallbackToFile("index.html") aktif.
- Health: /health

Publish (Folder):
- dotnet publish OnlineDers.API -c Release -p:PublishProfile=FolderProfile

Environment variables (Windows):
- setx ASPNETCORE_ENVIRONMENT "Production"
- setx CONNECTIONSTRINGS__DEFAULTCONNECTION "Server=.;Database=OnlineDersProjesi;Trusted_Connection=True;TrustServerCertificate=True"
- setx JWT__SECRET "BURAYA_UZUN_GUCLU_BIR_ANAHTAR"

Run:
- cd publish
- set ASPNETCORE_URLS=http://localhost:5269
- dotnet OnlineDers.API.dll

Troubleshooting:
- 404 SPA: MapFallbackToFile("index.html")
- 500 DB: ConnectionStrings env var
- CORS: Production’da aynı origin; farklı domain ise AllowedOrigins + CORS’u Prod’da da açın

## Security / HTTPS
- `Security.ForceHttps=true` yalnız geçerli bir sertifikanız varsa kullanın. Reverse proxy/IIS arkasında TLS terminate ediliyorsa `ForceHttps=false` bırakın ve HSTS’i proxy tarafında yönetin.

## Logs
- Serilog dosya logları `Logs/log-*.txt` altında tutulur, 14 gün saklanır. Her satırda `{TraceId}` bulunur ve ProblemDetails içindeki `traceId` ile eşleşir.

## RateLimit
- Konfig: `RateLimit.Enabled`, `LoginPerMinute`, `RegisterPer10Minutes`, `TrustProxy`
- Proxy arkasında gerçek IP için `TrustProxy=true` ve forwarded headers aktif olmalı
- Aşımlarda 429 ProblemDetails + `Retry-After` header döner; loglarda ({TraceId}) yer alır
- Lokal geliştirmede sınırı gevşetmek için appsettings.Development içinde değerleri yükseltin

## E2E Çalıştırma (Playwright)
- API prod modda `http://localhost:5269` üzerinde çalışır halde olmalı (SPA dahil)
- Kurulum:
  - `cd OnlineDers-frontend`
  - `npm i`
  - `npm run e2e:install`
- Çalıştırma:
  - `set E2E_BASE_URL=http://localhost:5269` (Windows PowerShell: `$env:E2E_BASE_URL="http://localhost:5269"`)
  - `npm run test:e2e` (veya `npm run test:e2e:ui`, `npm run test:e2e:headed`)
- Rapor: `npx playwright show-report`
