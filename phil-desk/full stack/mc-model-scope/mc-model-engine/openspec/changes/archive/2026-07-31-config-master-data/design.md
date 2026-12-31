## Context

识别模型能力引擎从零搭建，本变更为配置主数据域的第一期。项目已有 Maven 多模块骨架（common/pojo/enums/service/mp/task，Java 17 + Spring Boot 3.x），common 模块已有 BizResultUtil、Opt、AsyncUtil、BaseEntityUtil 等基础工具与 BizStatusEnum/CodeEnum 枚举。本变更在现有骨架上填充 mp 模块的配置管理能力。

数据模型见 README §10（9 集合中的 7 个配置集合），利用 MongoDB 嵌入式数组合并三对 1:N 关联表（capability.field_codes、route.fields、plan.routes）。通用审计列（create_time/update_time/creator_id/creator/updator_id/updator/biz_status）已在 mc-common-entity 与 mc-mongodb-repository 基础设施中约定。

## Goals / Non-Goals

**Goals:**
- 7 个配置集合实体 + Repository + Service + Controller + MapStruct 全链路落地
- 配置实体状态流转的约束校验（每能力域仅一上线模板、默认方案唯一、每商场仅 1 生效订阅、测试方案约束）
- 统一变更日志自动记录全实体变更
- 配置变更联动 Redis 缓存清理（mall_plan/plan_routing）
- 复用现有 mc-mongodb-repository（BaseRepository + generateNormalQuery + AuthRepUtil.buildUpdate）与项目规范

**Non-Goals:**
- 识别网关调用链路（路由解析运行时、Spring AI 调用、识别记录落库）→ inference-gateway change
- 双层限流令牌桶、幂等去重 SETNX、双层超时 → rate-limit-and-idempotent change
- 识别记录集合（m_recognition_metadata*）实体 → inference-gateway change
- Redis 缓存写入与读取（路由解析运行时缓存）→ inference-gateway change；本变更只做失效清理
- 评估任务（task 模块）→ 后续 change
- 前端（mc-model-web）→ 本次后端范围不含

## Decisions

### 决策1：实体嵌入数组而非关联表
**选择**：capability.field_codes、route.fields、plan.routes 用嵌入式数组，不建关联表。
**理由**：README §10 明确要求利用 MongoDB 嵌套文档合并三对 1:N 关联表，减少集合数与跨集合查询；路由解析时一次读取即可获得完整路由明细，无需 join。
**备选**：独立关联表（model_engine_capability_field 等）——查询更规范但增加 3 个集合与跨集合 join 成本，与 README 设计相悖，放弃。

### 决策2：version 的 capability_ids/field_codes 用原生数组存储
**选择**：capability_ids 字段类型为 `List<Long>`、field_codes 字段类型为 `List<Integer>`，存 MongoDB 原生数组而非 JSON 字符串。
**理由**：原生数组允许 MongoDB 用 `$in`/`.is()` 直接按 capability_id 筛选版本（路由解析与分页查询均需此能力），避免 JSON 字符串无法走原生查询、需 Java 层反序列化过滤的性能隐患；与 capability.field_codes（已为 `List<Integer>`）类型一致。
**备选**：String(JSON)——README §10.3 原标注类型，但无法原生查询且与 capability.field_codes 不一致，放弃。回写 README §10.3 同步修正。

### 决策3：变更日志通过 Service 层显式调用而非 AOP 切面
**选择**：在各配置 Service 的变更方法内显式调用 ChangeLogService.record(...)，不使用 AOP 自动切面。
**理由**：变更日志需精确捕获 before/after 快照与 changed_fields，AOP 切面难以可靠提取这些语义化字段（尤其 Update 操作的 diff）；显式调用可精确控制记录时机与内容，符合 quality-guidelines 的"不引入超出任务所需的抽象"。
**备选**：AOP 注解切面——更自动化但快照提取脆弱、调试困难，放弃。

### 决策4：缓存清理用 mp-core 现有 RedisTemplate 显式删除
**选择**：配置变更后直接 `redisTemplate.delete(key)` 删除缓存 key，不引入消息总线或事件发布。
**理由**：mp 模块已有 RedisTemplate（配置中心连接池已就绪，见 c5e35c7 提交）；缓存写入方在 service 模块（inference-gateway change），但 key 删除是幂等的——不存在也不报错；简单直接。
**备选**：Spring 事件 + 监听者——过度设计，单进程内直接调用即可，放弃。

### 决策5：状态流转校验在 Service 层 Early Return
**选择**：状态流转前置条件校验（如"能力域已有上线模板时拒绝上线"）用卫语句在 Service 方法开头判断，BizResult.fail 返回。
**理由**：符合 error-handling.md 的 Early Return 规范与 BizResult 透传约定；Controller 只调 Service 不含业务逻辑。
**备选**：状态机框架（如 Spring StateMachine）——配置域状态简单（2-4 态），引入框架属过度设计，放弃。

### 决策6：权限常量集中定义
**选择**：README §17 的 12 个权限码集中定义在 model-engine-mp-host 的权限常量类中，Controller 接口标注对应权限。
**理由**：与现有 mc-mpuser-auth-filter 集成方式一致；集中定义便于审计与前端对接。

## Risks / Trade-offs

- **[缓存清理与识别飞行中请求竞态]** → 配置变更清缓存后，飞行中识别请求可能用旧路由快照完成；README §14.4 已明确策略为"允许飞行中请求完成（最终一致性）"，本变更只负责清缓存，不回滚飞行请求。可接受。
- **[嵌入式数组体积膨胀]** → 若单能力域 field_codes 或单方案 routes 数量极大，文档体积增长；预置能力域最多 11 字段、6 能力域，规模可控。可接受。
- **[变更日志快照序列化一致性]** → before/after snapshot 用 JSON 字符串存储，实体字段变更时序列化格式需稳定；通过 JsonUtil 统一序列化规避。
- **[Redis 不可用时缓存清理失败]** → 删除 key 失败不应阻断配置变更主流程；用 TryUtil.runQuietly 包裹删除操作，记 WARN 日志，不抛异常。

## Migration Plan

- 全新项目，无数据迁移；部署即生效。
- 上线步骤：1) 部署 mp 服务 2) 通过配置管理 API 初始化预置字段/能力域/版本/路由/方案/订阅数据 3) 验证状态流转与缓存清理。
- 回滚策略：配置数据为追加式，回滚仅停服；无破坏性 schema 变更。
