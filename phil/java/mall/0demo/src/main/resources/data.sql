INSERT INTO learning_user(username, email) VALUES ('张三', 'zhang@example.com'), ('李四', 'li@example.com');
INSERT INTO learning_role(id, name) VALUES (1, 'reader'), (2, 'editor');
INSERT INTO user_role(user_id, role_id) VALUES (1, 1), (1, 2), (2, 1);
INSERT INTO account(id, balance) VALUES (1, 10000), (2, 10000);
