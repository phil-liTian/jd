// Package db 提供数据库初始化与迁移功能（使用 MySQL）
package db

import (
	"database/sql"
	"log"

	_ "github.com/go-sql-driver/mysql" // MySQL 驱动
)

var DB *sql.DB

// Init 初始化数据库连接并执行建表迁移
func Init(dsn string) {
	var err error
	DB, err = sql.Open("mysql", dsn)
	if err != nil {
		log.Fatalf("打开数据库失败: %v", err)
	}
	if err = DB.Ping(); err != nil {
		log.Fatalf("数据库连接失败: %v", err)
	}
	migrate()
}

// migrate 执行 DDL，幂等建表
func migrate() {
	ddls := []string{
		// 用户表
		`CREATE TABLE IF NOT EXISTS users (
			uid         VARCHAR(64)  NOT NULL,
			username    VARCHAR(64)  NOT NULL UNIQUE,
			name        VARCHAR(64)  NOT NULL,
			phone       VARCHAR(32)  NOT NULL DEFAULT '',
			password    VARCHAR(255) NOT NULL,
			avatar      VARCHAR(512) NOT NULL DEFAULT '',
			created_at  BIGINT       NOT NULL,
			PRIMARY KEY (uid)
		) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4`,
		// 好友关系表（双向各存一条）
		`CREATE TABLE IF NOT EXISTS friends (
			uid         VARCHAR(64) NOT NULL,
			friend_uid  VARCHAR(64) NOT NULL,
			remark      VARCHAR(128) NOT NULL DEFAULT '',
			created_at  BIGINT      NOT NULL,
			PRIMARY KEY (uid, friend_uid)
		) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4`,
		// 好友申请表
		`CREATE TABLE IF NOT EXISTS friend_requests (
			id          BIGINT      NOT NULL AUTO_INCREMENT,
			from_uid    VARCHAR(64) NOT NULL,
			to_uid      VARCHAR(64) NOT NULL,
			status      TINYINT     NOT NULL DEFAULT 0,
			created_at  BIGINT      NOT NULL,
			PRIMARY KEY (id)
		) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4`,
		// 消息表
		`CREATE TABLE IF NOT EXISTS messages (
			id           BIGINT      NOT NULL AUTO_INCREMENT,
			from_uid     VARCHAR(64) NOT NULL,
			channel_id   VARCHAR(64) NOT NULL,
			channel_type TINYINT     NOT NULL DEFAULT 1,
			content      TEXT        NOT NULL,
			type         TINYINT     NOT NULL DEFAULT 1,
			created_at   BIGINT      NOT NULL,
			PRIMARY KEY (id)
		) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4`,
	}
	for _, ddl := range ddls {
		if _, err := DB.Exec(ddl); err != nil {
			log.Fatalf("数据库迁移失败: %v\nSQL: %s", err, ddl)
		}
	}
}
