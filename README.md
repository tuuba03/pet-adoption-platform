# Online Pet Adoption Platform

C# ve ASP.NET Core ile ekip olarak geliştirdiğimiz web tabanlı hayvan sahiplendirme projesi. Platformda kullanıcılar sahiplendirme ilanlarını inceleyebilir, ilan sahipleriyle mesajlaşabilir ve sahiplik kartlarına erişebilir. Uygulama ayrıca hayvan bakımı ve sahiplendirmeyle ilgili sorular için AI destekli bir sohbet modülü içerir.

*A team-built web platform for pet adoption. This portfolio documents my contributions and includes a runnable ASP.NET Core sample with synthetic listings.*

## Ekip projesine katkılarım

- **Kullanıcı ve sahiplendirme akışları.** Kullanıcı hesabı ekranı üzerinde çalıştım ve kullanıcıların kendi sahiplendirme ilanlarını düzenleyebildiği MVC akışına katkı sağladım.
- **Mesajlaşma.** Sohbet listesi ve konuşma ekranlarının geliştirilmesine, ayrıca ilan üzerinden başlayan mesajlaşma ve sahiplendirme talebi akışlarına katkı sağladım.
- **AI destekli sohbet.** Gemini entegrasyonunu geliştirdim ve sohbet modülünü uygulamaya ekledim.
- **Ekip çalışması.** Kanban tabanlı Agile çalışma düzeninde geliştirme görevlerini Jira üzerinden takip ettik.

[Katkı örnekleri](docs/contributions.md) ilan düzenleme, mesajlaşma ve sohbet modülünde yaptığım çalışmaları kullanıcı akışları üzerinden açıklar.

## Uygulama

| Akış | Grup projesindeki kapsam |
|---|---|
| Kullanıcı hesabı | Kayıt, giriş ve profil |
| İlanlar | İlan listeleme, detay, oluşturma ve düzenleme |
| Sahiplendirme | İlan üzerinden iletişim, sahiplendirme talebi ve sahiplik kartları |
| Sohbet | Kullanıcılar arası mesajlaşma ve Gemini destekli sohbet modülü |

Grup projesinin sunucu tarafında **C#, ASP.NET Core MVC ve REST API**, veri katmanında **Entity Framework Core ve SQLite** kullanıldı. Arayüzde **Razor** ekranları ve **React/Vite** bileşenleri yer aldı.

```mermaid
flowchart LR
    Razor["Razor ekranları"] --> MVC["ASP.NET Core MVC"]
    React["React arayüzü"] --> API["ASP.NET Core REST API"]
    Razor --> API
    MVC --> EF["Entity Framework Core"]
    API --> EF
    EF --> SQLite["SQLite"]
    API --> Gemini["Gemini API"]
```

## Uygulamadan ekran görüntüleri

![İlan listesi ve açık PetAdopt AI sohbet paneli](docs/screenshots/gemini-sohbet.png)

İlan kartından açılan Gemini destekli sohbet panelinin karşılama ekranı. Görseller sentetik ilan ve hesaplarla hazırlandı. [İlan düzenleme ve mesajlaşma ekranları](docs/contributions.md)

## Çalıştırılabilir örnek

Portföy demosu, aynı sentetik ilanları web arayüzünde, REST API’de ve SOAP servisinde kullanır. Grup uygulamasının tam kaynak kodu özel repoda bulunur.

**Gereksinim:** .NET 8 SDK ve çalışma zamanı.

```shell
dotnet run --project demo/PetAdoption.Demo/PetAdoption.Demo.csproj -- --urls http://127.0.0.1:5080
```

**Sahiplendirme akışı.** [Yerel ilan listesini](http://127.0.0.1:5080) aç, bir ilan seç ve örnek bir mesajla talep gönder. Razor Pages formu mesajı sunucuda doğrular, C# veri erişim kodu talebi SQLite’a kaydeder ve detay ekranı talep numarasını gösterir.

Talep kayıtları varsayılan olarak demo projesindeki `App_Data/adoption-requests.db` dosyasında yerelde saklanır. `AdoptionRequests__DatabasePath` ortam değişkeniyle farklı bir dosya kullanabilirsin.

| Yöntem | Adres | Davranış |
|---|---|---|
| GET | `http://127.0.0.1:5080/api/listings` | Örnek sahiplendirme ilanlarını listeler. |
| GET | `http://127.0.0.1:5080/api/listings?species=cat` | Kedi ilanlarıyla sınırlar. |
| GET | `http://127.0.0.1:5080/api/listings/1` | Seçili ilanın detayını döndürür. |
| POST | `http://127.0.0.1:5080/soap/listings` | Bir SOAP 1.1 isteğindeki ilan kimliğini arar. |

## Test ve doğrulama

Portföyde 4 sahiplendirme formu, 7 REST, 2 SOAP, 3 SQLite ve 3 Selenium kontrolü doğrulandı. Selenium testleri grup uygulaması üzerinde geçici veritabanıyla çalıştırıldı. [Koşum sonuçları](docs/testing.md#koşum-sonuçları)

- Postman’de [REST koleksiyonu](tests/postman/PetAdoption.Demo.postman_collection.json) listeleme, filtreleme ve ilan detayını, [SOAP koleksiyonu](tests/postman/PetAdoption.Soap.postman_collection.json) başarılı XML yanıtını ve SOAP Fault davranışını doğrular.
- [Sahiplendirme talebi testleri](tests/demo/AdoptionRequestTests.cs), formun onayını ve SQLite kaydını aynı uçtan uca akışta kontrol eder.
- [C# ve Selenium testleri](tests/ui/EditListingTests.cs) grup uygulamasında ilan düzenlemeyi ve iki mobil ekran ölçüsünde listeden ilan detayına geçişi kontrol eder.
- [SQLite örneği](sql/README.md) ilan sahipliğini, kullanıcı başına ilan sayısını ve ilan başlığının güncellenmesini sentetik verilerle gösterir.
- [LLM destekli test tasarımı](docs/llm-test-design.md) tür filtresi için önerilen üç sınır durumunun Postman senaryosuna nasıl dönüştürüldüğünü gösterir.
- [Test notları](docs/testing.md) çalıştırma adımlarını ve koşum sonuçlarını içerir.
