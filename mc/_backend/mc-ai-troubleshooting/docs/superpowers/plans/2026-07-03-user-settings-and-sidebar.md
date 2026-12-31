# 用户设置中心与全局侧边栏 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 全局左侧边栏 + 左下角头像菜单（账号信息/设置/退出）+ 设置抽屉（通用/账号/主题/系统设置），新增用户偏好与全局系统设置两套 Mongo 存储，系统设置/提示词改动审计留痕。

**Architecture:** mc-storage 加 3 张文档（UserPreference/SystemSetting/SettingAudit）+ PromptTemplate 加 `customized` 字段；mc-config 加 `SystemSettingService`（mc-agent 的 AgentAutoConfiguration 与 mc-gateway controller 共用）；mc-gateway 加偏好服务与 3 个 controller；前端重构为左 sidebar 布局、抽离 `useChatSessions` composable、新建主题 store 与设置抽屉。

**Tech Stack:** Spring Boot 3.3.5 / Spring Data MongoDB / Vue 3 + Element Plus 2.14（dark css）/ Pinia / TypeScript

**测试策略说明：** 后端有 `spring-boot-starter-test` 但仓库零测试；对纯逻辑 Service 用 JUnit+Mockito 单测，Controller 与前端用手动验证（curl / UI）。前端无测试运行器，不新增。

**Spec:** `docs/superpowers/specs/2026-07-03-user-settings-and-sidebar-design.md`

---

## Phase 1 — 后端存储层（mc-storage）

### Task 1: UserPreference 文档 + Repository

**Files:**
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/document/UserPreference.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/UserPreferenceRepository.java`

- [ ] **Step 1: 写 UserPreference 文档**

```java
package cn.mallcoo.ai.storage.document;

import lombok.*;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;

/** 运营人员个人偏好（per-operator），以 operatorId 为键 */
@Data @Builder @NoArgsConstructor @AllArgsConstructor
@Document("mc_user_preference")
public class UserPreference {
    @Id
    private String id;                 // = operatorId
    @Indexed(unique = true)
    private String operatorId;
    /** "light" | "dark"，默认 "light" */
    private String themeMode;
    /** 一期无推送通道，仅持久化开关 */
    private Boolean notificationEnabled;
    private Instant updatedAt;
}
```

- [ ] **Step 2: 写 Repository**

```java
package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.UserPreference;
import org.springframework.data.mongodb.repository.MongoRepository;

public interface UserPreferenceRepository extends MongoRepository<UserPreference, String> {
    UserPreference findByOperatorId(String operatorId);
}
```

- [ ] **Step 3: 编译**

Run: `mvn -pl mc-storage -am compile -q`
Expected: 无输出（成功）

- [ ] **Step 4: Commit**

```bash
git add mc-storage/src/main/java/cn/mallcoo/ai/storage/document/UserPreference.java mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/UserPreferenceRepository.java
git commit -m "feat(storage): UserPreference 文档与 repository"
```

### Task 2: SystemSetting 文档 + Repository

**Files:**
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/document/SystemSetting.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/SystemSettingRepository.java`

- [ ] **Step 1: 写 SystemSetting 文档（单文档，id 固定 "global"）**

```java
package cn.mallcoo.ai.storage.document;

import lombok.*;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;

/** 全局系统设置（单文档，id 固定 "global"）；字段空表示退回 properties 默认 */
@Data @Builder @NoArgsConstructor @AllArgsConstructor
@Document("mc_system_setting")
public class SystemSetting {
    @Id
    private String id;                 // 固定 "global"
    /** "providerCode:modelName"，空退回 mallcoo.agent.model-name */
    private String defaultModel;
    /** 空=走供应商默认 temperature */
    private Double temperature;
    /** 空=退回 8 */
    private Integer maxLoopRounds;
    /** 空=退回 30（ParallelQueryDispatcher 超时秒） */
    private Integer queryTimeoutSec;
    private Instant updatedAt;
    private String updatedBy;
}
```

- [ ] **Step 2: 写 Repository**

```java
package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.SystemSetting;
import org.springframework.data.mongodb.repository.MongoRepository;

public interface SystemSettingRepository extends MongoRepository<SystemSetting, String> {
}
```

- [ ] **Step 3: 编译 + Commit**

```bash
mvn -pl mc-storage -am compile -q
git add mc-storage/src/main/java/cn/mallcoo/ai/storage/document/SystemSetting.java mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/SystemSettingRepository.java
git commit -m "feat(storage): SystemSetting 文档与 repository"
```

### Task 3: SettingAudit 文档 + Repository

**Files:**
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/document/SettingAudit.java`
- Create: `mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/SettingAuditRepository.java`

- [ ] **Step 1: 写 SettingAudit 文档**

```java
package cn.mallcoo.ai.storage.document;

import lombok.*;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;

/** 系统设置/提示词变更审计流水，只增不删 */
@Data @Builder @NoArgsConstructor @AllArgsConstructor
@Document("mc_setting_audit")
public class SettingAudit {
    @Id
    private String id;
    /** "system_setting" | "prompt" */
    private String scope;
    /** "defaultModel" / "temperature" / "master_system_default" 等 */
    private String key;
    /** JSON 序列化旧值，截断 4000 字符 */
    private String before;
    /** JSON 序列化新值，截断 4000 字符 */
    private String after;
    private String operatorId;
    private String operatorName;
    private Instant at;
}
```

- [ ] **Step 2: 写 Repository**

```java
package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.SettingAudit;
import org.springframework.data.mongodb.repository.MongoRepository;

public interface SettingAuditRepository extends MongoRepository<SettingAudit, String> {
}
```

- [ ] **Step 3: 编译 + Commit**

```bash
mvn -pl mc-storage -am compile -q
git add mc-storage/src/main/java/cn/mallcoo/ai/storage/document/SettingAudit.java mc-storage/src/main/java/cn/mallcoo/ai/storage/repository/SettingAuditRepository.java
git commit -m "feat(storage): SettingAudit 审计文档与 repository"
```

### Task 4: PromptTemplate 加 customized 字段

**Files:**
- Modify: `mc-storage/src/main/java/cn/mallcoo/ai/storage/document/PromptTemplate.java`

- [ ] **Step 1: 加 customized 字段**

在 `PromptTemplate` 类中 `description` 字段后追加：

```java
    /** true=已被运行时手动编辑，PromptTemplateInitializer 跳过覆盖 */
    private Boolean customized;
