# 回放测试（Replay Testing）Phase 1 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 交付回放测试 MVP——从真实会话导入 fixture 快照、前端管理用例与断言、单用例 SEMI 回放（固定工具轨迹 + Mock HTTP + 真实 dispatch）并输出断言结果；不写生产审计。

**Architecture:** 新增 `mc_replay_fixture`（及 Phase 1 仅落库的 `mc_replay_run`/`mc_replay_run_item` 模型以备 Phase 2）。`FixtureImporter` 聚合 `mc_biz_operation_record` + `mc_query_audit` + `PromptMiddleware` 环境快照。`ReplaySemiExecutor` 按 fixture 预设 `QuerySpec` 调用 `ParallelQueryDispatcher`，经 `ReplayWebClientFilter` 注入 `responseSnapshot`。`AssertionEngine` 评估硬/软断言。`ReplayFixtureController` 暴露 CRUD + 导入 + 单用例回放 API；`ReplayView.vue` 提供用例库与导入候选 Tab。

**Tech Stack:** Java 17、Spring Boot 3.3.5、Spring Data MongoDB、AgentScope 2.0.0-RC3、Vue 3 + Element Plus、JUnit 5。

**设计文档:** `docs/superpowers/specs/2026-07-09-replay-testing-design.md`

**Phase 1 范围:** fixture 导入/管理、import-candidates、SEMI 单用例回放、AssertionEngine、前端用例库 + 导入候选。**不含** ReplayRun 批次异步、FULL 模式、跨页面联动（属 Phase 2）。

---

## 文件结构

| 文件 | 责任 |
|---|---|
| `mc-storage/.../replay/ReplayMode.java` 等 6 枚举 | 回放域枚举 |
| `mc-storage/.../replay/ToolAuditSnapshot.java` 等嵌套类型 | fixture 内嵌快照结构 |
| `mc-storage/.../document/ReplayFixture.java` | 用例文档 |
| `mc-storage/.../document/ReplayRun.java` | 批次文档（Phase 1 仅模型，无业务逻辑） |
| `mc-storage/.../document/ReplayRunItem.java` | 单用例结果文档（Phase 1 仅模型） |
| `mc-storage/.../repository/ReplayFixtureRepository.java` | fixture CRUD |
| `mc-storage/.../repository/ReplayRunRepository.java` | run CRUD（占位） |
| `mc-storage/.../repository/ReplayRunItemRepository.java` | item CRUD（占位） |
| `mc-agent/.../replay/ReplayContext.java` | 单次回放 per-call 上下文 |
| `mc-agent/.../replay/FixtureImporter.java` | session/record → fixture |
| `mc-agent/.../replay/EnvironmentSnapshotBuilder.java` | 提示词 + 业务配置快照 |
| `mc-agent/.../replay/ExpectationDraftBuilder.java` | 从 golden 生成断言草稿 |
| `mc-agent/.../replay/ReplayWebClientFilter.java` | Mock 外部 HTTP |
| `mc-agent/.../replay/ReplaySemiExecutor.java` | SEMI 执行编排 |
| `mc-agent/.../replay/AssertionEngine.java` | 断言评估 |
| `mc-agent/.../replay/ReplayResult.java` | 回放结果 DTO（不写 run_item 表，直接返回 API） |
| `mc-gateway/.../controller/ReplayFixtureController.java` | REST API |
| `mc-gateway/.../dto/replay/*.java` | 导入/更新请求 DTO |
| `mc-frontend/src/views/ReplayView.vue` | 回放测试页 |
| `mc-frontend/src/api/index.ts` | replay API 封装 |
| `mc-frontend/src/router.ts` | `/replay` 路由 |
| `mc-agent/src/test/.../AssertionEngineTest.java` | 断言单元测试 |
| `mc-agent/src/test/.../FixtureImporterTest.java` | 导入映射单元测试 |

---

### Task 1: 回放枚举与嵌套类型

**Files:**
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ReplayMode.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/FixtureStatus.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/FixtureSource.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/RunStatus.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ItemStatus.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/AssertionLevel.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ConversationTurnSnapshot.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ReplayInput.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ToolAuditSnapshot.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/EnvironmentSnapshot.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/BusinessConfigSnapshot.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/PluginSnapshot.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/FixtureExpectation.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ToolCallExpectation.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ToolCallArgsExpectation.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/GoldenConclusion.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ReplayRunConfig.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ActualToolCall.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/ActualConclusion.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/AssertionResult.java`

- [ ] **Step 1: 创建枚举（示例 `FixtureStatus`）**

```java
package cn.mallcoo.ai.storage.replay;

public enum FixtureStatus {
    DRAFT, ACTIVE, ARCHIVED
}
```

其余 5 个枚举按设计文档附录定义：`ReplayMode { FULL, SEMI, DIFF }`、`FixtureSource { MANUAL, IMPORT_SESSION, IMPORT_FEEDBACK }`、`RunStatus`、`ItemStatus`、`AssertionLevel { HARD, SOFT }`。

- [ ] **Step 2: 创建嵌套类型（示例 `ToolAuditSnapshot`）**

```java
package cn.mallcoo.ai.storage.replay;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class ToolAuditSnapshot {
    private Integer seq;
    private String toolType;
    private String businessTag;
    private String pluginCode;
    private String requestParams;
    private String responseSnapshot;
    private String statusCode;
    private String mockUrlKey;
}
```

按 spec 补全其余嵌套类；`FixtureExpectation` 中 `faultCategoryIn` 使用 `List<FaultCategory>`（import `cn.mallcoo.ai.storage.document.FaultCategory`）。

- [ ] **Step 3: 编译验证**

```bash
mvn compile -pl mc-storage -am -q
```

Expected: BUILD SUCCESS

- [ ] **Step 4: Commit**

```bash
git add mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/
git commit -m "feat(replay): 回放测试枚举与嵌套类型"
```

---

### Task 2: MongoDB Document 与 Repository

**Files:**
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/document/ReplayFixture.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/document/ReplayRun.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/document/ReplayRunItem.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/ReplayFixtureRepository.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/ReplayRunRepository.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/ReplayRunItemRepository.java`

