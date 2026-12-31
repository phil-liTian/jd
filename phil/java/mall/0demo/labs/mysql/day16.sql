-- 先运行 day16 live 建立 idx_lab_user_status_time(user_id,status,create_time)。
SHOW INDEX FROM lab_order;
EXPLAIN SELECT user_id,status,create_time FROM lab_order WHERE user_id=3 AND status='PAID' ORDER BY create_time;
EXPLAIN SELECT amount_cents FROM lab_order WHERE user_id=3 AND status='PAID';
EXPLAIN SELECT id FROM lab_order WHERE status='PAID';
-- InnoDB 二级索引叶子包含主键；只查索引字段可能覆盖，不需要回主键索引取整行。
