# 多业务排障知识通道（方案 A）实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 按方案 A 落地「短剧本 → suffix / 中等规则 → businessRulesMd / 长文事例 FAQ → 分业务 Dify」，先修种子覆盖 bug，再补 suffix 长度告警与运营拆分清单，并以车场 `park` 试点验收。

**Architecture:** 不新建知识集合。排障骨架沿用现有 MEMORY + ReAct。一期代码只做两处：① 启动 upsert **保留**运营已编辑的 `promptOverrides`/`businessRulesMd`/`difyDatasetId`；② `PromptMiddleware` 对合并后的 suffix 超长打非阻断 warn。内容写入走 ConfigView / Dify / 插件配置页。

**Tech Stack:** Spring Boot 3.3.5、MongoDB `mc_business_config` / `mc_business_plugin`、Dify Dataset API、`PromptMiddleware`、`MasterAgent.loadMemoryContext`、Vue ConfigView。

**规格依据:** `docs/superpowers/specs/2026-07-14-business-knowledge-channel-a-design.md`

---

## 文件结构

| 文件 | 责任 | 操作 |
|---|---|---|
| `mc-gateway/.../BusinessConfigDataInitializer.java` | 启动 upsert 合并逻辑 | 修改：保留运营编辑的知识字段 |
| `mc-agent/.../PromptMiddleware.java` | 注入 suffix + 超长告警 | 修改：常量 + warn |
| `mc-agent/src/test/java/.../PromptMiddlewareSuffixBudgetTest.java` | suffix 预算判定单测 | 新建 |
| `mc-gateway/src/test/java/.../BusinessConfigUpsertPreserveKnowledgeTest.java` | upsert 保留知识字段单测（若无独立测 initializer，则测抽取出的 merge 方法） | 新建或内联测 merge 辅助方法 |
| `docs/ops/business-knowledge-split-checklist.md` | 各业务文档拆分作业清单 | 新建 |
| `docs/ops/park-knowledge-pilot.md` | 车场试点填写模板与验收问法 | 新建 |

---

### Task 1: 修复启动 upsert 覆盖运营知识字段

**背景:** `BusinessConfigDataInitializer.upsert` 在已存在分支执行 `existing.setPromptOverrides(config.getPromptOverrides())`，而各 `buildXxx()` 的 seed 是空 `PromptOverrides`。每次重启会把 ConfigView 里写的 `systemPromptSuffix` **清空**，方案 A 无法落地。

**Files:**
- Modify: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/init/BusinessConfigDataInitializer.java`
- Create: `mc-gateway/src/test/java/cn/mallcoo/ai/gateway/init/BusinessConfigKnowledgeMergeTest.java`

- [ ] **Step 1: 写失败单测（合并语义）**

新建测试类，用纯方法测「seed 空 suffix 不覆盖已有」：

```java
package cn.mallcoo.ai.gateway.init;

import cn.mallcoo.ai.storage.document.BusinessConfig;
import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.*;

class BusinessConfigKnowledgeMergeTest {

    @Test
    void preserveExistingSuffixWhenSeedBlank() {
        BusinessConfig existing = BusinessConfig.builder()
                .businessCode("park")
                .promptOverrides(BusinessConfig.PromptOverrides.builder()
                        .systemPromptSuffix("已有剧本").build())
                .businessRulesMd("## 规则\n已有")
                .difyDatasetId("ds-park")
                .build();
        BusinessConfig seed = BusinessConfig.builder()
                .businessCode("park")
                .promptOverrides(BusinessConfig.PromptOverrides.builder().build())
                .build();

        BusinessConfigKnowledgeMerge.mergeKnowledgeFields(existing, seed);

        assertEquals("已有剧本", existing.getPromptOverrides().getSystemPromptSuffix());
        assertEquals("## 规则\n已有", existing.getBusinessRulesMd());
        assertEquals("ds-park", existing.getDifyDatasetId());
    }