- [ ] **Step 1: 创建 `ReplayFixture`**

```java
package cn.mallcoo.ai.storage.document;

import cn.mallcoo.ai.storage.replay.*;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;
import java.util.List;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document("mc_replay_fixture")
@CompoundIndexes({
    @CompoundIndex(name = "idx_status_updated", def = "{'status':1,'updatedAt':-1}"),
    @CompoundIndex(name = "idx_biz_status", def = "{'businessTags':1,'status':1}"),
    @CompoundIndex(name = "idx_source_session", def = "{'sourceSessionId':1}"),
    @CompoundIndex(name = "idx_tags", def = "{'tags':1,'status':1}")
})
public class ReplayFixture {

    @Id
    private String id;
    private String title;
    private String description;
    private List<String> businessTags;
    private List<String> tags;
    private FixtureStatus status;
    private FixtureSource source;
    private String sourceSessionId;
    private String sourceOperationRecordId;
    private String createdBy;
    private String createdByName;
    private Long mallId;
    private String question;
    private List<ConversationTurnSnapshot> conversationHistory;
    private ReplayInput input;
    private List<ToolAuditSnapshot> toolAudits;
    private EnvironmentSnapshot environment;
    private FixtureExpectation expectation;
    private GoldenConclusion golden;
    private Instant createdAt;
    private Instant updatedAt;
}
```

`ReplayRun`、`ReplayRunItem` 按 spec 第一节 1.2/1.3 创建，索引注解一并加上。

- [ ] **Step 2: 创建 Repository**

```java
package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.ReplayFixture;
import org.springframework.data.mongodb.repository.MongoRepository;

import java.util.List;
import java.util.Optional;

public interface ReplayFixtureRepository extends MongoRepository<ReplayFixture, String> {

    List<ReplayFixture> findBySourceSessionId(String sourceSessionId);

    Optional<ReplayFixture> findFirstBySourceSessionId(String sourceSessionId);
}
```

`ReplayRunRepository`、`ReplayRunItemRepository` 继承 `MongoRepository`，`ReplayRunItemRepository` 增加 `List<ReplayRunItem> findByRunId(String runId)`。

- [ ] **Step 3: 编译**

```bash
mvn compile -pl mc-storage -am -q
```

- [ ] **Step 4: Commit**

```bash
git add mc-storage/src/main/java/cn/mallcoo/ai/storage/document/ReplayFixture.java \
        mc-storage/src/main/java/cn/mallcoo/ai/storage/document/ReplayRun.java \
        mc-storage/src/main/java/cn/mallcoo/ai/storage/document/ReplayRunItem.java \
        mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/ReplayFixtureRepository.java \
        mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/ReplayRunRepository.java \
        mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/ReplayRunItemRepository.java
git commit -m "feat(replay): MongoDB 文档与 Repository"
```

---

### Task 3: AssertionEngine 单元测试与实现

**Files:**
- Modify: `mc-agent/pom.xml`（增加 test 依赖）
- Create: `mc-agent/src/test/java/cn/mallcoo/ai/agent/replay/AssertionEngineTest.java`
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/AssertionEngine.java`
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ReplayResult.java`

- [ ] **Step 1: mc-agent 增加 test 依赖**

在 `mc-agent/pom.xml` 的 `<dependencies>` 末尾追加：

```xml
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-test</artifactId>
    <scope>test</scope>
</dependency>
```

- [ ] **Step 2: 写失败测试**

```java
package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.replay.*;
import org.junit.jupiter.api.Test;

import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.*;

class AssertionEngineTest {

    private final AssertionEngine engine = new AssertionEngine();

    @Test
    void toolCall_sourcesContain_passes() {
        FixtureExpectation exp = FixtureExpectation.builder()
                .toolCalls(List.of(ToolCallExpectation.builder()
                        .seq(1)
                        .tool("query_data_sources")
                        .args(ToolCallArgsExpectation.builder()
                                .businessTag("park")
                                .sourcesContain(List.of("biz_log"))
                                .build())
                        .build()))
                .build();
        List<ActualToolCall> actual = List.of(ActualToolCall.builder()
                .seq(1)
                .tool("query_data_sources")
                .args(Map.of("businessTag", "park", "sources", List.of("biz_log", "trace")))
                .build());
        ReplayResult result = engine.evaluate(exp, actual, null);
        assertTrue(result.isPassed());
        assertTrue(result.getAssertions().stream()
                .anyMatch(a -> a.getRule().equals("tool_call_1_sources") && a.getPassed()));
    }

    @Test
    void faultCategory_softAssertion_failsButNotBlocking() {
        FixtureExpectation exp = FixtureExpectation.builder()
                .faultCategoryIn(List.of(FaultCategory.CONFIG))
                .minConfidence(80)
                .build();
        ActualConclusion conclusion = ActualConclusion.builder()
                .faultCategory(FaultCategory.DATA)
                .confidenceScore(70)
                .conclusionText("数据异常导致")
                .build();
        ReplayResult result = engine.evaluate(exp, List.of(), conclusion);
        assertTrue(result.isPassed()); // HARD 全过即可
        assertTrue(result.getAssertions().stream()
                .anyMatch(a -> "fault_category".equals(a.getRule()) && !a.getPassed()
                        && a.getLevel() == AssertionLevel.SOFT));
    }
}
```

