# 数据库表设计（MySQL）

> IM 聊天应用后端。建模决策：**单聊/群聊分开**、**群不分频道**。
> 引擎 InnoDB，字符集 utf8mb4，主键统一 `bigint unsigned auto_increment`。

## 表一览

| 表名 | 说明 |
|------|------|
| `user` | 用户 |
| `friendship` | 好友关系 |
| `friend_request` | 好友申请 |
| `group_info` | 群组 |
| `group_member` | 群成员 |
| `single_message` | 单聊消息 |
| `group_message` | 群聊消息 |
| `attachment` | 图片/文件附件 |

---

## user 用户

```sql
CREATE TABLE user (
  id          BIGINT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
  username    VARCHAR(32)  NOT NULL COMMENT '登录名/唯一',
  tag         CHAR(4)      NOT NULL COMMENT '识别码 #0000，配合 username 显示',
  nickname    VARCHAR(64)  NOT NULL COMMENT '昵称',
  password    VARCHAR(100) NOT NULL COMMENT 'BCrypt 哈希',
  avatar      VARCHAR(255)          COMMENT '头像 URL',
  status      TINYINT      NOT NULL DEFAULT 0 COMMENT '0离线 1在线',
  created_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uk_username_tag (username, tag)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='用户';
```

## friendship 好友关系

```sql
CREATE TABLE friendship (
  id          BIGINT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
  user_id     BIGINT UNSIGNED NOT NULL,
  friend_id   BIGINT UNSIGNED NOT NULL,
  remark      VARCHAR(64) COMMENT '好友备注名',
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uk_user_friend (user_id, friend_id),
  KEY idx_user (user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='好友关系（双向存两条）';
```
> A 加 B 为好友，插入 (A,B) 和 (B,A) 两条，查询自己好友列表只查 `user_id=自己`。

## friend_request 好友申请

```sql
CREATE TABLE friend_request (
  id          BIGINT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
  from_id     BIGINT UNSIGNED NOT NULL COMMENT '申请人',
  to_id       BIGINT UNSIGNED NOT NULL COMMENT '被申请人',
  message     VARCHAR(128) COMMENT '验证消息',
  status      TINYINT NOT NULL DEFAULT 0 COMMENT '0待处理 1同意 2拒绝',
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY idx_to_status (to_id, status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='好友申请';
```

## group_info 群组

```sql
CREATE TABLE group_info (
  id          BIGINT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
  name        VARCHAR(64)  NOT NULL COMMENT '群名称',
  avatar      VARCHAR(255) COMMENT '群头像',
  owner_id    BIGINT UNSIGNED NOT NULL COMMENT '群主',
  notice      VARCHAR(512) COMMENT '群公告',
  invite_code VARCHAR(16)  COMMENT '邀请码',
  member_count INT NOT NULL DEFAULT 0 COMMENT '成员数冗余',
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uk_invite (invite_code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='群组';
```

## group_member 群成员

```sql
CREATE TABLE group_member (
  id          BIGINT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
  group_id    BIGINT UNSIGNED NOT NULL,
  user_id     BIGINT UNSIGNED NOT NULL,
  role        TINYINT NOT NULL DEFAULT 0 COMMENT '0成员 1管理员 2群主',
  nickname    VARCHAR(64) COMMENT '群内昵称',
  joined_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uk_group_user (group_id, user_id),
  KEY idx_user (user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='群成员';
```

## single_message 单聊消息

```sql
CREATE TABLE single_message (
  id          BIGINT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
  sender_id   BIGINT UNSIGNED NOT NULL,
  receiver_id BIGINT UNSIGNED NOT NULL,
  type        TINYINT NOT NULL DEFAULT 1 COMMENT '1文本 2图片 3文件 4语音',
  content     TEXT COMMENT '文本内容；非文本时为空，见 attachment',
  is_read     TINYINT NOT NULL DEFAULT 0 COMMENT '0未读 1已读',
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY idx_pair_time (sender_id, receiver_id, created_at),
  KEY idx_receiver_read (receiver_id, is_read)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='单聊消息';
```

## group_message 群聊消息

```sql
CREATE TABLE group_message (
  id          BIGINT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
  group_id    BIGINT UNSIGNED NOT NULL,
  sender_id   BIGINT UNSIGNED NOT NULL,
  type        TINYINT NOT NULL DEFAULT 1 COMMENT '1文本 2图片 3文件 4语音',
  content     TEXT COMMENT '文本内容；非文本时为空，见 attachment',
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY idx_group_time (group_id, created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='群聊消息';
```
> 群消息已读状态另设计（如 last_read_id 存 group_member），此阶段先不做。

## attachment 附件（图片/文件/语音）

```sql
CREATE TABLE attachment (
  id          BIGINT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
  msg_source  TINYINT NOT NULL COMMENT '1单聊 2群聊',
  msg_id      BIGINT UNSIGNED NOT NULL COMMENT '关联消息 id',
  file_name   VARCHAR(255) NOT NULL COMMENT '原始文件名',
  file_url    VARCHAR(512) NOT NULL COMMENT '存储 URL',
  file_size   BIGINT NOT NULL COMMENT '字节',
  mime_type   VARCHAR(128) COMMENT 'MIME 类型',
  width       INT COMMENT '图片宽',
  height      INT COMMENT '图片高',
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY idx_source_msg (msg_source, msg_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='消息附件';
```
> 附件与消息分离：一条消息可挂多个附件；`msg_source` 区分挂在单聊还是群聊消息上。

---

## 关系图

```
user ──< friendship >── user
user ──< friend_request >── user
user ──< group_member >── group_info
group_info ──< group_message
user ──< single_message
single_message / group_message ──< attachment
```

## 说明与取舍

- **未加外键约束**：ponytail 简化，靠应用层保证一致性；IM 高并发写场景外键是负担。上生产如需强一致再补。
- **好友双向存两条**：查好友列表无需 OR 条件，走单列索引更快。
- **消息不做物理删除**：如需撤回/删除，后续加 `deleted` 字段软删，本阶段未加。
- **会话列表**：由消息表按对端/群聚合得出，暂不建独立 conversation 表；若列表查询成为瓶颈，再加冗余会话表。