    @Test
    void applySeedSuffixWhenExistingBlank() {
        BusinessConfig existing = BusinessConfig.builder()
                .businessCode("park")
                .promptOverrides(BusinessConfig.PromptOverrides.builder().build())
                .build();
        BusinessConfig seed = BusinessConfig.builder()
                .businessCode("park")
                .promptOverrides(BusinessConfig.PromptOverrides.builder()
                        .systemPromptSuffix("种子剧本").build())
                .businessRulesMd("## 种子规则")
                .difyDatasetId("ds-new")
                .build();

        BusinessConfigKnowledgeMerge.mergeKnowledgeFields(existing, seed);

        assertEquals("种子剧本", existing.getPromptOverrides().getSystemPromptSuffix());
        assertEquals("## 种子规则", existing.getBusinessRulesMd());
        assertEquals("ds-new", existing.getDifyDatasetId());
    }
}
```

此时类 `BusinessConfigKnowledgeMerge` 尚不存在，编译/运行应失败。

- [ ] **Step 2: 运行单测确认失败**

```bash
mvn -pl mc-gateway -am test -Dtest=BusinessConfigKnowledgeMergeTest -DfailIfNoTests=false
```

Expected: 编译失败或测试失败（找不到 `BusinessConfigKnowledgeMerge`）。

- [ ] **Step 3: 实现 merge 工具类**

Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/init/BusinessConfigKnowledgeMerge.java`

```java
package cn.mallcoo.ai.gateway.init;

import cn.mallcoo.ai.storage.document.BusinessConfig;

/**
 * 启动种子与存量配置合并时，保护运营在 UI 维护的知识通道字段。
 * seed 仅在对应字段「存量为空」时写入；存量已有内容则保留。
 */
public final class BusinessConfigKnowledgeMerge {

    private BusinessConfigKnowledgeMerge() {}

    public static void mergeKnowledgeFields(BusinessConfig existing, BusinessConfig seed) {
        if (existing == null || seed == null) return;
        mergePromptOverrides(existing, seed);
        if (isBlank(existing.getBusinessRulesMd()) && !isBlank(seed.getBusinessRulesMd())) {
            existing.setBusinessRulesMd(seed.getBusinessRulesMd());
        }
        if (isBlank(existing.getDifyDatasetId()) && !isBlank(seed.getDifyDatasetId())) {
            existing.setDifyDatasetId(seed.getDifyDatasetId());
        }
    }

    private static void mergePromptOverrides(BusinessConfig existing, BusinessConfig seed) {
        BusinessConfig.PromptOverrides live = existing.getPromptOverrides();
        if (live == null) {
            live = BusinessConfig.PromptOverrides.builder().build();
            existing.setPromptOverrides(live);
        }
        BusinessConfig.PromptOverrides seedPo = seed.getPromptOverrides();
        if (seedPo == null) return;
        if (isBlank(live.getSystemPromptSuffix()) && !isBlank(seedPo.getSystemPromptSuffix())) {
            live.setSystemPromptSuffix(seedPo.getSystemPromptSuffix());
        }
    }

    private static boolean isBlank(String s) {
        return s == null || s.isBlank();
    }
}
```

- [ ] **Step 4: 改 Initializer 调用 merge，删除硬覆盖**

在 `BusinessConfigDataInitializer.upsert` 的已存在分支，将：

```java
            existing.setPromptOverrides(config.getPromptOverrides());
```

替换为：

```java
            BusinessConfigKnowledgeMerge.mergeKnowledgeFields(existing, config);
```

- [ ] **Step 5: 再跑单测**

```bash
mvn -pl mc-gateway -am test -Dtest=BusinessConfigKnowledgeMergeTest
```

Expected: PASS。

- [ ] **Step 6: Commit**

```bash
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/init/BusinessConfigKnowledgeMerge.java \
  mc-gateway/src/main/java/cn/mallcoo/ai/gateway/init/BusinessConfigDataInitializer.java \
  mc-gateway/src/test/java/cn/mallcoo/ai/gateway/init/BusinessConfigKnowledgeMergeTest.java
git commit -m "$(cat <<'EOF'
fix: 启动 upsert 保留运营编辑的业务知识字段

避免空 seed 的 promptOverrides 覆盖 ConfigView 中的 systemPromptSuffix。
EOF
)"
```

---

### Task 2: PromptMiddleware suffix 长度非阻断告警

**Files:**
- Modify: `mc-agent/src/main/java/cn/mallcoo/ai/agent/hook/PromptMiddleware.java`
- Create: `mc-agent/src/test/java/cn/mallcoo/ai/agent/hook/PromptSuffixBudgetTest.java`

- [ ] **Step 1: 写失败单测**

```java
package cn.mallcoo.ai.agent.hook;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.*;

class PromptSuffixBudgetTest {

    @Test
    void overBudgetWhenMergedExceedsLimit() {
        String merged = "x".repeat(PromptMiddleware.SUFFIX_WARN_CHARS + 1);
        assertTrue(PromptMiddleware.isSuffixOverBudget(merged));
    }

    @Test
    void withinBudgetWhenAtLimit() {
        String merged = "x".repeat(PromptMiddleware.SUFFIX_WARN_CHARS);
        assertFalse(PromptMiddleware.isSuffixOverBudget(merged));
    }
}
```