- [ ] **Step 3: 运行测试确认失败**

```bash
mvn test -pl mc-agent -Dtest=AssertionEngineTest -q
```

Expected: FAIL（`AssertionEngine` 不存在）

- [ ] **Step 4: 实现 `AssertionEngine`**

```java
package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.replay.*;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Objects;

@Component
public class AssertionEngine {

    private static final int CONFIDENCE_TOLERANCE = 10;

    public ReplayResult evaluate(FixtureExpectation expectation,
                                 List<ActualToolCall> actualToolCalls,
                                 ActualConclusion actualConclusion) {
        List<AssertionResult> results = new ArrayList<>();
        if (expectation == null) {
            return ReplayResult.builder().passed(true).assertions(results).build();
        }
        evaluateToolCalls(expectation, actualToolCalls, results);
        evaluateConclusion(expectation, actualConclusion, results);
        boolean passed = results.stream()
                .filter(a -> a.getLevel() == AssertionLevel.HARD)
                .allMatch(AssertionResult::getPassed);
        return ReplayResult.builder()
                .passed(passed)
                .assertions(results)
                .actualToolCalls(actualToolCalls)
                .actualConclusion(actualConclusion)
                .build();
    }

    private void evaluateToolCalls(FixtureExpectation exp,
                                   List<ActualToolCall> actual,
                                   List<AssertionResult> out) {
        if (exp.getToolCalls() == null) return;
        for (ToolCallExpectation expect : exp.getToolCalls()) {
            ActualToolCall match = findBySeq(actual, expect.getSeq());
            boolean optional = Boolean.TRUE.equals(expect.getOptional());
            if (match == null) {
                out.add(hard("tool_call_" + expect.getSeq() + "_exists", optional,
                        "存在", "缺失", optional));
                continue;
            }
            ToolCallArgsExpectation args = expect.getArgs();
            if (args == null) continue;
            if (args.getBusinessTag() != null) {
                String actualTag = stringArg(match.getArgs(), "businessTag");
                out.add(hard("tool_call_" + expect.getSeq() + "_businessTag",
                        actualTag, args.getBusinessTag(),
                        Objects.equals(args.getBusinessTag(), actualTag)));
            }
            if (args.getSourcesContain() != null) {
                List<String> sources = listArg(match.getArgs(), "sources");
                boolean ok = args.getSourcesContain().stream().allMatch(sources::contains);
                out.add(hard("tool_call_" + expect.getSeq() + "_sources",
                        String.join(",", sources), String.join(",", args.getSourcesContain()), ok));
            }
        }
    }

    private void evaluateConclusion(FixtureExpectation exp,
                                    ActualConclusion conclusion,
                                    List<AssertionResult> out) {
        if (conclusion == null) return;
        if (exp.getFaultCategoryIn() != null && !exp.getFaultCategoryIn().isEmpty()) {
            boolean ok = exp.getFaultCategoryIn().contains(conclusion.getFaultCategory());
            out.add(soft("fault_category",
                    conclusion.getFaultCategory() != null ? conclusion.getFaultCategory().getLabel() : null,
                    exp.getFaultCategoryIn().stream().map(FaultCategory::getLabel).toList().toString(),
                    ok));
        }
        if (exp.getMinConfidence() != null && conclusion.getConfidenceScore() != null) {
            int min = exp.getMinConfidence() - CONFIDENCE_TOLERANCE;
            boolean ok = conclusion.getConfidenceScore() >= min;
            out.add(soft("min_confidence",
                    String.valueOf(conclusion.getConfidenceScore()),
                    String.valueOf(exp.getMinConfidence()), ok));
        }
        if (exp.getMustMention() != null) {
            String text = conclusion.getConclusionText() != null ? conclusion.getConclusionText() : "";
            for (String kw : exp.getMustMention()) {
                out.add(soft("must_mention_" + kw, text, kw, text.contains(kw)));
            }
        }
        if (exp.getMustNotMention() != null) {
            String text = conclusion.getConclusionText() != null ? conclusion.getConclusionText() : "";
            for (String kw : exp.getMustNotMention()) {
                out.add(soft("must_not_mention_" + kw, text, "不含" + kw, !text.contains(kw)));
            }
        }
    }

    // ---- 工具方法 ----

    private static ActualToolCall findBySeq(List<ActualToolCall> actual, Integer seq) {
        if (seq == null) return actual.isEmpty() ? null : actual.get(0);
        return actual.stream().filter(a -> seq.equals(a.getSeq())).findFirst().orElse(null);
    }

    private static AssertionResult hard(String rule, boolean optional, String expected, String actual, boolean passed) {
        return AssertionResult.builder()
                .rule(rule).level(AssertionLevel.HARD).passed(passed || optional)
                .expected(expected).actual(actual)
                .message(passed ? null : (optional ? "可选断言未满足" : "硬断言失败"))
                .build();
    }

    private static AssertionResult hard(String rule, String actual, String expected, boolean passed) {
        return hard(rule, false, expected, actual, passed);
    }

    private static AssertionResult soft(String rule, String actual, String expected, boolean passed) {
        return AssertionResult.builder()
                .rule(rule).level(AssertionLevel.SOFT).passed(passed)
                .expected(expected).actual(actual)
                .message(passed ? null : "软断言未满足")
                .build();
    }

    @SuppressWarnings("unchecked")
    private static List<String> listArg(Map<String, Object> args, String key) {
        Object v = args.get(key);
        if (v instanceof List<?> list) {
            return list.stream().map(String::valueOf).toList();
        }
        return List.of();
    }

    private static String stringArg(Map<String, Object> args, String key) {
        Object v = args.get(key);
        return v != null ? String.valueOf(v) : null;
    }
}
```

