# 业务标识「商场基础信息」设计

## 背景

排障平台现有业务标识由 `BusinessConfigDataInitializer` 幂等种子：`coupon` / `park` / `crm` / `user_center` / `pay`。商场/商户/业态/楼层等「基础信息」类问题尚无独立 `businessCode`，前端业务下拉与 LLM 路由都无法归到该类。

本期先落**空壳业务配置**，标准数据源路由（含曾关注的 `trace`）由运营后续在配置页补全；与现有「配置驱动、零硬编码」一致。

## 目标

- 新增 `businessCode=mall_info`、`businessName=商场基础信息`，启动后写入 `mc_business_config`
- `isEnabled=true`，进入 `GET /api/config/business/enabled`，前端动态下拉自动可见
- 标准插件（`biz_log` / `trace` / `central_log` / `operate_log`）本期全部不可用（`enabled=false`），无假路由
- `promptOverrides` / `businessRulesMd` 保持极简（空或不设）

## 非目标

- 不补真实 `indexPattern` / `systemId` / `bizId` / 自定义业务插件
- 不改工具层、Agent、前端选项硬编码
- 不要求本期即可对商场基础信息完成有效日志/链路查询

## 方案选择

| 方案 | 说明 | 结论 |
|---|---|---|
| 1. 启动种子 | `BusinessConfigDataInitializer` 增加 `buildMallInfo()` | **采用** — 与现有五条业务同路径 |
| 2. 仅手工/UI 建档 | 不改代码 | 环境不一致，拒绝 |
| 3. 种子 + 另开路由任务 | 本迭代只壳、路由二期 | 可后续拆任务，本期不含实现 |

## 种子字段

| 字段 | 值 |
|---|---|
| `businessCode` | `mall_info` |
| `businessName` | `商场基础信息` |
| `businessDescription` | 简述覆盖：商场信息、商户信息、业态信息、楼层信息等基础资料类排查 |
| `keywords` | 至少含：`商场信息`、`商户信息`、`业态信息`、`楼层信息`；可补近义词（如「楼层」「业态」「商户」「铺位」「商场基础」）便于命中，避免与 `crm`/`user_center` 过宽重叠 |
| `isEnabled` | `true` |
| `bizLogConfig` | `enabled=false`，不设 `bizName`/`indexPattern` |
| `traceConfig` / `centralLogConfig` / `operateLogConfig` | 首次插入走现有 upsert 缺省：`enabled=false` 空壳 |
| `promptOverrides` | 不设或空 |
| `businessRulesMd` | 不设或空 |

无废弃 code，不调用 `cleanupLegacy`。

## 启动 merge 行为

复用 `BusinessConfigDataInitializer.upsert` 现有语义：

- **已存在** `mall_info`：同步 seed 的 `keywords`（及若有 prompt）；标准插件只 merge 路由字段，**保留**运营在 UI 设置的各 `enabled`
- **首次插入**：缺省的 `trace` / `central_log` / `operate_log` 由 upsert 空分支写成 `enabled=false`；`biz_log` 由 seed 显式 `enabled=false`
- 若生产已手工插入同 code：upsert 刷新 keywords，不重置运营已开的插件开关

## 空壳时运行时预期

- LLM 可凭 keywords / `businessCode` 识别「商场基础信息」
- 对该业务调用已关闭的标准源时，走现有 blocked / 不可用路径，只回状态级摘要；**不把外部接口报错 message 喂给 LLM**（见 AGENTS.md）
- 运维在 ConfigView 打开插件并填写路由后，经现有 Redis 缓存失效 + Pub/Sub 广播即可生效，无需再发版

## 改动面

| 位置 | 变更 |
|---|---|
| `mc-gateway/.../BusinessConfigDataInitializer.java` | `run()` 增加 `upsert(buildMallInfo())`；新增 `buildMallInfo()` |
| 前端 / 工具 / Agent / API | **无** |
| 文档（可选） | CLAUDE.md 业务列表补一行 `mall_info`（非阻断） |

## 风险与缓解

| 风险 | 缓解 |
|---|---|
| keywords 与 CRM/用户中心部分重叠 | 以用户给定短语为主，避免过宽「会员」类词；不准再调 keywords |
| 业务可见但查不到数 | 文档与验收明确「空壳约定」；路由后补解除 |
| 手工存量文档被 merge | 仅同步路由/keywords，保留 `enabled` |

## 验收清单

1. 启动日志出现 Inserted 或 Updated：`mall_info`
2. `mc_business_config` 存在该文档，`isEnabled=true`，各标准插件 `enabled=false`（或同等不可用）
3. `GET /api/config/business/enabled` 含 `{ "businessCode": "mall_info", "businessName": "商场基础信息" }`
4. 配置页可见该业务，可后续编辑路由
5. 原五条业务启动与行为无回归

## 后续（非本期）

- 按真实契约补 `biz_log` index、`trace` systemId 等并按需打开 `enabled`
- 若有停车类插件范式的商场专用接口，再以 `mc_business_plugin` 注册
- 按需补 `promptOverrides` / `businessRulesMd`