```

（`Boolean` 而非 `boolean`，缺省 null，兼容存量文档；Initializer 与 service 按 `Boolean.TRUE` 判断）

- [ ] **Step 2: 编译 + Commit**

```bash
mvn -pl mc-storage -am compile -q
git add mc-storage/src/main/java/cn/mallcoo/ai/storage/document/PromptTemplate.java
git commit -m "feat(storage): PromptTemplate 加 customized 标志位"
```

---

## Phase 2 — SystemSettingService 与 Agent 接入（mc-config / mc-agent）

### Task 5: SystemSettingService（mc-config）

**Files:**
- Create: `mc-config/src/main/java/cn/mallcoo/ai/config/service/SystemSettingService.java`
- Create: `mc-config/src/test/java/cn/mallcoo/ai/config/service/SystemSettingServiceTest.java`

- [ ] **Step 1: 写失败单测（缺省回退 + 字段级 diff）**

```java
package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.SettingAudit;
import cn.mallcoo.ai.storage.document.SystemSetting;
import cn.mallcoo.ai.storage.repository.SettingAuditRepository;
import cn.mallcoo.ai.storage.repository.SystemSettingRepository;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;

import java.util.Optional;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

class SystemSettingServiceTest {

    private final SystemSettingRepository repo = mock(SystemSettingRepository.class);
    private final SettingAuditRepository audit = mock(SettingAuditRepository.class);
    private final SystemSettingService svc = new SystemSettingService(repo, audit,
            "deepseek:deepseek-chat", 8, 30);

    @Test
    void get_文档不存在时退回properties默认() {
        when(repo.findById("global")).thenReturn(Optional.empty());
        SystemSetting s = svc.get();
        assertEquals("deepseek:deepseek-chat", s.getDefaultModel());
        assertEquals(8, s.getMaxLoopRounds());
        assertEquals(30, s.getQueryTimeoutSec());
        assertNull(s.getTemperature());
    }

    @Test
    void save_仅变更字段写审计() {
        SystemSetting existing = SystemSetting.builder().id("global")
                .defaultModel("deepseek:deepseek-chat").maxLoopRounds(8).queryTimeoutSec(30)
                .temperature(null).build();
        when(repo.findById("global")).thenReturn(Optional.of(existing));

        SystemSetting patch = SystemSetting.builder()
                .defaultModel("deepseek:deepseek-chat")   // 未变
                .temperature(0.7)                          // 变更
                .maxLoopRounds(8)                          // 未变
                .queryTimeoutSec(60)                       // 变更
                .build();
        svc.save(patch, "u1", "张三");

        ArgumentCaptor<SettingAudit> cap = ArgumentCaptor.forClass(SettingAudit.class);
        verify(audit, times(2)).save(cap.capture());   // temperature + queryTimeoutSec 两条
        assertTrue(cap.getAllValues().stream().anyMatch(a -> "temperature".equals(a.getKey())));
        assertTrue(cap.getAllValues().stream().anyMatch(a -> "queryTimeoutSec".equals(a.getKey())));
    }
}
```

- [ ] **Step 2: 跑测试确认失败**

Run: `mvn -pl mc-config -am test -Dtest=SystemSettingServiceTest -q`
Expected: FAIL（`SystemSettingService` 不存在）

- [ ] **Step 3: 写 SystemSettingService**

```java
package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.SettingAudit;
import cn.mallcoo.ai.storage.document.SystemSetting;
import cn.mallcoo.ai.storage.repository.SettingAuditRepository;
import cn.mallcoo.ai.storage.repository.SystemSettingRepository;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.time.Instant;
import java.util.Optional;

/**
 * 全局系统设置读写。
 * - get(): Mongo 缺文档/缺字段时退回 @Value 默认
 * - save(): 字段级 before/after diff，仅变更字段写 mc_setting_audit
 */
@Slf4j
@Service
public class SystemSettingService {

    private final SystemSettingRepository repo;
    private final SettingAuditRepository auditRepo;
    private final String defaultModelName;
    private final int defaultMaxLoopRounds;
    private final int defaultQueryTimeoutSec;

    public SystemSettingService(SystemSettingRepository repo, SettingAuditRepository auditRepo,
                                @Value("${mallcoo.agent.model-name:}") String defaultModelName,
                                @Value("${mallcoo.agent.max-loop-rounds:8}") int defaultMaxLoopRounds,
                                @Value("${mallcoo.tools.query-timeout-sec:30}") int defaultQueryTimeoutSec) {
        this.repo = repo;
        this.auditRepo = auditRepo;
        this.defaultModelName = defaultModelName;
        this.defaultMaxLoopRounds = defaultMaxLoopRounds;
        this.defaultQueryTimeoutSec = defaultQueryTimeoutSec;
    }

    /** 取当前设置；Mongo 缺失/字段空时用 properties 兜底，永不返回 null 字段（temperature 除外） */
    public SystemSetting get() {
        SystemSetting s = repo.findById("global").orElseGet(() -> new SystemSetting());
        if (s.getDefaultModel() == null) s.setDefaultModel(defaultModelName);
        if (s.getMaxLoopRounds() == null) s.setMaxLoopRounds(defaultMaxLoopRounds);
        if (s.getQueryTimeoutSec() == null) s.setQueryTimeoutSec(defaultQueryTimeoutSec);
        return s;
    }

    /** 保存 patch（仅非 null 字段参与覆盖），字段级 diff 写审计 */
    public SystemSetting save(SystemSetting patch, String operatorId, String operatorName) {
        SystemSetting current = repo.findById("global").orElseGet(() -> SystemSetting.builder().id("global").build());
        Instant now = Instant.now();

        diffAndAudit("defaultModel", current.getDefaultModel(), patch.getDefaultModel(), operatorId, operatorName, now);
        diffAndAudit("temperature", current.getTemperature(), patch.getTemperature(), operatorId, operatorName, now);
        diffAndAudit("maxLoopRounds", current.getMaxLoopRounds(), patch.getMaxLoopRounds(), operatorId, operatorName, now);
        diffAndAudit("queryTimeoutSec", current.getQueryTimeoutSec(), patch.getQueryTimeoutSec(), operatorId, operatorName, now);

        if (patch.getDefaultModel() != null) current.setDefaultModel(patch.getDefaultModel());
        if (patch.getTemperature() != null) current.setTemperature(patch.getTemperature());
        if (patch.getMaxLoopRounds() != null) current.setMaxLoopRounds(patch.getMaxLoopRounds());
        if (patch.getQueryTimeoutSec() != null) current.setQueryTimeoutSec(patch.getQueryTimeoutSec());

        current.setId("global");
        current.setUpdatedAt(now);
        current.setUpdatedBy(operatorId);
        return repo.save(current);
    }

    private void diffAndAudit(String key, Object before, Object after, String operatorId, String operatorName, Instant now) {
        if (after == null) return;                       // patch 未提供该字段，跳过
        if (after.equals(before)) return;                // 未变更
        auditRepo.save(SettingAudit.builder()
                .scope("system_setting")
                .key(key)
                .before(truncate(String.valueOf(before)))
                .after(truncate(String.valueOf(after)))
                .operatorId(operatorId)
                .operatorName(operatorName)
                .at(now)
                .build());
    }

