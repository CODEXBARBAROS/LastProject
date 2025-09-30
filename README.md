# 📌 İlan Uygulaması (ASP.NET Core + PostgreSQL)

Bu proje, [Patika.dev Backend Bootcamp](https://patika.dev) kapsamında verilen proje gereksinimlerine göre geliştirilmiş basit bir **İlan Yönetim API’sidir**.  

## 🚀 Proje Özellikleri
- **Katmanlı Mimari** (API, Application, Domain, Infrastructure)
- **Entity Framework Core Code-First** + **PostgreSQL (Supabase)**
- **JWT Authentication** (kullanıcı giriş/çıkış sistemi)
- **Role-Based Authorization Policy** (Admin / User rolleri)
- **CRUD İşlemleri**
  - Kullanıcılar → Register / Login
  - İlanlar → Ekle, Listele, Güncelle, Sil
  - Kategoriler → Ekle, Listele, Güncelle, Sil
  - İlan ↔ Kategori → Çoka çok ilişki
- **Middleware’ler**
  - Request Logging
  - Global Exception Handling
- **Action Filter** (Model validation)
- **Data Protection** (örnek şifreleme servisi)
- **Swagger UI** (JWT destekli API dokümantasyonu)

---

## 🛠️ Kurulum Adımları

### 1. Gereksinimler
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/) veya [Supabase](https://supabase.com)
- VS Code (önerilir)

### 2. Projeyi Çalıştırma
```bash
git clone https://github.com/kullanici/ilan-uygulamasi.git
cd ilan-uygulamasi
dotnet restore
```

### 3. Connection String Ayarı
`IlanUygulamasi.API/appsettings.json` dosyasında:  
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=aws-1-eu-north-1.pooler.supabase.com;Port=6543;Database=ilan_db;Username=postgres;Password=yourpassword;Pooling=true;Maximum Pool Size=5;"
},
"Jwt": {
  "Key": "SuperSecretKeyForJwtTokenDontShare",
  "Issuer": "IlanAPI",
  "Audience": "IlanAPIUsers"
}
```

### 4. Migration ve Veritabanı Oluşturma
```bash
dotnet ef migrations add InitialCreate --project IlanUygulamasi.Infrastructure --startup-project IlanUygulamasi.API
dotnet ef database update --project IlanUygulamasi.Infrastructure --startup-project IlanUygulamasi.API
```

### 5. Uygulamayı Başlatma
```bash
dotnet run --project IlanUygulamasi.API
```

API Swagger arayüzü:  
👉 [https://localhost:5001/swagger](https://localhost:5001/swagger)

---

## 🔑 Kullanım Akışı

1. **Kayıt Ol (Register)**  
   ```http
   POST /api/auth/register
   ```
   ```json
   { "email": "test@example.com", "password": "Password123!" }
   ```

2. **Giriş Yap (Login)** → JWT al  
   ```http
   POST /api/auth/login
   ```
   ```json
   { "email": "test@example.com", "password": "Password123!" }
   ```

3. **Swagger’da Authorize Butonuna Token Gir**  
   ```
   eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
   ```

4. **İlan CRUD**  
   - `POST /api/ilan` → ilan ekle  
   - `GET /api/ilan` → ilanları listele  
   - `PUT /api/ilan/{id}` → ilan güncelle  
   - `DELETE /api/ilan/{id}` → ilan sil (Admin Policy)  

5. **Kategori CRUD**  
   - `POST /api/kategori` → kategori ekle (sadece `ad` alanı gönderilir)  
   ```json
   { "ad": "Elektronik" }
   ```
   - `POST /api/ilan/{ilanId}/kategori/{kategoriId}` → ilana kategori ekle  

---

## 📂 Katmanlı Mimari Yapısı

```
ilan-uygulamasi/
│
├── IlanUygulamasi.API           → Web API (Controllers, Middleware, Swagger, Auth)
├── IlanUygulamasi.Application   → İş kuralları, servisler, DTO’lar
├── IlanUygulamasi.Domain        → Entity’ler (Ilan, Kategori, vs.)
├── IlanUygulamasi.Infrastructure→ DbContext, EF Core Config, Identity
```

---

## 📌 Gereksinimlerin Karşılanması
✔️ 3 Katmanlı mimari  
✔️ 1-çok & çok-çok tablo ilişkileri  
✔️ EF Core Code-First  
✔️ CRUD endpointleri (GET/POST/PUT/DELETE)  
✔️ Authentication & Authorization (JWT + Policy)  
✔️ Middleware (logging, exception handling)  
✔️ Action Filter (validation)  
✔️ Dependency Injection  
✔️ Data Protection  
✔️ Global Exception Handling  
✔️ Swagger UI  

---

## 👨‍💻 Geliştirici
- **Ad Soyad:** Ahmed Tayyib Kaya  
- **Ortam:** macOS + VSCode  
- **Veritabanı:** PostgreSQL (Supabase)  
