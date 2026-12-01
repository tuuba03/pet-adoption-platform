# SQLite doğrulamaları

Sentetik kullanıcı ve ilan verileriyle üç SQL sorgusu. Örnekteki veritabanı, portföydeki demo API’den bağımsız olarak bellekte oluşturulur.

SQLite komut satırını repo kökünde aç ve dosyaları sırayla yükle:

```text
sqlite3 :memory:
.headers on
.mode column
.read sql/schema.sql
.read sql/seed.sql
.read sql/checks.sql
.quit
```

| Kontrol | Beklenen sonuç |
|---|---|
| SQL-01 — İlan sahibi | 1 numaralı ilan, Örnek Kullanıcı A ile eşleşir. |
| SQL-02 — Kullanıcı başına ilan sayısı | A için 2, B için 1, C için 0. |
| SQL-03 — Güncellenen başlık | 1 numaralı ilanın başlığı sorguda `Misket için yeni yuva` olur. İşlem sonunda başlık geri alınır. |
