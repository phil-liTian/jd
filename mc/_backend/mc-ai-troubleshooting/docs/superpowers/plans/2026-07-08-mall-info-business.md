# 商场基础信息业务标识 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在启动种子中新增业务标识 `mall_info`（商场基础信息），标准数据源全部 `enabled=false`，前端已启用列表与配置页自动可见。

**Architecture:** 仅改 `BusinessConfigDataInitializer`：新增 `buildMallInfo()`，在 `run()` 中幂等 `upsert`。复用现有 merge 语义（保留运营 `enabled`）。不改工具 / Agent / 前端；路由后补在 ConfigView 完成。

**Tech Stack:** Spring Boot 3.3.5、MongoDB `mc_business_config`、`BusinessConfig` 文档模型、`BusinessConfigService.save`。

**关于测试:** 无针对 DataInitializer 的现成单测；本变更为纯种子数据。验证方式：编译通过 + 启动日志含 `mall_info` +（有 Mongo 时）查库 / 调 `GET /api/config/business/enabled`。等价于端到端验收。

**规格依据:** `docs/superpowers/specs/2026-07-08-mall-info-business-design.md`

---

## 文件结构

| 文件 | 责任 | 操作 |
|---|---|---|
| `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/init/BusinessConfigDataInitializer.java` | 启动幂等种子 | 增加 `buildMallInfo()` + `run()` 调用 |
| `CLAUDE.md`（可选） | 架构文档中的 businessCode 列表 | 补一行 `mall_info` |

---

### Task 1: 新增 `buildMallInfo` 种子并接入 `run()`

**Files:**
- Modify: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/init/BusinessConfigDataInitializer.java`

- [ ] **Step 1: 在 `run()` 中增加 upsert 调用**

在 `upsert(buildPay());` 之后、`log.info("[DataInit] Business config initialization completed.");` 之前插入：

```java
        upsert(buildMallInfo());
```

完整片段应类似：

```java
    @Override
    public void run(ApplicationArguments args) {
        cleanupLegacy("parking"); // businessCode 已重命名为 park
        upsert(buildCoupon());
        upsert(buildParking());
        upsert(buildCrm());
        upsert(buildUserCenter());
        upsert(buildPay());
        upsert(buildMallInfo());
        log.info("[DataInit] Business config initialization completed.");
    }
```

- [ ] **Step 2: 新增 `buildMallInfo()` 方法**

放在「业务配置构建」分区，建议紧接 `buildPay()` 之后、`businessRulesMd` 分区之前：

```java
    private BusinessConfig buildMallInfo() {
        return BusinessConfig.builder()
                .businessCode("mall_info")
                .businessName("商场基础信息")
                .businessDescription("商场、商户、业态、楼层等基础资料类问题排查")
                .keywords(List.of(
                        "商场信息", "商户信息", "业态信息", "楼层信息",
                        "楼层", "业态", "商户", "铺位", "商场基础"))
                .bizLogConfig(BusinessConfig.BizLogConfig.builder()
                        .enabled(false).build())
                .isEnabled(true)
                .build();
    }
```

注意：
- **不要**设置 `promptOverrides` / `businessRulesMd`（极简壳）
- **不要**在 builder 里预写 `traceConfig`/`centralLogConfig`/`operateLogConfig`（交给现有 upsert 首次插入分支写成 `enabled=false`）
- **不要**调用 `cleanupLegacy`（无旧码）

- [ ] **Step 3: 编译验证**

Run:

```bash
mvn -pl mc-gateway -am compile -DskipTests
```

Expected: `BUILD SUCCESS`，无编译错误。

- [ ] **Step 4: Commit**

```bash
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/init/BusinessConfigDataInitializer.java
git commit -m "feat(config): 种子新增商场基础信息业务标识 mall_info"
```

---

### Task 2:（可选）文档补一行 businessCode

**Files:**
- Modify: `CLAUDE.md`（仅当文中有枚举现有 businessCode 的段落时）

- [ ] **Step 1: 定位并更新命名规范行**

在 CLAUDE.md 中找到类似：

```text
businessCode 命名规范：`coupon` / `park` / `crm` / `user_center` / `pay`
```

改为：

```text
businessCode 命名规范：`coupon` / `park` / `crm` / `user_center` / `pay` / `mall_info`（商场基础信息）
```

若全文无此列表句，**跳过本 Task**，不强制改其它叙述。

- [ ] **Step 2: Commit（仅在 Step 1 有改动时）**

```bash
git add CLAUDE.md
git commit -m "docs: businessCode 列表补充 mall_info"
```

---

### Task 3: 启动与接口验收

**前置:** 本地 Mongo 可达，能正常启动 `mc-gateway`（沿用现有 dev 配置）。

- [ ] **Step 1: 启动应用并观察 DataInit 日志**

Run（按团队习惯择一）:

```bash
mvn -pl mc-gateway -am package -DskipTests
java -jar mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar
```

或 IDE 运行 `GatewayApplication`。

Expected 日志之一：
- `[DataInit] Inserted business config: mall_info`（首次）
- 或 `[DataInit] Updated config for: mall_info`（已存在）

同时原有 `coupon`/`park`/`crm`/`user_center`/`pay` 仍出现 Inserted/Updated，无异常栈。

- [ ] **Step 2: 验证 enabled API**

在已登录 / 能过鉴权的环境下：

```bash
curl -s -b "mp_session=<当前有效值>" http://localhost:8080/api/config/business/enabled
```

Expected JSON 数组中含：

```json
{"businessCode":"mall_info","businessName":"商场基础信息"}
```

（字段名以实际 API 为准；只要 code/name 对应即可。）

- [ ] **Step 3:（可选）Mongo 抽查**

确认 `mc_business_config` 文档：`businessCode=mall_info`，`isEnabled=true`，`bizLogConfig.enabled=false`，`traceConfig.enabled=false`（及 central/operate 同理或存在等价关闭态）。

- [ ] **Step 4: 无代码变更则无需再 commit**

验收通过即本计划完成。若 Step 1–3 发现 bug，修回 Task 1 后另开 commit，勿 amend 已推送提交。

---

## Spec 覆盖自检

| Spec 项 | 对应 Task |
|---|---|
| `businessCode=mall_info` / 名称 / description / keywords | Task 1 Step 2 |
| `isEnabled=true`，标准插件全关 | Task 1 Step 2 + upsert 缺省 |
| 无 prompt / rules | Task 1 Step 2 |
| 仅改 Initializer | Task 1 |
| 可选 CLAUDE 列表 | Task 2 |
| 验收清单 | Task 3 |

无占位符；不涉及新类型；与 spec 非目标一致（不配真实路由、不改前端/工具）。