`ReplayResult.java`：

```java
@Data
@Builder
public class ReplayResult {
    private boolean passed;
    private List<AssertionResult> assertions;
    private List<ActualToolCall> actualToolCalls;
    private ActualConclusion actualConclusion;
    private Long durationMs;
    private String errorMessage;
}
```

- [ ] **Step 5: 运行测试通过**

```bash
mvn test -pl mc-agent -Dtest=AssertionEngineTest -q
```

Expected: BUILD SUCCESS, 2 tests passed

- [ ] **Step 6: Commit**

```bash
git add mc-agent/pom.xml mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ \
        mc-agent/src/test/java/cn/mallcoo/ai/agent/replay/
git commit -m "feat(replay): AssertionEngine 与单元测试"
```

---

### Task 4: EnvironmentSnapshotBuilder

**Files:**
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/EnvironmentSnapshotBuilder.java`

- [ ] **Step 1: 实现环境快照构建**

复用 `BusinessConfigService`、`BusinessPluginService`、`PromptTemplateRepository`，逻辑对齐 `PromptMiddleware.buildEnabledSourcesSection` + 插件段落：

```java
package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.config.service.BusinessPluginService;
import cn.mallcoo.ai.storage.document.BusinessConfig;
import cn.mallcoo.ai.storage.document.BusinessPlugin;
import cn.mallcoo.ai.storage.repository.PromptTemplateRepository;
import cn.mallcoo.ai.storage.replay.*;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Component;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.time.Instant;
import java.util.*;

@Component
@RequiredArgsConstructor
public class EnvironmentSnapshotBuilder {

    private static final String TEMPLATE_KEY = "master_system_default";

    private final PromptTemplateRepository promptTemplateRepository;
    private final BusinessConfigService businessConfigService;
    private final BusinessPluginService businessPluginService;

    public EnvironmentSnapshot build(List<String> businessTags, String promptSuffixMerged) {
        String basePrompt = promptTemplateRepository.findByTemplateKey(TEMPLATE_KEY)
                .map(t -> t.getContent())
                .orElse("");
        String finalPrompt = basePrompt.replace("{prompt_suffix}", promptSuffixMerged != null ? promptSuffixMerged : "");
        Map<String, BusinessConfigSnapshot> configs = new LinkedHashMap<>();
        for (String tag : businessTags) {
            businessConfigService.getByCode(tag).ifPresent(c -> configs.put(tag, toSnapshot(c, tag)));
        }
        return EnvironmentSnapshot.builder()
                .promptTemplateKey(TEMPLATE_KEY)
                .promptContent(finalPrompt)
                .promptContentHash(sha256(finalPrompt))
                .businessConfigHash(sha256(configs.toString()))
                .businessConfigs(configs)
                .capturedAt(Instant.now())
                .build();
    }

    private BusinessConfigSnapshot toSnapshot(BusinessConfig c, String tag) {
        List<String> enabled = new ArrayList<>();
        if (isEnabled(c.getBizLogConfig())) enabled.add("biz_log");
        if (isEnabled(c.getTraceConfig())) enabled.add("trace");
        if (isEnabled(c.getCentralLogConfig())) enabled.add("central_log");
        if (isEnabled(c.getOperateLogConfig())) enabled.add("operate_log");
        List<PluginSnapshot> plugins = businessPluginService.findByBusinessTag(tag).stream()
                .map(p -> PluginSnapshot.builder()
                        .pluginCode(p.getPluginCode())
                        .pluginName(p.getPluginName())
                        .description(p.getDescription())
                        .build())
                .toList();
        return BusinessConfigSnapshot.builder()
                .businessCode(tag)
                .businessName(c.getBusinessName())
                .enabledSources(enabled)
                .plugins(plugins)
                .build();
    }

    private static boolean isEnabled(Object cfg) {
        if (cfg == null) return false;
        try {
            var m = cfg.getClass().getMethod("getEnabled");
            return Boolean.TRUE.equals(m.invoke(cfg));
        } catch (ReflectiveOperationException e) {
            return false;
        }
    }

    private static String sha256(String input) {
        try {
            byte[] hash = MessageDigest.getInstance("SHA-256")
                    .digest(input.getBytes(StandardCharsets.UTF_8));
            return HexFormat.of().formatHex(hash);
        } catch (Exception e) {
            return "";
        }
    }
}
```

在 `mc-storage/.../replay/PluginSnapshot.java` 补全字段：`pluginCode`、`pluginName`、`description`。

- [ ] **Step 2: 编译**

```bash
mvn compile -pl mc-agent -am -q
```

- [ ] **Step 3: Commit**

```bash
git add mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/EnvironmentSnapshotBuilder.java \
        mc-storage/src/main/java/cn/mallcoo/ai/storage/replay/PluginSnapshot.java
git commit -m "feat(replay): EnvironmentSnapshotBuilder"
```

---

### Task 5: ExpectationDraftBuilder

**Files:**
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ExpectationDraftBuilder.java`

- [ ] **Step 1: 从 golden + toolAudits 生成断言草稿**

