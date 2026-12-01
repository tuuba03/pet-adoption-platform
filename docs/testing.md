# Test ve doğrulama

## Yerel demo API

1. README’deki komutla demo API’yi başlat.
2. [Postman koleksiyonunu](../tests/postman/PetAdoption.Demo.postman_collection.json) içe aktar. Demo farklı portta çalışıyorsa koleksiyondaki `baseUrl` değerini güncelle.
3. Collection Runner üzerinden yedi isteği çalıştır.

Komut satırından, Newman kuruluysa repo kökünde şu komutu çalıştır:

```shell
newman run tests/postman/PetAdoption.Demo.postman_collection.json
```

| Kimlik | Senaryo | Beklenen sonuç |
|---|---|---|
| API-01 | İlanları listele | `200`, üç sentetik ilan |
| API-02 | Kedi ilanlarına filtrele | `200`, yalnızca kedi ilanları |
| API-03 | Bir ilanın detayını aç | `200`, istenen ilan kimliği ve dolu açıklama |
| API-04 | Bulunmayan ilanı iste | `404` ve hata mesajı |
| API-05 | Türü boşluklu ve farklı harf boyutuyla gönder | `200`, yalnızca iki kedi ilanı |
| API-06 | Eşleşmeyen bir tür iste | `200`, boş JSON listesi |
| API-07 | Yalnızca boşluk içeren tür gönder | `200`, üç sentetik ilan |

API-05–API-07 için kabul kriteri ve oluşturulan senaryolar [LLM destekli test tasarımında](llm-test-design.md) yer alıyor.

## SOAP 1.1 örneği

Aynı yerel ASP.NET Core demosu `POST /soap/listings` üzerinden XML ile ilan sorgusunu kabul eder. [SOAP koleksiyonu](../tests/postman/PetAdoption.Soap.postman_collection.json), `GetListing` işlemi için örnek SOAP zarflarını içerir.

```shell
newman run tests/postman/PetAdoption.Soap.postman_collection.json
```

| Kimlik | Senaryo | Beklenen sonuç |
|---|---|---|
| SOAP-01 | Var olan ilanı sorgula | `200`, XML yanıtında ilan kimliği ve adı |
| SOAP-02 | Bulunmayan ilanı sorgula | `500`, XML içinde `soap:Client` kodu ve hata açıklaması. Bu senaryoda SOAP Fault beklenir. |

## Sahiplendirme talebi

[C# ve xUnit testleri](../tests/demo/AdoptionRequestTests.cs), formu ve SQLite kaydını ASP.NET Core test sunucusu üzerinden doğrular. Her test ayrı, geçici bir veritabanı kullanır.

```shell
dotnet test tests/demo/PetAdoption.Demo.Tests.csproj
```

| Kimlik | Senaryo | Beklenen sonuç |
|---|---|---|
| DEMO-01 | Geçerli mesajla talep gönder | Talep ilgili ilana kaydedilir. Detay sayfasında aynı talep numarası gösterilir. |
| DEMO-02 | Boşluk, 9 veya 501 karakter gönder | Form doğrulama mesajı görünür ve SQLite’a kayıt eklenmez. |

## Koşum sonuçları

| Hedef | Yöntem | Sonuç |
|---|---|---|
| Yerel ASP.NET Core demo | Newman ile REST koleksiyonu | API-01–API-07 geçti. 7 istek, 7 doğrulama, 0 hata. |
| Yerel ASP.NET Core demo | Newman ile SOAP koleksiyonu | SOAP-01 ve SOAP-02 geçti. 2 istek, 2 doğrulama, 0 hata. |
| Yerel ASP.NET Core demo, geçici SQLite | C# ve xUnit ile form entegrasyon testleri | DEMO-01 geçti. DEMO-02'nin üç geçersiz giriş koşumu geçti. |
| Sentetik SQLite verisi | Bellek içi SQLite koşumu | SQL-01–SQL-03 geçti. Başlık güncellemesinin geri alındığı da doğrulandı. |
| Grup uygulaması `2b7d9bc`, geçici SQLite | C#, xUnit ve headless Chrome, `Staging` | UI-01 geçti. Yeni ilan adı kayıttan ve sayfa yenilemesinden sonra göründü. |
| Grup uygulaması `2b7d9bc`, geçici SQLite | Chrome mobil emülasyonu, `Staging` | MOB-01 iki ekran ölçüsünde geçti. İlan listesi ve detay ekranı beklendiği gibi açıldı. |

SQL komutları ve beklenen sonuçlar [SQLite örneğinde](../sql/README.md) yer alıyor.

## UI-01 — İlan düzenleme regresyonu

C#, xUnit ve Selenium WebDriver ile yazılan [test](../tests/ui/EditListingTests.cs), geçici bir hesap ve ilan oluşturur. Headless Chrome ile giriş yapar, **İlanlarım** ekranından ilanı açar ve adını değiştirir. Kaydettikten sonra ve sayfayı yeniledikten sonra yeni adı kontrol eder.

Test hedefi ASP.NET Core MVC içeren özel grup uygulamasıdır. .NET 8 ve Chrome gerekir. ChromeDriver'ın Chrome sürümüyle eşleşmesi gerekir. Sürücü `PATH` üzerinde varsa Selenium onu kullanır, aksi durumda Selenium Manager sürücüyü bulur veya indirir.

Grup uygulamasının yerel bir test kopyasında benzersiz bir SQLite veritabanıyla başlat:

```powershell
$database = Join-Path ([System.IO.Path]::GetTempPath()) "pet-adoption-ui-$([guid]::NewGuid()).db"
$env:ConnectionStrings__DefaultConnection = "Data Source=$database"
$env:ASPNETCORE_ENVIRONMENT = "Staging"
dotnet run --project backend/backend.csproj --no-launch-profile -- --urls http://127.0.0.1:5081
```

`Staging`, bu sürümde derlenmiş Razor görünümlerini kullanır. İlk `Development` koşumu, Razor çalışma zamanı derlemesinde `ISession.GetString` hatası nedeniyle giriş ekranına ulaşamadı.

Portföy reposunun kökünde ayrı bir terminalden çalıştır:

```powershell
$env:PET_ADOPTION_UI_URL = "http://127.0.0.1:5081"
dotnet test tests/ui/PetAdoption.UiTests.csproj
```

Test hesabı, ilanı ve örnek görseli test kopyasına yazar. Her koşumda geçici veritabanı kullan. Başarısız bir tarayıcı koşumunda ekran görüntüsünün yolu test çıktısına yazılır.

## MOB-01 — Mobil tarayıcı kontrolü

Yukarıdaki `dotnet test` komutu, Chrome’un mobil emülasyonuyla **360 × 800** ve **390 × 844** CSS piksel ölçülerini de çalıştırır. Her ölçüde Selenium liste başlığını ve sayfanın etkin genişliğini kontrol eder, test ilanının bağlantısını açar ve detay ekranında ilanın adını doğrular. Bu koşumlar masaüstü Chrome’unda mobil emülasyon kullanır.
