# WeatherApp: Hava Durumu ve "Motorla Çıkılır mı?" Asistanı

Hava durumunu çekip motosikletle dışarı çıkmanın mantıklı olup olmadığını esprili yorumlarla söyleyen bir ASP.NET Core MVC uygulaması.

## Özellikler

- **OpenWeatherMap** API'sinden anlık hava durumu (sıcaklık, rüzgar, nem, görüş mesafesi)
- **Motor tavsiyesi:** Yağmur, kar, sis, rüzgar ve sıcaklığa göre "çık / çıkma" yorumu (`MotorAdviceService`)
- **Sucuk AI:** 7Timer verisiyle koordinata göre puanlama yapıp dışarı çıkma yorumu üretir (`SucukAIService`)
- Katmanlı mimari: Entity, DataAccess, Business ve MVC katmanları ayrı projelerde

## Teknolojiler

.NET 9 · ASP.NET Core MVC · Entity Framework Core (SQL Server) · HttpClient · Newtonsoft.Json · Swagger

## Proje yapısı

| Klasör | Görevi |
|---|---|
| `WatherApp` | MVC arayüzü (OpenWeatherMap + motor tavsiyesi) |
| `WatherApp.Business` | Hava durumu servisi ve tavsiye kuralları |
| `WatherApp.DataAccess` | EF Core `DbContext` |
| `WatherApp.Entity` | API istek/yanıt modelleri |
| `WeatherApp`, `WeatherApp.Business`, `WeatherApp.Data` | Sucuk AI (7Timer) sürümü |

## Kurulum

1. Depoyu klonla: `git clone https://github.com/Mehmet4602can/WeatherApp.git`
2. [openweathermap.org](https://openweathermap.org/api) üzerinden ücretsiz bir API anahtarı al.
3. Anahtarı koda yazma, **user-secrets** ile kaydet:

```bash
cd WatherApp
dotnet user-secrets set "OpenWeather:ApiKey" "BURAYA_API_ANAHTARIN"
dotnet user-secrets set "OpenWeather:City" "Sakarya"   # isteğe bağlı, varsayılan: Kahramanmaras
dotnet run
```

> Not: API anahtarı ve şehir `appsettings.json` içinde boş bırakılmıştır. Gerçek değerler sadece senin bilgisayarında (user-secrets) ya da ortam değişkeninde (`OpenWeather__ApiKey`) durur.

## Geliştirme fikirleri

- İki paralel projeyi (`WatherApp` / `WeatherApp`) tek çözümde birleştirmek
- Şehri arayüzden seçilebilir yapmak
- Birim testleri eklemek