```java
package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.replay.*;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;

@Component
public class ExpectationDraftBuilder {

    public FixtureExpectation fromGolden(GoldenConclusion golden, List<ToolAuditSnapshot> audits) {
        List<ToolCallExpectation> toolCalls = new ArrayList<>();
        int seq = 1;
        for (ToolAuditSnapshot audit : audits) {
            String source = audit.getPluginCode() != null && !audit.getPluginCode().isBlank()
                    ? "plugin:" + audit.getPluginCode()
                    : audit.getToolType();
            toolCalls.add(ToolCallExpectation.builder()
                    .seq(seq++)
                    .tool("query_data_sources")
                    .optional(false)
                    .args(ToolCallArgsExpectation.builder()
                            .businessTag(audit.getBusinessTag())
                            .sourcesContain(List.of(source))
                            .build())
                    .build());
        }
        List<FaultCategory> categories = new ArrayList<>();
        if (golden != null && golden.getFaultCategory() != null
                && golden.getFaultCategory() != FaultCategory.UNKNOWN) {
            categories.add(golden.getFaultCategory());
        }
        return FixtureExpectation.builder()
                .toolCalls(toolCalls)
                .maxAskUserCalls(1)
                .forbidDisabledSource(true)
                .faultCategoryIn(categories)
                .minConfidence(golden != null ? golden.getConfidenceScore() : null)
                .build();
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ExpectationDraftBuilder.java
git commit -m "feat(replay): ExpectationDraftBuilder 断言草稿生成"
```

---

### Task 6: FixtureImporter

**Files:**
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/FixtureImportRequest.java`
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/FixtureImportResult.java`
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/FixtureImporter.java`
- Create: `mc-agent/src/test/java/cn/mallcoo/ai/agent/replay/FixtureImporterTest.java`

- [ ] **Step 1: 写 `FixtureImporterTest`（映射逻辑）**

测试 `mapAuditToSnapshot` 静态方法或 package-private 方法：给定 `QueryAudit` 列表，验证 `seq` 递增、`mockUrlKey` 格式为 `{toolType}:{businessTag}:{seq}`。

- [ ] **Step 2: 实现 `FixtureImporter`**

核心逻辑：

```java
@Component
@RequiredArgsConstructor
public class FixtureImporter {

    private final BizOperationRecordRepository operationRecordRepository;
    private final QueryAuditRepository queryAuditRepository;
    private final ChatMessageRepository chatMessageRepository;
    private final ReplayFixtureRepository replayFixtureRepository;
    private final EnvironmentSnapshotBuilder environmentSnapshotBuilder;
    private final ExpectationDraftBuilder expectationDraftBuilder;

    public FixtureImportResult importFromSession(FixtureImportRequest req, String operatorId, String operatorName) {
        List<String> warnings = new ArrayList<>();
        BizOperationRecord record = operationRecordRepository.findBySessionId(req.getSessionId())
                .stream().findFirst()
                .orElse(null);
        if (record == null) {
            throw new IllegalArgumentException("会话不存在或无排障记录");
        }
        List<QueryAudit> audits = queryAuditRepository
                .findBySessionIdOrderByCreatedAtDesc(req.getSessionId());
        Collections.reverse(audits); // 升序
        if (audits.isEmpty()) {
            warnings.add("mc_query_audit 无记录，需人工补工具快照与断言");
        }
        List<ToolAuditSnapshot> toolAudits = mapAudits(audits);
        GoldenConclusion golden = toGolden(record);
        List<String> businessTags = record.getBusinessTags() != null
                ? record.getBusinessTags() : List.of();
        EnvironmentSnapshot env = req.isIncludeEnvironmentSnapshot()
                ? environmentSnapshotBuilder.build(businessTags, "")
                : null;
        FixtureExpectation expectation = req.isAutoGenerateExpectation()
                ? expectationDraftBuilder.fromGolden(golden, toolAudits)
                : null;
        String title = req.getTitle() != null && !req.getTitle().isBlank()
                ? req.getTitle()
                : truncate(record.getQuestion(), 50);
        Instant now = Instant.now();
        ReplayFixture fixture = ReplayFixture.builder()
                .title(title)
                .description(req.getDescription())
                .businessTags(businessTags)
                .tags(req.getTags() != null ? req.getTags() : List.of())
                .status(FixtureStatus.DRAFT)
                .source(req.getSource() != null ? req.getSource() : FixtureSource.IMPORT_SESSION)
                .sourceSessionId(req.getSessionId())
                .sourceOperationRecordId(record.getId())
                .createdBy(operatorId)
                .createdByName(operatorName)
                .mallId(record.getMallId())
                .question(record.getQuestion())
                .conversationHistory(mapHistory(record))
                .toolAudits(toolAudits)
                .environment(env)
                .expectation(expectation)
                .golden(golden)
                .createdAt(now)
                .updatedAt(now)
                .build();
        replayFixtureRepository.save(fixture);
        return FixtureImportResult.builder()
                .id(fixture.getId())
                .status(fixture.getStatus())
                .sourceSessionId(fixture.getSourceSessionId())
                .toolAuditCount(toolAudits.size())
                .warnings(warnings)
                .build();
    }

