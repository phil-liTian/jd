-- 初始化后台用户。明文密码仅作记录，生产环境请勿保留本文件注释里的明文。
-- admin  / Admin@123  -> admin
-- editor / Editor@123 -> editor
-- viewer / Viewer@123 -> viewer
-- phil   / 123456     -> viewer

CREATE EXTENSION IF NOT EXISTS pgcrypto;

INSERT INTO users (id, username, password_hash, role, is_active, created_at, updated_at)
VALUES
  (gen_random_uuid(), 'admin',  '$2b$12$a579TkRLMRDthRZYM9ea5eTPgY7HTsBSWkc6wCt5adNnTRA8rtmoG', 'admin',  TRUE, NOW(), NOW()),
  (gen_random_uuid(), 'editor', '$2b$12$QtPMKA9WbF0EScfXMkwHWuWljv3Uk0ZW9K.9O2p0aqKWH9QSM1pA.', 'editor', TRUE, NOW(), NOW()),
  (gen_random_uuid(), 'viewer', '$2b$12$yBtGpS.XWOy9UJRSrfU6yOzwdcmQ1CuNUbGUqIKEEO.To.MQnMC1K', 'viewer', TRUE, NOW(), NOW()),
  (gen_random_uuid(), 'phil',   '$2b$12$dhTCoLZZDVdaGTmIYkKkwegAW/r6xPeU5CVNYdbkEolMHR9tcgYFe', 'viewer', TRUE, NOW(), NOW())
ON CONFLICT (username) DO NOTHING;