    private static String truncate(String s) {
        if (s == null) return null;
        return s.length() > 4000 ? s.substring(0, 4000) : s;
    }
}
```

- [ ] **Step 4: 跑测试确认通过**

Run: `mvn -pl mc-config -am test -Dtest=SystemSettingServiceTest -q`
Expected: PASS（2 tests）

- [ ] **Step 5: Commit**

```bash
git add mc-config/src/main/java/cn/mallcoo/ai/config/service/SystemSettingService.java mc-config/src/test/java/cn/mallcoo/ai/config/service/SystemSettingServiceTest.java
git commit -m "feat(config): SystemSettingService 字段级 diff 审计 + properties 兜底"
```

### Task 6: AgentAutoConfiguration 接入 SystemSettingService

**Files:**
- Modify: `mc-agent/src/main/java/cn/mallcoo/ai/agent/AgentAutoConfiguration.java`

- [ ] **Step 1: 注入 SystemSettingService，createReActAgent 用动态 maxIters/defaultModel**

在 `AgentAutoConfiguration` 类中：

```java
private final cn.mallcoo.ai.config.service.SystemSettingService systemSettingService;

// 构造器追加参数（若现有是 @RequiredArgsConstructor 或手写，追加该字段即可）
```

`buildAgent` 中 `.maxIters(maxLoopRounds)` 改为：

```java
.maxIters(systemSettingService.get().getMaxLoopRounds())
```

`createReActAgent` 中 `Model model = createModel(spec);` 保持（spec 由会话传入，为空时 `createModel` 内部已退回 `props.getModelName()`）；但为支持运行时改默认模型，`createModel` 第一行：

```java
if (modelSpec == null || modelSpec.isBlank()) {
    modelSpec = systemSettingService.get().getDefaultModel();
}
```

`openAiCompatible` 加 temperature 参数：

```java
private OpenAIChatModel openAiCompatible(String key, String url, String name) {
    Double t = systemSettingService.get().getTemperature();
    var b = OpenAIChatModel.builder()
            .apiKey(key).baseUrl(url).modelName(name).stream(true);
    if (t != null) b.temperature(t);
    return b.build();
}
```

- [ ] **Step 2: ParallelQueryDispatcher 超时改用动态值**

定位 `ParallelQueryDispatcher.dispatch` 中 `30` 秒超时处（grep `30` 或 `Timeout`），替换为：

```java
int timeoutSec = systemSettingService.get().getQueryTimeoutSec();
// CompletableFuture.orTimeout(timeoutSec, TimeUnit.SECONDS)
```

（若 dispatcher 未注入 systemSettingService，追加构造器注入；mc-agent 已依赖 mc-config）

- [ ] **Step 3: 编译**

Run: `mvn -pl mc-agent -am compile -q`
Expected: 无输出

- [ ] **Step 4: Commit**

```bash
git add mc-agent/src/main/java/cn/mallcoo/ai/agent/AgentAutoConfiguration.java mc-agent/src/main/java/cn/mallcoo/ai/agent/**/ParallelQueryDispatcher.java
git commit -m "feat(agent): 模型/轮次/超时/温度从 SystemSettingService 动态读取"
```

---

## Phase 3 — PromptTemplate customized 与 Initializer 改造（mc-gateway）

### Task 7: PromptTemplateInitializer 跳过 customized

**Files:**
- Modify: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/init/PromptTemplateInitializer.java`
- Create: `mc-gateway/src/test/java/cn/mallcoo/ai/gateway/init/PromptTemplateInitializerTest.java`

- [ ] **Step 1: 写失败单测**

```java
package cn.mallcoo.ai.gateway.init;

import cn.mallcoo.ai.storage.document.PromptTemplate;
import cn.mallcoo.ai.storage.repository.PromptTemplateRepository;
import org.junit.jupiter.api.Test;
import org.springframework.core.io.ClassPathResource;

import java.util.Optional;

import static org.mockito.Mockito.*;

class PromptTemplateInitializerTest {

    private final PromptTemplateRepository repo = mock(PromptTemplateRepository.class);
    private final PromptTemplateInitializer init = new PromptTemplateInitializer(repo);

    @Test
    void customized为true时跳过覆盖() {
        PromptTemplate existing = new PromptTemplate();
        existing.setTemplateKey("master_system_default");
        existing.setCustomized(true);
        when(repo.findByTemplateKey("master_system_default")).thenReturn(Optional.of(existing));

        init.run();   // 或实际方法名

        verify(repo, never()).save(any());
    }

    @Test
    void customized为false时按classpath覆盖() {
        PromptTemplate existing = new PromptTemplate();
        existing.setTemplateKey("master_system_default");
        existing.setCustomized(false);
        when(repo.findByTemplateKey("master_system_default")).thenReturn(Optional.of(existing));

        init.run();

        verify(repo).save(argThat(p -> Boolean.FALSE.equals(((PromptTemplate) p).getCustomized())));
    }
}
```

- [ ] **Step 2: 跑测试确认失败**

Run: `mvn -pl mc-gateway -am test -Dtest=PromptTemplateInitializerTest -q`
Expected: FAIL

- [ ] **Step 3: 改 Initializer 逻辑**

读 `PromptTemplateInitializer.java` 现有 run 方法，改为三分支：

```java
PromptTemplate tpl = repo.findByTemplateKey("master_system_default").orElse(null);
String classpathContent = new ClassPathResource("prompts/master_system_prompt.txt")
        .getContentAsString(StandardCharsets.UTF_8);
if (tpl == null) {
    repo.save(PromptTemplate.builder()
            .templateKey("master_system_default")
            .content(classpathContent)
            .description("Master 排障系统提示词")
            .customized(false)
            .updatedAt(Instant.now())
            .build());
} else if (!Boolean.TRUE.equals(tpl.getCustomized())) {
    tpl.setContent(classpathContent);
    tpl.setCustomized(false);
    tpl.setUpdatedAt(Instant.now());
    repo.save(tpl);
    // customized=true 分支：跳过，保留运行时编辑
}
```

（保留原方法名与注解 `@PostConstruct`/`CommandLineRunner` 不变；测试调用名对齐）

- [ ] **Step 4: 跑测试确认通过**

Run: `mvn -pl mc-gateway -am test -Dtest=PromptTemplateInitializerTest -q`
Expected: PASS（2 tests）

- [ ] **Step 5: Commit**

```bash
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/init/PromptTemplateInitializer.java mc-gateway/src/test/java/cn/mallcoo/ai/gateway/init/PromptTemplateInitializerTest.java
git commit -m "feat(gateway): PromptTemplateInitializer customized=true 跳过覆盖"
```