    public FixtureImportResult importFromRecord(String operationRecordId, FixtureImportRequest req,
                                                 String operatorId, String operatorName) {
        BizOperationRecord record = operationRecordRepository.findById(operationRecordId)
                .orElseThrow(() -> new IllegalArgumentException("排障记录不存在"));
        FixtureImportRequest merged = req.toBuilder()
                .sessionId(record.getSessionId())
                .source(FixtureSource.IMPORT_FEEDBACK)
                .build();
        if (merged.getTags() == null || merged.getTags().isEmpty()) {
            merged.setTags(List.of("negative"));
        }
        return importFromSession(merged, operatorId, operatorName);
    }
}
```

`mapAudits`：遍历 audit，`mockUrlKey = toolType + ":" + businessTag + ":" + seq`。

`mapHistory`：优先 `record.getConversationHistory()`，否则 `chatMessageRepository.findBySessionIdOrderBySeqAsc`。

- [ ] **Step 3: 运行测试**

```bash
mvn test -pl mc-agent -Dtest=FixtureImporterTest,AssertionEngineTest -q
```

- [ ] **Step 4: Commit**

```bash
git add mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/FixtureImporter*.java \
        mc-agent/src/test/java/cn/mallcoo/ai/agent/replay/FixtureImporterTest.java
git commit -m "feat(replay): FixtureImporter 会话导入"
```

---

### Task 7: ReplayWebClientFilter（Mock HTTP）

**Files:**
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ReplayContext.java`
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ReplayContextHolder.java`
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ReplayWebClientFilter.java`
- Modify: `mc-tools/src/main/java/cn/mallcoo/ai/tools/ToolsAutoConfiguration.java`

- [ ] **Step 1: ReplayContext + ThreadLocal 持有器**

```java
@Data
@Builder
public class ReplayContext {
    private String fixtureId;
    private List<ToolAuditSnapshot> toolAudits;
    private int auditIndex; // 当前匹配序号，原子递增
    private boolean skipAuditWrite; // true：工具层跳过 mc_query_audit 写入
}
```

`ReplayContextHolder` 用 `ThreadLocal<ReplayContext>` 提供 `get/set/clear`。

- [ ] **Step 2: WebClient ExchangeFilter**

```java
@Component
public class ReplayWebClientFilter implements ExchangeFilterFunction {

    @Override
    public Mono<ClientResponse> filter(ClientRequest request, ExchangeFunction next) {
        ReplayContext ctx = ReplayContextHolder.get();
        if (ctx == null || ctx.getToolAudits() == null) {
            return next.exchange(request);
        }
        int idx = ctx.getAuditIndex();
        if (idx >= ctx.getToolAudits().size()) {
            return Mono.error(new IllegalStateException("回放 Mock 快照已用完"));
        }
        ToolAuditSnapshot snap = ctx.getToolAudits().get(idx);
        ctx.setAuditIndex(idx + 1);
        String body = snap.getResponseSnapshot() != null ? snap.getResponseSnapshot() : "{}";
        ClientResponse response = ClientResponse.create(
                        snap.getStatusCode() != null && snap.getStatusCode().equals("success")
                                ? HttpStatus.OK : HttpStatus.OK)
                .header("Content-Type", "application/json")
                .body(body)
                .build();
        return Mono.just(response);
    }
}
```

- [ ] **Step 3: 注册到 WebClient.Builder**

修改 `ToolsAutoConfiguration`：

```java
@Bean
public WebClient.Builder webClientBuilder(ObjectProvider<ReplayWebClientFilter> replayFilter) {
    WebClient.Builder builder = WebClient.builder();
    replayFilter.ifAvailable(f -> builder.filter(f));
    return builder;
}
```

`ReplayWebClientFilter` 放在 `mc-agent`，需在 `mc-tools/pom.xml` 避免反向依赖——**改法**：在 `mc-gateway` 或 `mc-agent` 提供 `@Configuration` 覆盖 `WebClient.Builder` bean（`@ConditionalOnMissingBean` 已被 tools 使用，agent 模块后加载时追加 filter bean 包装）。

**推荐**：在 `mc-agent` 新建 `ReplayAutoConfiguration`，定义：

```java
@Bean
@Primary
public WebClient.Builder replayAwareWebClientBuilder(ReplayWebClientFilter filter,
        @Autowired(required = false) WebClient.Builder existing) {
    WebClient.Builder base = existing != null ? existing : WebClient.builder();
    return base.filter(filter);
}
```

- [ ] **Step 4: AbstractFunctionTool 跳过审计（回放模式）**

修改 `mc-tools/.../AbstractFunctionTool.java` 的 `saveAudit` 调用处：

```java
if (ReplayContextHolder.isSkipAudit()) {
    return;
}
```

为此在 `mc-tools` 增加接口 `AuditWriteGuard`（避免 mc-tools 依赖 mc-agent）：

```java
// mc-tools/.../base/AuditWriteGuard.java
public interface AuditWriteGuard {
    boolean skipAudit();
}
```

`mc-agent` 实现 `ReplayAuditWriteGuard`，读取 `ReplayContextHolder`。

- [ ] **Step 5: 编译**

```bash
mvn compile -pl mc-gateway -am -q
```

- [ ] **Step 6: Commit**

```bash
git add mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ReplayContext*.java \
        mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ReplayWebClientFilter.java \
        mc-agent/src/main/java/cn/mallcoo/ai/agent/config/ReplayAutoConfiguration.java \
        mc-tools/src/main/java/cn/mallcoo/ai/tools/base/AuditWriteGuard.java
git commit -m "feat(replay): ReplayWebClientFilter Mock HTTP 与审计跳过"
```

---

### Task 8: ReplaySemiExecutor

**Files:**
- Create: `mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ReplaySemiExecutor.java`

- [ ] **Step 1: 实现 SEMI 执行**

不调用 LLM。从 `fixture.expectation.toolCalls` 或 `toolAudits` 构造 `QuerySpec` 列表，调用 `ParallelQueryDispatcher.dispatch()`：

