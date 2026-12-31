CREATE DATABASE IF NOT EXISTS springboot_demo
    DEFAULT CHARACTER SET utf8mb4
    DEFAULT COLLATE utf8mb4_unicode_ci;

USE springboot_demo;

CREATE TABLE IF NOT EXISTS user (
    id         BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键',
    username   VARCHAR(50)  NOT NULL                COMMENT '用户名',
    email      VARCHAR(100) NOT NULL                COMMENT '邮箱',
    phone      VARCHAR(20)                          COMMENT '手机号',
    age        INT                                  COMMENT '年龄',
    created_at DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP           COMMENT '创建时间',
    updated_at DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
                                     ON UPDATE CURRENT_TIMESTAMP         COMMENT '更新时间',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='用户表';

-- 悲观锁多表演示：账户表
CREATE TABLE IF NOT EXISTS account (
    id      BIGINT         NOT NULL AUTO_INCREMENT COMMENT '主键',
    name    VARCHAR(50)    NOT NULL                COMMENT '账户名',
    balance DECIMAL(15, 2) NOT NULL DEFAULT 0      COMMENT '余额',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='账户表';

-- 悲观锁多表演示：转账记录表
CREATE TABLE IF NOT EXISTS transfer_record (
    id         BIGINT         NOT NULL AUTO_INCREMENT COMMENT '主键',
    from_id    BIGINT         NOT NULL                COMMENT '付款账户',
    to_id      BIGINT         NOT NULL                COMMENT '收款账户',
    amount     DECIMAL(15, 2) NOT NULL                COMMENT '转账金额',
    created_at DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='转账记录表';

-- 初始化两个账户（幂等，重复执行安全）
INSERT INTO account (id, name, balance) VALUES (1, 'Alice', 1000.00), (2, 'Bob', 1000.00)
    ON DUPLICATE KEY UPDATE name = VALUES(name);

-- 乐观锁演示：商品表
CREATE TABLE IF NOT EXISTS product (
    id      BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键',
    name    VARCHAR(50) NOT NULL                COMMENT '商品名',
    stock   INT         NOT NULL DEFAULT 0      COMMENT '库存',
    version INT         NOT NULL DEFAULT 0      COMMENT '乐观锁版本号',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='商品表（乐观锁演示）';

-- 初始化演示商品（幂等）
INSERT INTO product (id, name, stock, version) VALUES (1, 'DemoItem', 100, 0)
    ON DUPLICATE KEY UPDATE name = VALUES(name);

-- 动态 SQL 演示：员工表
CREATE TABLE IF NOT EXISTS employee (
    id         BIGINT         NOT NULL AUTO_INCREMENT COMMENT '主键',
    name       VARCHAR(50)    NOT NULL                COMMENT '姓名',
    department VARCHAR(50)                            COMMENT '部门',
    position   VARCHAR(50)                            COMMENT '职位',
    salary     DECIMAL(10,2)                          COMMENT '薪资',
    age        INT                                    COMMENT '年龄',
    status     TINYINT        NOT NULL DEFAULT 1      COMMENT '1=在职 0=离职',
    created_at DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP           COMMENT '创建时间',
    updated_at DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP
                                       ON UPDATE CURRENT_TIMESTAMP         COMMENT '更新时间',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='员工表（动态SQL演示）';

-- 初始化演示数据（幂等）
INSERT INTO employee (id, name, department, position, salary, age, status) VALUES
    (1, '张三', '技术部', '工程师', 15000.00, 28, 1),
    (2, '李四', '技术部', '高级工程师', 25000.00, 32, 1),
    (3, '王五', '产品部', '产品经理', 20000.00, 30, 1),
    (4, '赵六', '技术部', '工程师', 12000.00, 25, 0),
    (5, '钱七', '运营部', '运营专员', 10000.00, 26, 1)
ON DUPLICATE KEY UPDATE name = VALUES(name);

-- resultMap 一对一演示：员工简历表
CREATE TABLE IF NOT EXISTS resume (
    id          BIGINT        NOT NULL AUTO_INCREMENT COMMENT '主键',
    employee_id BIGINT        NOT NULL UNIQUE         COMMENT '员工ID（一对一）',
    education   VARCHAR(100)                          COMMENT '最高学历',
    school      VARCHAR(100)                          COMMENT '毕业院校',
    summary     VARCHAR(500)                          COMMENT '个人简介',
    created_at  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='员工简历表（resultMap 一对一演示）';

INSERT INTO resume (id, employee_id, education, school, summary) VALUES
    (1, 1, '本科', '北京大学', '5年Java开发经验，擅长分布式系统'),
    (2, 2, '硕士', '清华大学', '8年后端开发经验，深耕高并发架构'),
    (3, 3, '本科', '复旦大学', '6年产品经验，主导过多个B端产品')
ON DUPLICATE KEY UPDATE employee_id = VALUES(employee_id);

-- resultMap 一对多演示：员工项目经历表
CREATE TABLE IF NOT EXISTS employee_project (
    id          BIGINT        NOT NULL AUTO_INCREMENT COMMENT '主键',
    employee_id BIGINT        NOT NULL                COMMENT '员工ID（一对多）',
    name        VARCHAR(100)  NOT NULL                COMMENT '项目名称',
    role        VARCHAR(50)                           COMMENT '担任角色',
    start_year  INT                                   COMMENT '开始年份',
    end_year    INT                                   COMMENT '结束年份',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='员工项目经历表（resultMap 一对多演示）';

INSERT INTO employee_project (id, employee_id, name, role, start_year, end_year) VALUES
    (1, 1, '电商平台重构', '后端开发', 2021, 2022),
    (2, 1, '支付系统升级', '技术负责人', 2023, 2024),
    (3, 2, '微服务拆分', '架构师', 2020, 2021),
    (4, 2, '实时推荐系统', '后端开发', 2022, 2023),
    (5, 2, '数据中台建设', '技术负责人', 2023, 2024),
    (6, 3, 'B端SaaS产品', '产品经理', 2021, 2023)
ON DUPLICATE KEY UPDATE employee_id = VALUES(employee_id);

-- MQ 业务落库演示：订单表
CREATE TABLE IF NOT EXISTS `order` (
    id         BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键',
    order_id   VARCHAR(64)  NOT NULL                COMMENT '业务订单号',
    amount     DECIMAL(10,2) NOT NULL               COMMENT '订单金额',
    status     VARCHAR(20)  NOT NULL DEFAULT 'CREATED' COMMENT '订单状态',
    source     VARCHAR(20)  NOT NULL DEFAULT 'MQ'   COMMENT '来源（MQ 队列名）',
    created_at DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
    PRIMARY KEY (id),
    UNIQUE KEY uk_order_id (order_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='订单表（MQ 消费落库演示）';
