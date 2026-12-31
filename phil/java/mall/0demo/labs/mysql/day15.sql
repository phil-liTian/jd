-- 在 learning 数据库执行；Java Day15 live 会首次创建并填充 lab_order 与 lab_order_item。
SELECT o.id, i.product, i.quantity FROM lab_order o JOIN lab_order_item i ON i.order_id=o.id ORDER BY o.id;
SELECT user_id, COUNT(*) AS orders, SUM(amount_cents) AS total FROM lab_order GROUP BY user_id ORDER BY total DESC;
SELECT id FROM lab_order WHERE id IN (SELECT order_id FROM lab_order_item);
-- offset 深分页与游标分页：游标适合下一页，不支持任意页号跳转。
EXPLAIN SELECT id FROM lab_order ORDER BY id LIMIT 5 OFFSET 1500;
EXPLAIN SELECT id FROM lab_order WHERE id>1500 ORDER BY id LIMIT 5;
