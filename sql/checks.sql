-- SQL-01: İlanın sahibi.
SELECT l.id, l.title, u.display_name AS owner
FROM listings AS l
JOIN users AS u ON u.id = l.owner_id
WHERE l.id = 1;

-- SQL-02: İlanı olmayan kullanıcıları da sayımda göster.
SELECT u.id, u.display_name, COUNT(l.id) AS listing_count
FROM users AS u
LEFT JOIN listings AS l ON l.owner_id = u.id
GROUP BY u.id, u.display_name
ORDER BY u.id;

-- SQL-03: Başlık değişikliğini doğrula ve örnek veriyi geri al.
BEGIN TRANSACTION;
UPDATE listings
SET title = 'Misket için yeni yuva'
WHERE id = 1 AND owner_id = 1;

SELECT id, title
FROM listings
WHERE id = 1;
ROLLBACK;