---

## Phase 4 — 后端 Controller 与偏好服务（mc-gateway）

### Task 8: UserPreferenceService

**Files:**
- Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/service/UserPreferenceService.java`

- [ ] **Step 1: 写 service**

```java
package cn.mallcoo.ai.gateway.service;

import cn.mallcoo.ai.storage.document.UserPreference;
import cn.mallcoo.ai.storage.repository.UserPreferenceRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;

import java.time.Instant;

/** 运营人员个人偏好读写；按 operatorId 隔离，缺失返回默认不建文档 */
@Service
@RequiredArgsConstructor
public class UserPreferenceService {

    private final UserPreferenceRepository repo;

    public UserPreference get(String operatorId) {
        UserPreference p = repo.findByOperatorId(operatorId);
        if (p == null) {
            p = new UserPreference();
            p.setOperatorId(operatorId);
            p.setThemeMode("light");
            p.setNotificationEnabled(false);
        }
        return p;
    }

    public UserPreference save(String operatorId, String themeMode, Boolean notificationEnabled) {
        UserPreference p = repo.findByOperatorId(operatorId);
        if (p == null) {
            p = UserPreference.builder().operatorId(operatorId).id(operatorId).build();
        }
        if (themeMode != null) p.setThemeMode(themeMode);
        if (notificationEnabled != null) p.setNotificationEnabled(notificationEnabled);
        p.setUpdatedAt(Instant.now());
        return repo.save(p);
    }
}
```

- [ ] **Step 2: 编译 + Commit**

```bash
mvn -pl mc-gateway -am compile -q
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/service/UserPreferenceService.java
git commit -m "feat(gateway): UserPreferenceService 按 operatorId 隔离"
```

### Task 9: UserPreferenceController

**Files:**
- Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/UserPreferenceController.java`

- [ ] **Step 1: 写 controller**

```java
package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.gateway.service.UserPreferenceService;
import cn.mallcoo.ai.storage.document.UserPreference;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.Map;

@RestController
@RequestMapping("/api/user")
@RequiredArgsConstructor
public class UserPreferenceController {

    private final UserPreferenceService preferenceService;
    private final CurrentUserResolver resolver;

    @GetMapping("/preferences")
    public ResponseEntity<UserPreference> get(@RequestParam(required = false) String mallID,
                                              jakarta.servlet.http.HttpServletRequest req) {
        CurrentUser u = resolver.resolve(req);
        if (u == null) return ResponseEntity.status(401).build();
        return ResponseEntity.ok(preferenceService.get(u.operatorId()));
    }

    @PutMapping("/preferences")
    public ResponseEntity<UserPreference> update(@RequestBody Map<String, Object> body,
                                                 jakarta.servlet.http.HttpServletRequest req) {
        CurrentUser u = resolver.resolve(req);
        if (u == null) return ResponseEntity.status(401).build();
        String themeMode = (String) body.get("themeMode");
        Boolean notif = body.get("notificationEnabled") == null ? null : Boolean.valueOf(body.get("notificationEnabled").toString());
        return ResponseEntity.ok(preferenceService.save(u.operatorId(), themeMode, notif));
    }
}
```

> 注：`CurrentUserResolver` 与 `CurrentUser` record 的实际包路径以仓库现状为准（见 `mc-gateway/.../security/CurrentUserResolver.java`）；import 对齐即可。`mallID` 参数仅占位（与现有 controller 风格一致，由 interceptor 处理）。

- [ ] **Step 2: 编译 + Commit**

```bash
mvn -pl mc-gateway -am compile -q
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/UserPreferenceController.java
git commit -m "feat(gateway): 用户偏好 GET/PUT 接口"
```

### Task 10: SystemSettingController

**Files:**
- Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/SystemSettingController.java`

- [ ] **Step 1: 写 controller（含可选模型清单）**

```java
package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.agent.config.ModelProviderProperties;
import cn.mallcoo.ai.config.service.SystemSettingService;
import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.SystemSetting;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

@RestController
@RequestMapping("/api/system")
@RequiredArgsConstructor
public class SystemSettingController {

    private final SystemSettingService settingService;
    private final ModelProviderProperties providerProps;
    private final CurrentUserResolver resolver;

    @GetMapping("/settings")
    public ResponseEntity<Map<String, Object>> get() {
        SystemSetting s = settingService.get();
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("defaultModel", s.getDefaultModel());
        body.put("temperature", s.getTemperature());
        body.put("maxLoopRounds", s.getMaxLoopRounds());
        body.put("queryTimeoutSec", s.getQueryTimeoutSec());
        // 可选模型清单：providers[].{code,name,models}
        body.put("providers", providerProps.getProviders().stream().map(p ->
                Map.of("code", p.getCode(), "name", p.getName(), "models", p.getModels())).toList());
        return ResponseEntity.ok(body);
    }

    @PutMapping("/settings")
    public ResponseEntity<SystemSetting> update(@RequestBody SystemSetting patch,
                                                jakarta.servlet.http.HttpServletRequest req) {
        CurrentUser u = resolver.resolve(req);
        if (u == null) return ResponseEntity.status(401).build();
        return ResponseEntity.ok(settingService.save(patch, u.operatorId(), u.operatorName()));
    }
}
```

- [ ] **Step 2: 编译 + Commit**

```bash
mvn -pl mc-gateway -am compile -q
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/SystemSettingController.java
git commit -m "feat(gateway): 系统设置 GET/PUT + 可选模型清单"
```

### Task 11: PromptTemplateController（含 reset）

**Files:**
- Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/PromptTemplateController.java`

- [ ] **Step 1: 写 controller**