- [ ] **Step 2: 运行确认失败**

```bash
mvn -pl mc-agent -am test -Dtest=PromptSuffixBudgetTest
```

Expected: 编译失败（常量/方法不存在）。

- [ ] **Step 3: 在 PromptMiddleware 增加常量与判定，并在拼完 suffixes 后告警**

在 `PromptMiddleware` 类内增加（与 spec 多业务合计上限对齐）：

```java
    /** 多业务合并后的 systemPromptSuffix 建议上限（汉字/字符同计）；仅告警不截断 */
    public static final int SUFFIX_WARN_CHARS = 3000;

    public static boolean isSuffixOverBudget(String mergedSuffixes) {
        return mergedSuffixes != null && mergedSuffixes.length() > SUFFIX_WARN_CHARS;
    }
```

在拼完 `suffixes`、调用 `basePrompt.replace` **之前**插入：

```java
            String mergedSuffix = suffixes.toString();
            if (isSuffixOverBudget(mergedSuffix)) {
                log.warn("[PromptMiddleware] 业务专属 suffix 合计超预算: len={}, warnLimit={}, businessTags={}",
                        mergedSuffix.length(), SUFFIX_WARN_CHARS, businessTags);
            }
            String promptWithSuffix = basePrompt.replace("{prompt_suffix}", mergedSuffix);
```

（删除原 `basePrompt.replace("{prompt_suffix}", suffixes.toString())` 一行，避免重复。）

- [ ] **Step 4: 再跑单测**

```bash
mvn -pl mc-agent -am test -Dtest=PromptSuffixBudgetTest
```

Expected: PASS。

- [ ] **Step 5: Commit**

```bash
git add mc-agent/src/main/java/cn/mallcoo/ai/agent/hook/PromptMiddleware.java \
  mc-agent/src/test/java/cn/mallcoo/ai/agent/hook/PromptSuffixBudgetTest.java
git commit -m "$(cat <<'EOF'
chore: 业务 suffix 超长时打非阻断告警

多业务合并后超过 3000 字符仅 warn，不截断，便于运营收敛剧本长度。
EOF
)"
```

---

### Task 3: 编写运营拆分清单与车场试点模板

**Files:**
- Create: `docs/ops/business-knowledge-split-checklist.md`
- Create: `docs/ops/park-knowledge-pilot.md`

- [ ] **Step 1: 写通用拆分清单**

`docs/ops/business-knowledge-split-checklist.md` 全文：

```markdown
# 业务排障文档拆分清单（方案 A）

适用：任意 `businessCode`（park / user_center / coupon / …）

## 输入

- [ ] 主流程 Markdown
- [ ] 经验事例 Markdown（可多份）
- [ ] FAQ / 设计如此 Markdown（可多份）

## 拆分产出

| 产出 | 写入位置 | 长度 |
|---|---|---|
| 排查决策树（先查什么、缺参、plugin、数据源优先级） | 配置页 → 系统提示词后缀 `systemPromptSuffix` | 800～1500 字 |
| 状态/错误码/边界摘要（`##` 分节） | 配置页 → 业务规则文档 `businessRulesMd` | ≤2000 字 |
| 长流程 + 完整事例 + FAQ 切段 | 该业务独立 Dify Dataset | 每段 300～800 字 |
| 专有接口说明 | 插件页 `mc_business_plugin` 描述与必填参数 | 描述可读即可 |

## 配置页路径

1. 打开前端「业务配置」→ 编辑目标业务
2. **基本信息**：填 `知识库ID`（`difyDatasetId`）、`业务规则文档`
3. **提示词** Tab：填 `系统提示词后缀`
4. 保存（走 `PATCH /api/config/business/{id}`，Redis Pub/Sub 生效）
5. 「插件」页核对该 `businessTag` 下插件描述/参数

## 禁止

- [ ] 不把业务剧本写进全局「系统设置 → Agent 提示词」
- [ ] 不多个业务共用同一个 Dify Dataset ID
- [ ] 不把整份长文贴进 suffix

## 验收（每业务至少 5 问）

