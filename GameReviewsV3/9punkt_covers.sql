-- ============================================================================
-- Обложки игр. Выполнять в той же базе, к которой подключается приложение.
-- (Приложение само добавляет колонку при запуске, но можно и вручную.)
-- ============================================================================

-- 1. Колонка для ссылки/имени файла обложки
ALTER TABLE games ADD COLUMN IF NOT EXISTS cover_url TEXT;

-- 2. Одна обложка вручную: ссылка на картинку ИЛИ имя файла из папки Covers
UPDATE games SET cover_url = 'https://example.com/terraria.jpg' WHERE title = 'Terraria';
UPDATE games SET cover_url = 'hollow_knight.jpg'               WHERE title = 'Hollow Knight';

-- 3. Сразу много обложек из Steam (по Steam AppID — число в адресе магазина
--    store.steampowered.com/app/<AppID>/...). Вертикальная обложка 600x900.
--    ВАЖНО: ссылки я проверить не мог. Если у игры нет такой картинки, в приложении
--    просто будет заглушка с буквой, ошибки не будет.
UPDATE games g
SET cover_url = 'https://cdn.cloudflare.steamstatic.com/steam/apps/' || v.appid || '/library_600x900.jpg'
FROM (VALUES
    ('Terraria',            105600),
    ('Hollow Knight',       367520),
    ('Dead Cells',          588650),
    ('Cuphead',             268910),
    ('Hades',              1145360),
    ('Slay the Spire',      646570),
    ('Stray',              1332010),
    ('Outer Wilds',         753640),
    ('Cyberpunk 2077',     1091500),
    ('Counter-Strike 2',      730),
    ('Team Fortress 2',       440),
    ('Risk of Rain 2',      632360),
    ('DOOM Eternal',        782330),
    ('Enter the Gungeon',   311690),
    ('Vampire Survivors',  1794680),
    ('Fallout: New Vegas',   22380),
    ('ULTRAKILL',          1229490),
    ('Katana ZERO',         460950),
    ('Brotato',            1942280),
    ('Deep Rock Galactic',  548430),
    ('Inscryption',        1092790)
) AS v(title, appid)
WHERE g.title = v.title;

-- 4. Убрать обложку (вернётся заглушка)
-- UPDATE games SET cover_url = NULL WHERE title = 'Terraria';

-- 5. Проверка: у каких игр обложка задана
SELECT id, title, cover_url FROM games WHERE cover_url IS NOT NULL ORDER BY title;