```java
package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import cn.mallcoo.ai.storage.document.PromptTemplate;
import cn.mallcoo.ai.storage.document.SettingAudit;
import cn.mallcoo.ai.storage.repository.PromptTemplateRepository;
import cn.mallcoo.ai.storage.repository.SettingAuditRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.core.io.ClassPathResource;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.nio.charset.StandardCharsets;
import java.time.Instant;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/system/prompt")
@RequiredArgsConstructor
public class PromptTemplateController {

    private static final String KEY = "master_system_default";

    private final PromptTemplateRepository repo;
    private final SettingAuditRepository auditRepo;
    private final CurrentUserResolver resolver;

    @GetMapping
    public ResponseEntity<Map<String, Object>> get() {
        PromptTemplate t = repo.findByTemplateKey(KEY);
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("content", t != null ? t.getContent() : "");
        body.put("customized", t != null && Boolean.TRUE.equals(t.getCustomized()));
        return ResponseEntity.ok(body);
    }

    @PutMapping
    public ResponseEntity<Map<String, Object>> update(@RequestBody Map<String, String> body,
                                                       jakarta.servlet.http.HttpServletRequest req) {
        CurrentUser u = resolver.resolve(req);
        if (u == null) return ResponseEntity.status(401).build();
        String newContent = body.get("content");
        if (newContent == null || newContent.isBlank()) {
            return ResponseEntity.badRequest().body(Map.of("error", "content 不能为空"));
        }

        PromptTemplate t = repo.findByTemplateKey(KEY);
        String before = t != null ? t.getContent() : "";
        if (t == null) {
            t = PromptTemplate.builder().templateKey(KEY).build();
        }
        t.setContent(newContent);
        t.setCustomized(true);
        t.setUpdatedAt(Instant.now());
        repo.save(t);

        auditRepo.save(SettingAudit.builder()
                .scope("prompt").key(KEY)
                .before(truncate(before)).after(truncate(newContent))
                .operatorId(u.operatorId()).operatorName(u.operatorName())
                .at(Instant.now()).build());

        return ResponseEntity.ok(Map.of("content", newContent, "customized", true));
    }

    @PostMapping("/reset")
    public ResponseEntity<Map<String, Object>> reset(jakarta.servlet.http.HttpServletRequest req) {
        CurrentUser u = resolver.resolve(req);
        if (u == null) return ResponseEntity.status(401).build();
        String classpathContent;
        try {
            classpathContent = new ClassPathResource("prompts/master_system_prompt.txt")
                    .getContentAsString(StandardCharsets.UTF_8);
        } catch (Exception e) {
            return ResponseEntity.internalServerError().body(Map.of("error", "默认提示词资源读取失败"));
        }
        PromptTemplate t = Optional.ofNullable(repo.findByTemplateKey(KEY))
                .orElseGet(() -> PromptTemplate.builder().templateKey(KEY).build());
        String before = t.getContent();
        t.setContent(classpathContent);
        t.setCustomized(false);
        t.setUpdatedAt(Instant.now());
        repo.save(t);

        auditRepo.save(SettingAudit.builder()
                .scope("prompt").key(KEY)
                .before(truncate(before)).after(truncate(classpathContent))
                .operatorId(u.operatorId()).operatorName(u.operatorName())
                .at(Instant.now()).build());

        return ResponseEntity.ok(Map.of("content", classpathContent, "customized", false));
    }

    private static String truncate(String s) {
        return s == null ? null : (s.length() > 4000 ? s.substring(0, 4000) : s);
    }
}
```

- [ ] **Step 2: 编译 + 启动后端手测**

```bash
mvn -pl mc-gateway -am compile -q
# 启动后端（需 Mongo/Redis），另开终端：
curl -s http://localhost:8080/api/system/prompt | head
curl -s http://localhost:8080/api/system/settings | head
curl -s http://localhost:8080/api/user/preferences
```
Expected: 三个接口均返回 JSON（未登录时 401 或 mpuser 重定向，需带 mp_session cookie；DEV 用 VITE_DEV_MP_SESSION 注入）

- [ ] **Step 3: Commit**

```bash
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/PromptTemplateController.java
git commit -m "feat(gateway): 系统提示词 GET/PUT/reset + 审计"
```

---

## Phase 5 — 前端主题与暗色样式

### Task 12: 引入 dark css + theme store

**Files:**
- Modify: `mc-frontend/src/main.ts`
- Create: `mc-frontend/src/stores/theme.ts`

- [ ] **Step 1: main.ts 引入 dark css-vars**

在 `import 'element-plus/dist/index.css'` 之后追加：

```ts
import 'element-plus/theme-chalk/dark/css-vars.css'
```

- [ ] **Step 2: 写 theme store**

```ts
import { defineStore } from 'pinia'
import { ref } from 'vue'
import { fetchUserPreferences, updateUserPreferences } from '../api'

export type ThemeMode = 'light' | 'dark'

export const useThemeStore = defineStore('theme', () => {
  const mode = ref<ThemeMode>('light')

  const apply = (m: ThemeMode) => {
    mode.value = m
    document.documentElement.classList.toggle('dark', m === 'dark')
    localStorage.setItem('mc_theme', m)
  }

  /** 启动时即时应用 localStorage，避免闪烁；登录后用 initFromServer 校准 */
  const initFromLocal = () => {
    const saved = (localStorage.getItem('mc_theme') as ThemeMode) || 'light'
    apply(saved)
  }

  /** 从后端偏好校准（覆盖 localStorage） */
  const initFromServer = async () => {
    try {
      const p = await fetchUserPreferences()
      if (p?.themeMode) apply(p.themeMode as ThemeMode)
    } catch { /* 后端不可用时保持 local */ }
  }

  const toggle = async () => {
    const next: ThemeMode = mode.value === 'dark' ? 'light' : 'dark'
    apply(next)
    try { await updateUserPreferences({ themeMode: next }) } catch { /* 离线仍生效 */ }
  }

  return { mode, initFromLocal, initFromServer, toggle }
})
```

- [ ] **Step 3: api/index.ts 增补封装**

在 `mc-frontend/src/api/index.ts` 追加：

```ts
export const fetchUserPreferences = () => http.get('/user/preferences').then(r => r.data)
export const updateUserPreferences = (p: { themeMode?: string; notificationEnabled?: boolean }) =>
  http.put('/user/preferences', p).then(r => r.data)
export const fetchSystemSettings = () => http.get('/system/settings').then(r => r.data)
export const updateSystemSettings = (s: Record<string, any>) => http.put('/system/settings', s).then(r => r.data)
export const fetchSystemPrompt = () => http.get('/system/prompt').then(r => r.data)
export const updateSystemPrompt = (content: string) => http.put('/system/prompt', { content }).then(r => r.data)
export const resetSystemPrompt = () => http.post('/system/prompt/reset').then(r => r.data)
```

- [ ] **Step 4: main.ts 调用 initFromLocal**

在 `app.mount('#app')` 之前（pinia 已创建后）：

```ts
import { useThemeStore } from './stores/theme'
useThemeStore().initFromLocal()
```

- [ ] **Step 5: 构建**

Run: `cd mc-frontend && npm run build`
Expected: `✓ built` 无 TS 错误

- [ ] **Step 6: Commit**

```bash
git add mc-frontend/src/main.ts mc-frontend/src/stores/theme.ts mc-frontend/src/api/index.ts
git commit -m "feat(frontend): 主题 store + dark css + 偏好 api 封装"
```

### Task 13: 深色样式适配（硬编码色值改 CSS 变量）

**Files:**
- Modify: `mc-frontend/src/App.vue`（及各 view 中 `#fff/#f6f8fa/#1f2328` 等硬编码色值）

- [ ] **Step 1: grep 全部硬编码色值**