```java
@Component
@RequiredArgsConstructor
@Slf4j
public class ReplaySemiExecutor {

    private final ParallelQueryDispatcher dispatcher;
    private final AssertionEngine assertionEngine;

    public ReplayResult execute(ReplayFixture fixture) {
        long start = System.currentTimeMillis();
        ReplayContextHolder.set(ReplayContext.builder()
                .fixtureId(fixture.getId())
                .toolAudits(fixture.getToolAudits())
                .auditIndex(0)
                .skipAuditWrite(true)
                .build());
        try {
            List<ActualToolCall> actualCalls = new ArrayList<>();
            List<QuerySpec> specs = buildSpecsFromFixture(fixture);
            int seq = 1;
            for (QuerySpec spec : specs) {
                // 构造最小 TroubleshootingContext（mallId、sink 可 null）
                var results = dispatcher.dispatch(List.of(spec), ...);
                actualCalls.add(ActualToolCall.builder()
                        .seq(seq++)
                        .tool("query_data_sources")
                        .args(Map.of(
                                "businessTag", spec.businessTag(),
                                "sources", List.of(spec.source())))
                        .build());
            }
            // SEMI 模式结论用 golden 或空，仅验证工具链
            ActualConclusion conclusion = fixture.getGolden() != null
                    ? ActualConclusion.builder()
                        .faultCategory(fixture.getGolden().getFaultCategory())
                        .confidenceScore(fixture.getGolden().getConfidenceScore())
                        .conclusionText(fixture.getGolden().getConclusionText())
                        .build()
                    : null;
            ReplayResult result = assertionEngine.evaluate(
                    fixture.getExpectation(), actualCalls, conclusion);
            result.setDurationMs(System.currentTimeMillis() - start);
            return result;
        } catch (Exception e) {
            return ReplayResult.builder()
                    .passed(false)
                    .errorMessage(e.getMessage())
                    .durationMs(System.currentTimeMillis() - start)
                    .build();
        } finally {
            ReplayContextHolder.clear();
        }
    }
}
```

实现 `buildSpecsFromFixture`：解析 `toolAudits[].requestParams` JSON 提取 `mallId/userId/mobile/timeStart/timeEnd` 填入 `ToolRequest`。

- [ ] **Step 2: Commit**

```bash
git add mc-agent/src/main/java/cn/mallcoo/ai/agent/replay/ReplaySemiExecutor.java
git commit -m "feat(replay): ReplaySemiExecutor SEMI 单用例回放"
```

---

### Task 9: ReplayFixtureController REST API

**Files:**
- Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/dto/replay/FixtureImportRequestDto.java`
- Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/dto/replay/FixtureUpdateRequestDto.java`
- Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/ReplayFixtureController.java`

- [ ] **Step 1: 实现 Controller**

路径前缀 `@RequestMapping("/api/replay")`，鉴权模式复制 `AuditController`：

| 端点 | 实现要点 |
|---|---|
| `GET /fixtures` | `MongoTemplate` 分页；`status`/`businessTag`/`tag`/`keyword`（title question 正则）筛选；**不按 operatorId 过滤** |
| `GET /fixtures/{id}` | `findById` |
| `POST /fixtures/import` | body → `FixtureImporter.importFromSession` |
| `POST /fixtures/import-from-record` | body `{operationRecordId, ...}` |
| `PUT /fixtures/{id}` | 仅更新 title/description/tags/expectation |
| `PATCH /fixtures/{id}/status` | body `{status: "ACTIVE"}` |
| `DELETE /fixtures/{id}` | 仅 `DRAFT` 且 `createdBy` 匹配 |
| `GET /fixtures/{id}/export` | `Content-Disposition: attachment`，返回 fixture JSON |
| `POST /fixtures/{id}/replay` | 调 `ReplaySemiExecutor.execute`，返回 `ReplayResult` |
| `GET /import-candidates` | 查 `BizOperationRecord`：`operatorId` 过滤；`reason=bad_feedback` → `agentFeedback=bad`；`low_confidence` → `confidenceScore<80`；`unknown_category` → `faultCategory=UNKNOWN`；标记 `alreadyImported` |

- [ ] **Step 2: 手动验证（本地启动后）**

```bash
curl -s -b "mp_session=DEV_SESSION" \
  "http://localhost:8080/api/replay/fixtures?page=0&size=10"
```

Expected: `{"total":0,"items":[]}` 或已有数据

- [ ] **Step 3: Commit**

```bash
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/ReplayFixtureController.java \
        mc-gateway/src/main/java/cn/mallcoo/ai/gateway/dto/replay/
git commit -m "feat(replay): ReplayFixtureController REST API"
```

---

### Task 10: 前端 API 与路由

**Files:**
- Modify: `mc-frontend/src/api/index.ts`
- Modify: `mc-frontend/src/router.ts`
- Modify: `mc-frontend/src/App.vue`
- Modify: `mc-frontend/src/views/TroubleshootView.vue`（侧边栏导航）

- [ ] **Step 1: api/index.ts 追加**

```ts
export const fetchReplayFixtures = (params?: Record<string, unknown>) =>
  http.get('/replay/fixtures', { params })
export const fetchReplayFixture = (id: string) =>
  http.get(`/replay/fixtures/${id}`)
export const importReplayFixture = (data: Record<string, unknown>) =>
  http.post('/replay/fixtures/import', data)
export const importReplayFixtureFromRecord = (data: Record<string, unknown>) =>
  http.post('/replay/fixtures/import-from-record', data)
export const updateReplayFixture = (id: string, data: Record<string, unknown>) =>
  http.put(`/replay/fixtures/${id}`, data)
export const patchReplayFixtureStatus = (id: string, status: string) =>
  http.patch(`/replay/fixtures/${id}/status`, { status })
export const deleteReplayFixture = (id: string) =>
  http.delete(`/replay/fixtures/${id}`)
