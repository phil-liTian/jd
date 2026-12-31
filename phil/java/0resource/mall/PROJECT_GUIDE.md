# Mall 电商系统 — 项目文档

> 基于 Spring Boot 2.7.5 + JDK 8 的全栈电商学习项目

---

## 目录

- [项目概览](#项目概览)
- [模块结构](#模块结构)
- [技术栈](#技术栈)
- [功能清单](#功能清单)
- [环境要求](#环境要求)
- [本地运行](#本地运行)
- [Docker 运行](#docker-运行)
- [接口文档](#接口文档)

---

## 项目概览

`mall` 是一个前后端分离的电商系统，包含**后台管理 API**、**用户端门店 API** 和**商品搜索服务**三个可运行的 Spring Boot 应用，以及三个共享库模块。

系统涵盖商品管理、订单管理、用户管理、营销活动、内容管理五大业务域，并集成支付宝支付、Elasticsearch 搜索、Mo储、RabbitMQ 延迟消息等能力。

---

## 模块结构

```
mall/
├── mall-common        # 共享工具库（响应封装、Redis、Swagger、AOP 日志）
├── mall-mbg           # MyBatis Generator 生成代码（76 个 Mapper + 实体）
├── mall-security      # Spring Security + JWT 认证/动态权限共享模块
├── mall-admin         # 后台管理 REST API（端口 8080）★ 可运行
├── mall-portal    REST API（端口 8085）★ 可运行
├── mall-search        # ES 商品搜索微服务（端口 8081）★ 可运行
└── mall-demo          # 框架演示应用（非生产）
```

### 模块依赖关系

```
mall-admin  ──┐
mall-portal ──┼──► mall-security ──► mall-common
mall-search ──┘         │
                         └──► mall-mbg ──► mall-common
```

---

## 技术栈

| 分类 | 技术 | 版本 |
|------|------|------|
| 核心框架 | Spring Boot | 2.7.5 |
| 语言 | Java | 1.8 |
| 安全认证 | Spring Security + JWT (jjwt) | 0.9.1 |
| ORM | MyBatis + MyBatis Generator | 3.5.10 / 1.4.1 |
| 主数据库 | MySQL | 5.7 |
| 连接池 | Druid | 1.2.14 |
| 缓存 | Redis | 7.0 |
| 文档数据库 | MongoDB | 5.0 |
| 搜索引擎 | Elasticsearch | 7.17.3 |
| 消息队列 | RabbitMQ (AMQP) | 3.9+ |
| 对象存储 | MinIO / 阿里云 OSS | 8.4.5 / 2.5.0 |
| 支付 | 支付宝 SDK | 4.38.61 |
| API 文档 | Springfox Swagger UI | 3.0.0 |
| 日志管道 | ELK (Logstash + Kibana) | 7.17.3 |
| 分页 | PageHelper | 5.3.2 |
| 工具库 | Hutool | 5.8.9 |
| 容器化 | Docker + Docker Compose | — |

---

## 功能清单

### mall-admin（后台管理，端口 8080）

#### 商品管理 (Pms)
- 商品 CRUD，批量上下架、审核、推荐、设置新品
- 品牌管理
- 商品分类树
- 商品属性与规格管理
- SKU 库存管理

#### 订单管理 (Oms)
- 订单列表、详情、发货、状态流转
- 退货申请处理（审核/拒绝）
- 退货原因配置
- 订单超时/自动取消参数设置
- 公司收货地址管理

#### 用户管理 (Ums)
- 管理员账号注册/登录/CRUD
- 角色管理（菜单权限 + 资源权限分配）
- 导航菜单管理
- API 资源分类管理（动态 RBAC 权限控制）
- 会员等级配置

#### 营销管理 (Sms)
- 优惠券创建与使用记录
- 限时秒杀活动（活动 → 场次 → 商品关联）
- 首页广告位管理
- 首页品牌精选
- 首页新品/推荐商品/专题管理

#### 内容管理 (Cms)
- 专题（Subject）CRUD
- 编辑精选区（PreferenceArea）管理

#### 文件上传
- MinIO 对象存储上传
- 阿里云 OSS 上传

---

### mall-portal（用户端，端口 8085）

#### 会员
- 注册、登录（JWT Token）
- 获取短信验证码、修改密码、刷新 Token
- 收货地址 CRUD

#### 首页
- 首页广告、品牌精选、专题、推荐商品、热门/新品聚合接口

#### 商品
- 商品详情页
- 商品分类树
- 品牌列表/详情

#### 购物车
- 添加/修改/删除/查看购物车

#### 订单
- 生成确认订单（含促销计算）
- 下单（自动触发延迟取消消息）
- 支付成功回调
- 订单列表/详情/取消/确认收货/删除
- 超时未付订单自动取消（RabbitMQ TTL 死信队列）

#### 退货
- 客户发起退货申请

#### 促销引擎
- 满减、梯度价格、限时秒杀、优惠券综合计算

#### 行为数据（MongoDB）
- 浏览历史记录
- 商品收藏/取消收藏
- 品牌关注/取消关注
- 可查询会员适用优惠券

#### 支付
- 支付宝沙箱支付发起与回调

---

### mall-search（搜索服务，端口 8081）

- 从 MySQL 全量导入商品数据到 Elasticsearch
- 商品单条 CRUD 同步
- 简单关键词搜索
- 高级搜索（按品牌/分类过滤 + 多维度排序：相关度 / 最新 / 销量 / 价格升降）
- 商品推荐（同类商品）
- 搜索相关信息聚合（品牌、分类、属性）

---

## 环境要求

### 运行 mall-admin（最小依赖）

| 服务 | 版本 | 默认地址 |
|------|------|----------|
| MySQL | 5.7 | `localhost:3306` 数据库 `mall` |
| Redis | 7.0 | `localhost:6379` |
| MinIO（可选） | 最新 | `localhost:9000` |

### 运行 mall-portal（额外需要）

| 服务 | 版本 | 默认地址 |
|------|------|----------|
| MongoDB | 5.0 | `localhost:27017` 数据库 `mall-port` |
| RabbitMQ | 3.9+ | `localhost:5672` vhost `/mall` 账号 `mall/mall` |

### 运行 mall-search（额外需要）

| 服务 | 版本 | 默认地址 |
|------|------|----------|
| Elasticsearch | 7.17.3 | `localhost:9200` |

---

## 本地运行

### 第一步：准备数据库

1. 启动 MySQL 5.7，创建数据库并导入 SQL 脚本：

```bash
mysql -uroot -proot -e "CREATE DATABASE mall CHARACTER SET utf8mb4;"
mysql -uroot -proot mall < document/sql/mall.sql
```

### 第二步：启动基础中间件

```bash
# Redis
redis-server

# RabbitMQ（portal 需要，创建 vhost 和用户）
rabbitmq-server
# 然后执行：
rabbitmqctl add_vhost /mall
rabbitmqctl add_user mall mall
rabbitmqctl set_permissions -p /mall mall ".*" ".*" ".*"

# MongoDB（portal 需要）
mongod --dbpath /data/db

# Elasticsearch 7.17.3（search 需要）
./bin/elasticsearch

# MinIO（admin 文件上传可选）
minio server /data/minio --console-address ":9001"
```

### 第三步：编译项目

```bash
cd /Users/litian.phil/phil/java/0resource/mall
mvn clean install -DskipTests
```

### 第四步：启动应用

**启动 mall-admin（后台管理）：**

```bash
cd mall-admin
mvn spring-boot:run -Dspring-boot.run.profiles=dev
# 或直接运行：com.macro.mall.MallAdminApplication
```

**启动 mall-portal（用户端）：**

```bash
cd mall-portal
mvn spring-boot:run -Dspring-boot.run.profiles=dev
# 或直接运行：com.macro.mall.portal.MallPortalApplication
```

**启动 mall-search（搜索服务）：**

```bash
cd mall-search
mvn spring-boot:run -Dspring-boot.run.profiles=dev
# 或直接运行：com.macro.mall.search.MallSearchApplication

# 启动后，导入商品数据到 Elasticsearch：
curl -X POST http://localhost:8081/esProduct/importAll
```

### 默认账号

| 服务 | 账号 | 密码 |
|------|------|------|
| MySQL | root | root |
| MinIO | minioadmin | minioadmin |
| RabbitMQ | mall | mall |
| mall-admin 管理员 | admin | macro123 |

---

## Docker 运行

### 第一步：启动所有基础设施

```bash
cd document/docker
docker-compose -f docker-compose-env.yml up -d
```

这会启动：MySQL、Redis、Nginx、RabbitMQ、Elasticsearch、Logstash、Kibana、MongoDB、MinIO。

### 第二步：构建应用镜像并启动

```bash
# 项目根目录
mvn clean package -DskipTests
docker-compose -f document/docker/docker-compose-app.yml up -d
```

### Docker 服务端口映射

| 服务 | 容器端口 | 宿主端口 |
|------|----------|----------|
| mall-admin | 8080 | 8080 |
| mall-portal | 8085 | 8085 |
| mall-search | 8081 | 8081 |
| MySQL | 3306 | 3306 |
| Redis | 6379 | 6379 |
| MongoDB | 27017 | 27017 |
| RabbitMQ | 5672/15672 | 5672/15672 |
| Elasticsearch | 9200 | 9200 |
| Kibana | 5601 | 5601 |
| MinIO | 9000/9001 | 9000/9001 |

---

## 接口文档

服务启动后访问 Swagger UI：

| 服务 | Swagger 地址 |
|------|-------------|
| mall-admin | http://localhost:8080/swagger-ui/ |
| mall-portal | http://localhost:8085/swagger-ui/ |
| mall-search | http://localhost:8081/swagger-ui/ |

Postman 集合文件位于 `document/postman/` 目录。

---

## 配置说明

所有配置使用 `application.yml` + `application-dev.yml`（开发）/ `application-prod.yml`（生产）的 Profile 分离方式。

默认激活 `dev` Profile，关键配置项：

| 配置项 | 位置 | 说明 |
|--------|------|------|
| JWT 密钥 | `application.yml` → `secure.jwt.secret` | admin: `mall-admin-secret`，portal: `mall-portal-secret` |
| JWT 有效期 | `application.yml` | 7 天，30 分钟内可刷新 |
| 白名单 URL | `application.yml` → `secure.ignored.urls` | 无需登录可访问的接口 |
| 验证码 TTL | portal `application.yml` | 90 秒 |
| 订单取消延迟队列 | portal RabbitMQ | `mall.order.direct.ttl` → `mall.order.direct` 死信路由 |

---

> 本项目 `master` 分支对应 **Spring Boot 2.7 + JDK 8**，`dev-v3` 分支对应 **Spring Boot 3.2 + JDK 17**。
