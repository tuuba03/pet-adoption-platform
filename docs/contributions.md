# Projeye katkılarım

## İlan düzenleme

Kullanıcı kendi ilan listesinden düzenleme ekranını açabiliyor. Bu akışta mevcut ilan verilerini ASP.NET Core MVC formuna yükleyen ve güncellemeyi kaydettikten sonra kullanıcıyı ilan listesine döndüren değişikliklere katkı sağladım. Örneğin ilan sahibi, daha önce açtığı bir sahiplendirme ilanının başlığını ve açıklamasını güncelleyebiliyor.

![Sentetik ilanın bilgileri ve kaydetme düğmesi](screenshots/ilan-duzenleme.png)

Mevcut ilan bilgilerinin düzenleme formuna yüklendiği ekran.

[Selenium koşumu](testing.md#ui-01--ilan-düzenleme-regresyonu), güncellenen adın kayıttan ve sayfa yenilemesinden sonra ilan listesinde göründüğünü doğruluyor.

## İlan üzerinden mesajlaşma

İlanla ilgilenen kullanıcı, ilan sahibiyle konuşma başlatabiliyor. Sohbet listesi ve konuşma ekranları üzerinde çalıştım. İlan üzerinden gönderilen sahiplendirme talebinin ilgili konuşmaya eklenmesi de katkı sağladığım akışlardan biri.

![Bir ilan üzerinden açılan konuşmada örnek mesaj](screenshots/mesajlasma.png)

İlan üzerinden başlatılan konuşma ve gönderilen örnek mesaj.

## AI destekli sohbet

Hayvan bakımı ve sahiplendirmeyle ilgili soru sorulabilmesi için Gemini entegrasyonu geliştirdim. Kullanıcı mesajı sohbet ekranından ASP.NET Core tarafına gönderiliyor. Sunucu model çağrısını yapıp yanıtı arayüze iletiyor.

![PetAdopt AI panelinde seçili ilana ait karşılama mesajı](screenshots/gemini-sohbet.png)

Sohbet paneli açıldığında karşılama metni seçili ilanın adını gösteriyor.

## Ekip çalışması

Projeyi ekip olarak Kanban tabanlı Agile çalışma düzeninde yürüttük. Geliştirme görevlerini Jira üzerinden takip ettik. [README](../README.md), uygulamanın genel kapsamını ve portföy için hazırladığım çalıştırılabilir örneği gösteriyor.