Run: `cd /Users/zhuanzhiwu/mallcoo/code/mc-ai-troubleshooting && grep -rn "#fff\b\|#ffffff\|#f6f8fa\|#1f2328\|#f0f\|#e[0-9a-f]" mc-frontend/src --include="*.vue" --include="*.ts"`
Expected: 列出所有命中文件/行

- [ ] **Step 2: 逐处替换为 Element Plus CSS 变量**

映射表：
- 背景白 `#fff` / `#ffffff` → `var(--el-bg-color)`
- 页面灰底 `#f6f8fa` → `var(--el-bg-color-page)`
- 主文字 `#1f2328` → `var(--el-text-color-primary)`
- 次要文字 → `var(--el-text-color-regular)`
- 边框 → `var(--el-border-color)`

（每个 view 一个 commit 或合并一个 commit 均可；保持浅色下视觉与原状一致）

- [ ] **Step 3: 切深色目测**

`npm run dev`，浏览器 devtools 给 `<html>` 加 `class="dark"`，逐页检查无白底刺眼处。

- [ ] **Step 4: Commit**

```bash
git add mc-frontend/src
git commit -m "style(frontend): 硬编码色值改 CSS 变量，适配深色模式"
```

---

## Phase 6 — 全局侧边栏与头像菜单

### Task 14: 抽离 useChatSessions composable

**Files:**
- Create: `mc-frontend/src/composables/useChatSessions.ts`
- Modify: `mc-frontend/src/views/TroubleshootView.vue`（移除 sidebar 与会话历史状态）

- [ ] **Step 1: 读 TroubleshootView 会话历史相关逻辑**

Run: `grep -n "activeHistId\|loadingId\|openHist\|restore\|historyList\|chatSessions\|getChatSessions\|deleteChatSession\|localStorage.*mc_chat" mc-frontend/src/views/TroubleshootView.vue`
记录相关 state（ref/computed）、`openHist()`、`restore()`、`loadSessions()`、删除会话等函数的行范围与依赖。

- [ ] **Step 2: 抽到 composable**

把会话历史 state + `openHist`/`restore`/`loadSessions`/`deleteSession` 迁入 `useChatSessions.ts`，导出：

```ts
export function useChatSessions() {
  // 返回 { sessions, activeHistId, loadingId, loadSessions, openHist, deleteSession, restore }
  // 保持 loadingId 竞态保护逻辑完全不变
}
```

composable 内不直接操作 router，由调用方传入回调或返回需跳转的方法。

- [ ] **Step 3: TroubleshootView 改为消费 composable**

移除 `<aside class="sidebar">...</aside>`（555-646 行）及相关 `<style>`（914-921 等）。`<script setup>` 中以 `const { sessions, activeHistId, openHist, deleteSession, ... } = useChatSessions()` 取代原逻辑。`onMounted` 里调 `restore()`/`loadSessions()`。聊天区 `<main>` 占满右侧。

- [ ] **Step 4: 构建目测**

```bash
cd mc-frontend && npm run build
```
Expected: `✓ built`；`npm run dev` 后排障页只剩右侧聊天区，会话历史暂缺（下个 task 补到 sidebar）。

- [ ] **Step 5: Commit**

```bash
git add mc-frontend/src/composables/useChatSessions.ts mc-frontend/src/views/TroubleshootView.vue
git commit -m "refactor(frontend): 抽离 useChatSessions，TroubleshootView 移除内置侧边栏"
```

### Task 15: AppSidebar + UserAvatar 组件

**Files:**
- Create: `mc-frontend/src/components/AppSidebar.vue`
- Create: `mc-frontend/src/components/UserAvatar.vue`
- Modify: `mc-frontend/src/App.vue`

- [ ] **Step 1: 写 UserAvatar（el-dropdown 头像菜单）**

```vue
<script setup lang="ts">
import { useAuthStore } from '../stores/auth'
import { ElMessageBox } from 'element-plus'

const props = defineProps<{ openSettings: (tab?: string) => void }>()
const auth = useAuthStore()

const handleLogout = async () => {
  await ElMessageBox.confirm('确认退出登录？', '提示', { type: 'warning' })
  auth.logout()
}
const onCmd = (cmd: string) => {
  if (cmd === 'settings') props.openSettings('general')
  else if (cmd === 'account') props.openSettings('account')
  else if (cmd === 'logout') handleLogout()
}
</script>

<template>
  <el-dropdown trigger="click" @command="onCmd" placement="top-start">
    <div class="avatar-wrap">
      <el-avatar :size="32" :src="auth.currentUser?.avatar || undefined" />
      <span class="avatar-name">{{ auth.displayName() }}</span>
    </div>
    <template #dropdown>
      <el-dropdown-menu>
        <el-dropdown-item command="account">账号信息</el-dropdown-item>
        <el-dropdown-item command="settings">设置</el-dropdown-item>
        <el-dropdown-item command="logout" divided>退出登录</el-dropdown-item>
      </el-dropdown-menu>
    </template>
  </el-dropdown>
</template>

<style scoped>
.avatar-wrap { display:flex; align-items:center; gap:8px; cursor:pointer; padding:8px; border-radius:8px; }
.avatar-wrap:hover { background: var(--el-fill-color-light); }
.avatar-name { color: var(--el-text-color-primary); font-size:14px; }
</style>
```

- [ ] **Step 2: 写 AppSidebar（导航 + 会话历史 + 底部头像）**

```vue
<script setup lang="ts">
import { useRoute, useRouter } from 'vue-router'
import { useChatSessions } from '../composables/useChatSessions'
import UserAvatar from './UserAvatar.vue'

const props = defineProps<{ openSettings: (tab?: string) => void }>()
const route = useRoute()
const router = useRouter()
const { sessions, activeHistId, openHist, deleteSession } = useChatSessions()

const navItems = [
  { to: '/troubleshoot', label: '排障问答' },
  { to: '/records',      label: '历史记录' },
  { to: '/faults',       label: '故障库' },
  { to: '/config',       label: '配置管理' },
  { to: '/plugins',      label: '插件管理' },
  { to: '/audit',        label: '审计日志' },
]
// 仅在 /troubleshoot 相关路由显示会话历史
const showHistory = () => route.path === '/troubleshoot'
</script>

<template>
  <aside class="app-sidebar">
    <div class="sidebar-top">
      <span class="logo">排障助手</span>
      <nav>
        <router-link v-for="i in navItems" :key="i.to" :to="i.to">{{ i.label }}</router-link>
      </nav>
    </div>

    <div v-if="showHistory()" class="session-list">
      <!-- 会话历史列表，沿用原 TroubleshootView 的列表项渲染；点击 openHist(id)，删除 deleteSession(id) -->
      <!-- 具体列表项样式从 TroubleshootView 原 sidebar 迁移 -->
    </div>

    <div class="sidebar-bottom">
      <UserAvatar :open-settings="props.openSettings" />
    </div>
  </aside>
</template>

<style scoped>
.app-sidebar { width:220px; min-width:220px; height:100vh; display:flex; flex-direction:column;
  background: var(--el-bg-color); border-right:1px solid var(--el-border-color); }
.sidebar-top { padding:16px; border-bottom:1px solid var(--el-border-color); }
.logo { font-weight:600; font-size:16px; color:var(--el-text-color-primary); }
nav { display:flex; flex-direction:column; gap:4px; margin-top:12px; }
nav a { color:var(--el-text-color-regular); text-decoration:none; padding:6px 8px; border-radius:6px; font-size:14px; }
nav a.router-link-active { background:var(--el-color-primary-light-9); color:var(--el-color-primary); }
.session-list { flex:1; overflow-y:auto; padding:8px; }
.sidebar-bottom { padding:8px; border-top:1px solid var(--el-border-color); }
</style>
```