- [ ] 少无效数据源 / 少重复 ask_user
- [ ] 设计如此类能命中 rules 或 Dify
- [ ] 换业务后 MEMORY/提示词不出现他业务长文
```

- [ ] **Step 2: 写车场试点模板**

`docs/ops/park-knowledge-pilot.md` 全文需含：

1. `businessCode=park`
2. `systemPromptSuffix` 骨架（占位，待运营用真实文档替换），示例结构：

```markdown
## 车场排查顺序
1. 缺车牌/手机/UID → 先 ask_user 一次性要齐
2. 常规：biz_log；缴费失败可并行 plugin:<停车相关 pluginCode>
3. 疑似改配置：加 operate_log
4. 偶发/链路：加 trace / central_log
5. 日志均正常：依赖知识库判断是否设计如此（勿编造规则）
```

3. `businessRulesMd` 骨架：`## 常见状态` / `## 关键错误码` / `## 边界`
4. Dify：建「park」专用库，文档按「缴费失败 / 绑车失败 / 抬杆异常」切段上传；记下 datasetId
5. 建议验收问法 8 条（缴费失败、无感未扣、绑车失败、闸机不抬、月卡相关、配置刚改过、日志全正常、缺车牌）

- [ ] **Step 3: Commit**

```bash
git add docs/ops/business-knowledge-split-checklist.md docs/ops/park-knowledge-pilot.md
git commit -m "$(cat <<'EOF'
docs: 补充方案 A 知识拆分清单与车场试点模板

EOF
)"
```

---

### Task 4: 车场试点内容落地（配置，非发版代码）

**前置:** Task 1～3 完成；手头有车场三份 Markdown；Dify 可建库。

**Files:** 无代码；改 Mongo / Dify / 插件。

- [ ] **Step 1: 按 `park-knowledge-pilot.md` 从三份原文抽出 suffix / rules / Dify 切段**

人工完成，产出三份可贴文本；suffix 字数控制在 800～1500。

- [ ] **Step 2: Dify 建 `park` 专用 Dataset，上传切段，复制 datasetId**

- [ ] **Step 3: ConfigView 写入 park**

- 知识库 ID = 上一步 datasetId  
- 业务规则文档 = rules  
- 系统提示词后缀 = suffix  
- 保存

- [ ] **Step 4: 插件页核对 park 相关 plugin 描述与必填参数**

`GET /api/plugins?businessTag=park`（或前端插件页）确认描述非空、必填参数有说明。

- [ ] **Step 5: 重启一次后端，确认 suffix 仍在（验证 Task 1）**

```bash
# 重启后
# 打开 ConfigView 看 park 的系统提示词后缀仍在
# 或 Mongo: db.mc_business_config.findOne({businessCode:"park"},{promptOverrides:1,businessRulesMd:1,difyDatasetId:1})
```

Expected: 字段未被空 seed 清空。

- [ ] **Step 6: 用试点问法跑 5～8 次排障，记录轮次与分类**

对照清单勾选验收项；问题记入会话反馈（踩）供后续改 suffix/rules。

---

### Task 5: 复制到下一业务（模板化，不改代码）

- [ ] **Step 1: 复制 `park-knowledge-pilot.md` 为 `docs/ops/<businessCode>-knowledge-pilot.md`**

例如 `user_center-knowledge-pilot.md`，替换 businessCode、关键词、验收问法。

- [ ] **Step 2: 按 `business-knowledge-split-checklist.md` 执行拆分与配置**

- [ ] **Step 3: Commit 新业务试点文档（若有）**

```bash
git add docs/ops/<businessCode>-knowledge-pilot.md
git commit -m "docs: 增加 <businessCode> 知识通道试点模板"
```

建议顺序：`park`（已完成）→ `user_center` → `coupon` → MA 对应 code。

---

## Spec 覆盖自检

| Spec 要求 | 对应 Task |
|---|---|
| 三通道映射与规模 | Task 3 清单 + Task 4 落地 |
| 多业务隔离 / 禁止写全局模板 | Task 3 清单「禁止」 |
| 启动不丢运营配置 | Task 1 |
| suffix 超长告警 | Task 2 |
| 车场优先试点 | Task 4 |
| 复制到其他业务 | Task 5 |
| 不新建结构化库 / 不改工具截断 | 全计划无相关改动 |
| 验收标准 | Task 4 Step 6 |

---

## 执行说明

- Task 1～2、3 可在仓库内由 agent 完成（代码 + 文档）。
- Task 4 依赖真实 Markdown、Dify 账号与环境配置，需人机协作；agent 可协助改写 suffix/rules 文案，不能代替建 Dify 库。
- 不要把真实 api-key / mp_session 写入 git。
