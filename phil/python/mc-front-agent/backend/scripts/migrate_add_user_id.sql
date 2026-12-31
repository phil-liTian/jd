-- 将 diagnosis_sessions.user_id 从 UUID+FK 迁移为 VARCHAR(128) 存 MallCoo ID
-- 如果之前已执行过旧版本（UUID + FK），按顺序执行：

-- 1. 删除旧列（含 FK 约束）
ALTER TABLE diagnosis_sessions DROP COLUMN IF EXISTS user_id;

-- 2. 添加新列（纯字符串，无 FK）
ALTER TABLE diagnosis_sessions
    ADD COLUMN user_id VARCHAR(128);

-- 3. 建索引
CREATE INDEX IF NOT EXISTS idx_diagnosis_sessions_user_id
    ON diagnosis_sessions (user_id);