> 注：会话历史列表项的具体 DOM 与 `openHist`/`deleteSession` 调用从 TroubleshootView 原 `<aside>` 内迁移；保持 `loadingId` 竞态保护（已在 composable 内）。

- [ ] **Step 3: 改 App.vue 为左 sidebar + 右 main 布局**

```vue
<script setup lang="ts">
import { ref } from 'vue'
import { useAuthStore } from './stores/auth'
import { useThemeStore } from './stores/theme'
import AppSidebar from './components/AppSidebar.vue'
import SettingsDrawer from './components/SettingsDrawer.vue'

const auth = useAuthStore()
const theme = useThemeStore()
const drawerOpen = ref(false)
const drawerTab = ref('general')

const openSettings = (tab = 'general') => {
  drawerTab.value = tab
  drawerOpen.value = true
}

auth.init().then(() => theme.initFromServer())
</script>

<template>
  <div class="app-root" v-if="auth.isLoggedIn()">
    <AppSidebar :open-settings="openSettings" />
    <main class="app-main">
      <div v-if="auth.backendError" class="backend-down">后端服务不可用，请确认后端已启动后刷新。</div>
      <router-view v-else />
    </main>
    <SettingsDrawer v-model:open="drawerOpen" :tab="drawerTab" />
  </div>
</template>

<style scoped>
.app-root { display:flex; height:100vh; background:var(--el-bg-color-page); }
.app-main { flex:1; overflow:auto; }
</style>
```

（移除原 `slim-header`/`slim-right`/`handleLogout`/`isFullscreen` 逻辑；`backend-down` 样式保留并改 CSS 变量）

- [ ] **Step 4: 构建 + 目测**

```bash
cd mc-frontend && npm run build
npm run dev
```
Expected: 左侧边栏 + 底部头像；点头像出菜单；排障页聊天区占满右侧；会话历史在 `/troubleshoot` 显示。

- [ ] **Step 5: Commit**

```bash
git add mc-frontend/src/components/AppSidebar.vue mc-frontend/src/components/UserAvatar.vue mc-frontend/src/App.vue
git commit -m "feat(frontend): 全局左侧边栏 + 底部头像菜单"
```

---

## Phase 7 — 设置抽屉

### Task 16: SettingsDrawer 组件

**Files:**
- Create: `mc-frontend/src/components/SettingsDrawer.vue`

- [ ] **Step 1: 写抽屉（5 Tab）**

```vue
<script setup lang="ts">
import { ref, watch, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { useAuthStore } from '../stores/auth'
import { useThemeStore } from '../stores/theme'
import {
  fetchUserPreferences, updateUserPreferences,
  fetchSystemSettings, updateSystemSettings,
  fetchSystemPrompt, updateSystemPrompt, resetSystemPrompt,
} from '../api'

const props = defineProps<{ open: boolean; tab: string }>()
const emit = defineEmits<{ 'update:open': [boolean] }>()
const auth = useAuthStore()
const theme = useThemeStore()

const activeTab = ref(props.tab)
watch(() => props.tab, t => activeTab.value = t)

// 通用设置
const notifEnabled = ref(false)
// 账号信息：直接读 auth.currentUser
// 系统设置
const defaultModel = ref('')
const temperature = ref<number | null>(null)
const maxLoopRounds = ref(8)
const queryTimeoutSec = ref(30)
const providers = ref<any[]>([])
// 提示词
const promptContent = ref('')
const promptCustomized = ref(false)
const promptLoading = ref(false)

onMounted(async () => {
  try {
    const p = await fetchUserPreferences()
    notifEnabled.value = !!p.notificationEnabled
    const s = await fetchSystemSettings()
    defaultModel.value = s.defaultModel || ''
    temperature.value = s.temperature ?? null
    maxLoopRounds.value = s.maxLoopRounds ?? 8
    queryTimeoutSec.value = s.queryTimeoutSec ?? 30
    providers.value = s.providers || []
    const pr = await fetchSystemPrompt()
    promptContent.value = pr.content || ''
    promptCustomized.value = !!pr.customized
  } catch { ElMessage.error('加载设置失败') }
})

const savePreferences = async () => {
  try { await updateUserPreferences({ notificationEnabled: notifEnabled.value }); ElMessage.success('已保存') }
  catch { ElMessage.error('保存失败') }
}
const saveSystemSettings = async () => {
  try {
    await updateSystemSettings({
      defaultModel: defaultModel.value || null,
      temperature: temperature.value,
      maxLoopRounds: maxLoopRounds.value,
      queryTimeoutSec: queryTimeoutSec.value,
    })
    ElMessage.success('已保存，下次排障生效')
  } catch { ElMessage.error('保存失败') }
}
const savePrompt = async () => {
  if (!promptContent.value.trim()) { ElMessage.warning('提示词不能为空'); return }
  promptLoading.value = true
  try {
    const r = await updateSystemPrompt(promptContent.value)
    promptCustomized.value = true
    ElMessage.success('已保存')
  } catch { ElMessage.error('保存失败') }
  finally { promptLoading.value = false }
}
const resetPrompt = async () => {
  try {
    const r = await resetSystemPrompt()
    promptContent.value = r.content
    promptCustomized.value = false
    ElMessage.success('已恢复默认')
  } catch { ElMessage.error('恢复失败') }
}
</script>

<template>
  <el-drawer :model-value="props.open" @update:model-value="emit('update:open', $event)"
             title="设置" direction="rtl" size="640px">
    <el-tabs v-model="activeTab">
      <el-tab-pane label="通用设置" name="general">
        <el-form label-width="140px">
          <el-form-item label="接收通知消息">
            <el-switch v-model="notifEnabled" />
            <span class="hint">推送通道即将推出</span>
          </el-form-item>
          <el-form-item><el-button type="primary" @click="savePreferences">保存</el-button></el-form-item>
        </el-form>
      </el-tab-pane>

      <el-tab-pane label="账号信息" name="account">
        <el-descriptions :column="1" border>
          <el-descriptions-item label="头像"><el-avatar :size="40" :src="auth.currentUser?.avatar||undefined" /></el-descriptions-item>
          <el-descriptions-item label="姓名">{{ auth.currentUser?.realName || auth.currentUser?.name }}</el-descriptions-item>
          <el-descriptions-item label="账号ID">{{ auth.currentUser?.id }}</el-descriptions-item>
          <el-descriptions-item label="绑定商场">{{ auth.currentUser?.mallIdList?.join(', ') }}</el-descriptions-item>
        </el-descriptions>
      </el-tab-pane>

      <el-tab-pane label="主题" name="theme">
        <el-radio-group :model-value="theme.mode" @change="theme.toggle()">
          <el-radio value="light">浅色</el-radio>
          <el-radio value="dark">深色</el-radio>
        </el-radio-group>
      </el-tab-pane>

      <el-tab-pane label="系统设置" name="system">
        <el-form label-width="120px">
          <el-form-item label="默认模型">
            <el-select v-model="defaultModel" clearable style="width:100%">
              <el-option v-for="p in providers" :key="p.code" v-for-inner="p.models" :label="p.code+':'+m" :value="p.code+':'+m" />
            </el-select>
          </el-form-item>
          <el-form-item label="温度"><el-slider v-model="temperature" :min="0" :max="2" :step="0.1" show-input /></el-form-item>
          <el-form-item label="最大轮次"><el-input-number v-model="maxLoopRounds" :min="1" :max="20" /></el-form-item>
          <el-form-item label="查询超时(秒)"><el-input-number v-model="queryTimeoutSec" :min="5" :max="120" /></el-form-item>
          <el-form-item><el-button type="primary" @click="saveSystemSettings">保存</el-button></el-form-item>
        </el-form>

        <el-divider>Agent 系统提示词</el-divider>
        <el-input v-model="promptContent" type="textarea" :rows="14" monospace />
        <div class="prompt-actions">
          <el-button type="primary" :loading="promptLoading" @click="savePrompt">保存提示词</el-button>
          <el-button @click="resetPrompt">恢复默认</el-button>
          <span v-if="promptCustomized" class="hint">已自定义</span>
        </div>
      </el-tab-pane>
    </el-tabs>
  </el-drawer>
</template>

<style scoped>
.hint { margin-left:12px; color:var(--el-text-color-secondary); font-size:12px; }
.prompt-actions { margin-top:8px; display:flex; align-items:center; gap:8px; }
</style>
```

