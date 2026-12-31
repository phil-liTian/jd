-- 在两个独立mysql终端执行，Java Day18 live 先建 lab_account。
-- 会话A：
SET SESSION TRANSACTION ISOLATION LEVEL REPEATABLE READ;
START TRANSACTION;
SELECT balance FROM lab_account WHERE id=1;
-- 会话B：UPDATE lab_account SET balance=balance-100 WHERE id=1; COMMIT;
-- 会话A：普通读可保持快照；锁定读是当前读。
SELECT balance FROM lab_account WHERE id=1;
SELECT balance FROM lab_account WHERE id=1 FOR UPDATE;
ROLLBACK;

-- 无索引过滤的范围锁实验：lab_order.status无索引时，RR下扫描可能锁住大量记录。
-- 如果先做过Day17，先SHOW INDEX确认；在独立新建表上实验，避免删除已有索引。
CREATE TABLE IF NOT EXISTS lab_lock_range (id BIGINT PRIMARY KEY, flag INT NOT NULL);
INSERT IGNORE INTO lab_lock_range VALUES (1,1),(2,2),(3,3);
-- 会话A：START TRANSACTION; UPDATE lab_lock_range SET flag=10 WHERE flag=1;
-- 会话B：SET innodb_lock_wait_timeout=2; UPDATE lab_lock_range SET flag=20 WHERE id=2;
-- 会话B可能超时；会话A ROLLBACK后恢复。实际范围依赖隔离级别/访问路径，非永久表锁。
-- 建索引后重新实验：CREATE INDEX idx_lab_flag ON lab_lock_range(flag);
-- 死锁：A先锁id1，B先锁id2，A再锁id2，B再锁id1；观察回滚受害者。
SHOW ENGINE INNODB STATUS;
