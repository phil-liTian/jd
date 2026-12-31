-- 日期函数改范围；前导模糊改等值必须符合业务语义。
EXPLAIN SELECT id FROM lab_order WHERE YEAR(create_time)=2026;
EXPLAIN SELECT id FROM lab_order WHERE create_time>='2026-01-01' AND create_time<'2027-01-01';
EXPLAIN SELECT id FROM lab_order WHERE status LIKE '%AID';
EXPLAIN SELECT id FROM lab_order WHERE status='PAID';
-- 隐式转换：字符列用同类型参数，避免 status=123 触发数字比较。
EXPLAIN SELECT id FROM lab_order WHERE status=123;
EXPLAIN SELECT id FROM lab_order WHERE status='PAID';
EXPLAIN SELECT * FROM lab_order ORDER BY id LIMIT 5 OFFSET 1500;
EXPLAIN SELECT * FROM lab_order WHERE id>1500 ORDER BY id LIMIT 5;
EXPLAIN SELECT * FROM lab_order WHERE user_id=3 OR amount_cents=100;
EXPLAIN SELECT * FROM lab_order WHERE user_id=3 UNION SELECT * FROM lab_order WHERE amount_cents=100;
-- 检查 type/key/rows/filtered/Extra，OR/范围/函数并非无条件让所有索引失效。
