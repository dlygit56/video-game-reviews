-- Удаление игр без обложки (45 игр, id взяты из вывода download_covers.py).
-- Выполнять в базе game_reviews. Сначала сделайте бэкап!
--
-- Шаг 1. Посмотреть, что будет удалено (ничего не меняет):
SELECT id, title
FROM games
WHERE id IN (1,3,5,6,7,8,9,10,13,21,22,23,24,25,26,29,44,47,53,54,56,59,60,61,62,63,64,
             92,108,111,125,126,135,155,156,159,182,234,235,289,290,308,317,318,325)
ORDER BY id;   -- должно быть 45 строк

-- Шаг 2. Само удаление. Всё в одной транзакции: либо удалится всё, либо ничего.
BEGIN;

CREATE TEMP TABLE _del_games (id BIGINT PRIMARY KEY) ON COMMIT DROP;
INSERT INTO _del_games (id) VALUES
 (1),(3),(5),(6),(7),(8),(9),(10),(13),(21),(22),(23),(24),(25),(26),(29),(44),(47),(53),(54),
 (56),(59),(60),(61),(62),(63),(64),(92),(108),(111),(125),(126),(135),(155),(156),(159),(182),
 (234),(235),(289),(290),(308),(317),(318),(325);

-- Сначала зависимые данные (порядок важен, даже если в схеме есть ON DELETE CASCADE — так надёжнее)
DELETE FROM review_views WHERE review_id IN (SELECT id FROM reviews WHERE game_id IN (SELECT id FROM _del_games));
DELETE FROM ratings      WHERE review_id IN (SELECT id FROM reviews WHERE game_id IN (SELECT id FROM _del_games));
DELETE FROM reviews      WHERE game_id   IN (SELECT id FROM _del_games);
DELETE FROM game_genres  WHERE game_id   IN (SELECT id FROM _del_games);
DELETE FROM games        WHERE id        IN (SELECT id FROM _del_games);

COMMIT;

-- Шаг 3. Проверка
SELECT count(*) AS games_left FROM games;           -- было 339, должно стать 294
SELECT count(*) AS reviews_left FROM reviews;
SELECT count(*) AS games_without_reviews FROM games g
WHERE NOT EXISTS (SELECT 1 FROM reviews r WHERE r.game_id = g.id);

-- ВАЖНО: id оставшихся игр НЕ перенумеровываем: файлы обложек называются по id (Covers\<id>.jpg).