export const exportReplayFixture = (id: string) =>
  http.get(`/replay/fixtures/${id}/export`, { responseType: 'blob' })
export const replayFixtureSemi = (id: string) =>
  http.post(`/replay/fixtures/${id}/replay`)
export const fetchReplayImportCandidates = (params?: Record<string, unknown>) =>
  http.get('/replay/import-candidates', { params })
```

- [ ] **Step 2: router.ts 增加路由**

```ts
{ path: '/replay', component: () => import('./views/ReplayView.vue') },
```

- [ ] **Step 3: App.vue 导航增加链接**

在审计日志后：`<router-link to="/replay">回放测试</router-link>`

- [ ] **Step 4: Commit**

```bash
git add mc-frontend/src/api/index.ts mc-frontend/src/router.ts mc-frontend/src/App.vue \
        mc-frontend/src/views/TroubleshootView.vue
git commit -m "feat(replay): 前端 API 与路由"
```

---

### Task 11: ReplayView.vue（用例库 + 导入候选）

**Files:**
- Create: `mc-frontend/src/views/ReplayView.vue`

- [ ] **Step 1: 页面骨架**

左侧 `el-tabs tab-position="left"`：`用例库` / `导入候选`（Phase 1 不含回放任务 Tab）。

**用例库 Tab**（参考 `AuditView.vue` 筛选 + `FaultsView.vue` 表格）：
- 筛选：status（DRAFT/ACTIVE/ARCHIVED）、businessTag（`useBusinessOptions`）、tag、keyword
- 表格列：标题、业务 tags、标签、来源、工具快照数、状态、更新时间、操作
- 操作：详情、激活、归档、导出、删除（DRAFT）、**执行回放**
- 顶部：「从会话导入」Dialog（输入 sessionId）

**导入候选 Tab**：
- 筛选 reason：`bad_feedback` / `low_confidence` / `unknown_category`
- 表格：问题、点踩原因、置信度、分类、已导入、操作（一键导入）
- 导入成功 `ElMessage.success` 并跳转用例库

- [ ] **Step 2: 详情 Drawer（宽 60%）**

`el-tabs`：基本信息 / 输入快照 / 工具快照 / 期望断言 / 金标准结论 / **回放结果**

期望断言 Tab：可编辑表单（工具调用列表 + 分类 checkbox 复用 `FAULT_CATEGORY_OPTIONS` + 关键词 tags）

保存 → `updateReplayFixture`；激活 → `patchReplayFixtureStatus(id, 'ACTIVE')`

执行回放 → `replayFixtureSemi(id)` → 结果展示在「回放结果」Tab（断言列表 ✓/✗）

- [ ] **Step 3: 本地验证**

```bash
cd mc-frontend && npm run dev
```

访问 `http://localhost:5173/a/troubleshooting/replay`，确认页面加载、列表 API 无 404。

- [ ] **Step 4: Commit**

```bash
git add mc-frontend/src/views/ReplayView.vue
git commit -m "feat(replay): ReplayView 用例库与导入候选"
```

---

### Task 12: 端到端验证

- [ ] **Step 1: 编译打包**

```bash
mvn clean package -pl mc-gateway -am -DskipTests
cd mc-frontend && npm run build
```

Expected: BUILD SUCCESS

- [ ] **Step 2: 按设计文档验证清单执行**

1. 从点踩 `operationRecordId` 导入 → fixture `DRAFT` 含 toolAudits
2. 编辑期望断言 → PUT 保存 → PATCH 激活 `ACTIVE`
3. POST `/fixtures/{id}/replay` SEMI → 返回 `passed` / assertions
4. 故意改错 `sourcesContain` → 回放 `passed=false`
5. 回放后 `mc_query_audit` 无新增（同 sessionId 条数不变）
6. GET export → JSON 含 `toolAudits` + `expectation`

- [ ] **Step 3: Commit（如有验证修复）**

```bash
git commit -m "fix(replay): Phase 1 验证修复"
```

---

## Phase 2 预告（不在本计划执行）

| 任务 | 内容 |
|---|---|
| ReplayRunController | 批次创建/取消/列表 |
| ReplayExecutor @Async | 多 fixture 并行 |
| FULL 模式 | `MasterAgent.startReplayLoop` 真 LLM |
| ReplayView 回放任务 Tab | 批次 UI + 结果对比 Drawer |
| 跨页面联动 | 点踩/历史/审计「收录用例」 |
| 更新 `docs/详细设计.md` | 合并 replay API 章节 |

---

## Spec 覆盖自检

| Spec 章节 | 本计划 Task |
|---|---|
| mc_replay_fixture | Task 1-2 |
| mc_replay_run / run_item 模型 | Task 2（仅模型） |
| FixtureImporter 映射 | Task 6 |
| import-candidates API | Task 9 |
| SEMI 回放 | Task 7-8 |
| AssertionEngine | Task 3 |
| 不写生产审计 | Task 7 AuditWriteGuard |
| 前端用例库 + 导入候选 | Task 10-11 |
| 验证清单 | Task 12 |
| ReplayRun 批次 / FULL / DIFF | Phase 2 |
| SSE 进度 | Phase 3 |

---

## 执行选项

**Plan complete and saved to `docs/superpowers/plans/2026-07-09-replay-testing.md`. Two execution options:**

1. **Subagent-Driven（推荐）** — 每个 Task 派发独立 subagent，任务间做代码审查，迭代快
2. **Inline Execution** — 在本会话按 Task 1→12 顺序直接实现，每 2~3 个 Task 设检查点

**Which approach?**
