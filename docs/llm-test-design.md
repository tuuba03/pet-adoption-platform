# LLM destekli test tasarımı

Bu örnekte ChatGPT, portföydeki sentetik ilan verileriyle çalışan tür filtresi için sınır durumları önermek üzere kullanıldı.

## Örnek istem

> Bir sahiplendirme ilanı API’sinde `species` isteğe bağlıdır. Tanınan türler `cat` ve `dog`. Baş ve sondaki boşluklar yok sayılır. Karşılaştırma büyük ve küçük harfe duyarsızdır. Boş filtre tüm ilanları, eşleşmesiz filtre boş bir liste döndürür. Yalnızca sentetik örnek değerler kullanarak üç ayrı sınır durumu ve beklenen HTTP durumunu öner.

## Seçilen senaryolar

| Önerilen girdi | Kabul kriterine göre beklenen davranış | Koleksiyon |
|---|---|---|
| URL kodlamasıyla iki yanında boşluk olan `CaT` | `200`, yalnızca iki kedi ilanı | API-05 |
| Tanınmayan `unknown` | `200`, boş JSON listesi | API-06 |
| Yalnızca URL kodlanmış boşluk | `200`, üç ilanın tamamı | API-07 |

Beklenen sonuçlar kabul kriterine ve demo verisine göre kontrol edildi. Üç öneri Postman istek ve doğrulamalarına dönüştürüldü. Sonuçları [koşum tablosunda](testing.md#koşum-sonuçları) bulabilirsin.