> 注：`v-for-inner` 不是合法指令——`el-select` 内嵌双层循环需展开为 `<el-option-group>` 或扁平化 providers→model 列表。实现时改为：
> ```vue
> <el-select v-model="defaultModel" clearable>
>   <el-option-group v-for="p in providers" :key="p.code" :label="p.name||p.code">
>     <el-option v-for="m in p.models" :key="p.code+':'+m" :label="p.code+':'+m" :value="p.code+':'+m" />
>   </el-option-group>
> </el-select>
> ```

- [ ] **Step 2: 构建 + 目测**

```bash
cd mc-frontend && npm run build
npm run dev
```
Expected: 头像菜单点"设置"打开抽屉；通用/账号/主题/系统设置 Tab 均可加载与保存；主题切换即时生效。

- [ ] **Step 3: Commit**

```bash
git add mc-frontend/src/components/SettingsDrawer.vue
git commit -m "feat(frontend): 设置抽屉 5 Tab（通用/账号/主题/系统设置）"
```

---

## Phase 8 — 端到端手动验证

### Task 17: 全链路验证

- [ ] **Step 1: 后端构建**

```bash
cd /Users/zhuanzhiwu/mallcoo/code/mc-ai-troubleshooting
mvn clean package -pl mc-gateway -am -DskipTests -q
```
Expected: `mc-gateway-1.0.0-SNAPSHOT.jar` 生成

- [ ] **Step 2: 启动后端 + 前端**

```bash
java -jar mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar &
cd mc-frontend && npm run dev
```

- [ ] **Step 3: 验证清单**

- 登录后看到左侧边栏 + 底部头像
- 点头像 → 菜单（账号信息/设置/退出登录）
- 退出登录 → 弹确认 → 跳 SSO 登出
- 设置 → 主题 切深色 → 全页变深色，刷新仍保持（localStorage + 后端偏好）
- 设置 → 通用 通知开关保存 → 重新打开设置开关状态保持
- 设置 → 账号信息 显示姓名/ID/绑定商场
- 设置 → 系统设置 改温度=0.5 保存 → 重启后端 → 设置仍为 0.5（Mongo 持久化）
- 设置 → 系统设置 改提示词保存 → 排障新会话提示词生效；重启后端 → 提示词保留（customized=true 跳过覆盖）
- 提示词"恢复默认" → 内容回退 classpath；重启后仍为默认
- 排障页聊天区全宽，会话历史在左 sidebar 正常切换（loadingId 竞态保护：快速切换会话不串内容）
- `mc_setting_audit` 集合有每次系统设置/提示词变更记录（含 before/after/operatorId）

- [ ] **Step 4: 最终 Commit（如有手测微调）**

```bash
git add -A
git commit -m "chore: 端到端验证微调"
```

---

## 自查

**Spec 覆盖：**
- 存储四张表 → Task 1-4 ✓
- SystemSettingService + AgentAutoConfiguration + dispatcher 超时 → Task 5-6 ✓
- PromptTemplateInitializer customized → Task 7 ✓
- UserPreferenceService + 3 个 controller → Task 8-11 ✓
- 前端 theme store + dark css + 色值适配 → Task 12-13 ✓
- AppSidebar + UserAvatar + 布局重构 + TroubleshootView 抽离 → Task 14-15 ✓
- SettingsDrawer 5 Tab → Task 16 ✓
- 端到端验证 → Task 17 ✓

**类型一致性：** `SystemSettingService.get()/save(patch,operatorId,operatorName)` 在 Task 5 定义，Task 6/10 调用签名一致；`useChatSessions()` 在 Task 14 定义、Task 15 消费；`openSettings(tab)` 在 Task 15 App.vue 定义、UserAvatar 与 SettingsDrawer 消费一致。

**已知需实现时核对项（非占位）：**
- `CurrentUserResolver`/`CurrentUser` 的实际包路径（`mc-gateway/.../security/`）— Task 9/10/11 import 时核对
- `ParallelQueryDispatcher` 超时常量位置 — Task 6 grep 定位
- TroubleshootView 会话历史列表项 DOM — Task 14 迁移时逐行搬
- `el-select` 双层 provider→model 用 `el-option-group`（Task 16 已注明）
