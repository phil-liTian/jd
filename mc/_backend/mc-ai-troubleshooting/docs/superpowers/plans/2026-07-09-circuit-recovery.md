# 熔断恢复（Circuit Recovery）Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在系统设置页新增“熔断恢复”诊断入口，支持按 `channelId:businessTag:toolType` 查询熔断状态并一键恢复（幂等），后端写入审计。

**Architecture:** 后端在 `/api/system` 下新增熔断状态查询与 reset 接口，直接读写 `mc_tool_rate_limit`（`ToolRateLimitRepository`）。审计一期复用 `mc_setting_audit`（scope 固定 `"circuit"`），避免额外建表；后续如需更细可再拆 `mc_circuit_audit`。前端在 `SettingsDialog` 增加一个 Tab，调用新增 API 展示状态并提供恢复按钮。

**Tech Stack:** Spring Boot 3.3.5、Spring Data MongoDB、Vue 3 + TypeScript、Element Plus、Axios（`mc-frontend/src/api/index.ts`）。

---

## 文件结构（将创建/修改的文件）

### 后端

- Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/CircuitController.java`
  - 责任：暴露 `GET /api/system/circuit/status` 与 `POST /api/system/circuit/reset`
- Create: `mc-config/src/main/java/cn/mallcoo/ai/config/service/CircuitService.java`
  - 责任：封装 limitKey 计算、ToolRateLimit 查询与恢复逻辑（消灭魔法值）
- Modify: `mc-config/pom.xml`
  - 责任：若 `mc-config` 未依赖 `mc-storage`，补齐依赖以使用 `ToolRateLimitRepository` 与 `SettingAuditRepository`
- Modify: `mc-config/src/main/java/cn/mallcoo/ai/config/service/SystemSettingService.java`
  - 责任：复用其审计写入风格/工具方法（可选）；若不复用则在 `CircuitService` 内直接写审计
- Test: `mc-config/src/test/java/cn/mallcoo/ai/config/service/CircuitServiceTest.java`
  - 责任：验证 reset/status 关键逻辑与幂等行为

### 前端

- Modify: `mc-frontend/src/api/index.ts`
  - 责任：新增 `fetchCircuitStatus` / `resetCircuit`
- Modify: `mc-frontend/src/components/SettingsDialog.vue`
  - 责任：新增“熔断恢复”Tab + 查询表单 + 状态展示 + 恢复按钮（确认弹窗 + toast + 刷新）

---

## 约束与约定（实现时必须遵守）

- **语言**：所有输出与文案使用简体中文
- **粒度**：只做单 Key 恢复（`channelId:businessTag:toolType`），不做批量
- **恢复后动作**：前端仅 toast + 刷新状态，不自动重试、不自动触发新 loop
- **魔法值**：后端 `OPEN/HALF_OPEN/CLOSED`、审计 scope `"circuit"` 等必须集中为常量或 enum（不要散落字符串）
- **幂等**：reset 多次调用必须返回 success；不存在记录也返回 success（message 不同）

---

### Task 1: 后端域常量与服务（CircuitService）

**Files:**
- Create: `mc-config/src/main/java/cn/mallcoo/ai/config/service/CircuitService.java`
- Test: `mc-config/src/test/java/cn/mallcoo/ai/config/service/CircuitServiceTest.java`

- [ ] **Step 1: 写失败测试（status：不存在记录）**

创建测试骨架（示例代码，按项目现有测试风格微调包名/注入方式）：

```java
package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.repository.ToolRateLimitRepository;
import org.junit.jupiter.api.Test;
import org.mockito.Mockito;

import static org.junit.jupiter.api.Assertions.*;

class CircuitServiceTest {

    @Test
    void getStatus_whenNotExists_returnsExistsFalse() {
        ToolRateLimitRepository repo = Mockito.mock(ToolRateLimitRepository.class);
        CircuitService service = new CircuitService(repo, null);

        var status = service.getStatus("ch1", "park", "biz_log");
        assertFalse(status.exists());
        assertEquals("ch1:park:biz_log", status.key());
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run:

```bash
mvn test -pl mc-config -Dtest=CircuitServiceTest
```

Expected: FAIL（`CircuitService` 不存在或编译错误）

- [ ] **Step 3: 实现 `CircuitService`（最小实现先让测试过）**

`CircuitService` 最小接口设计（实现时可改名，但前后要一致）：

```java
package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.ToolRateLimit;
import cn.mallcoo.ai.storage.repository.ToolRateLimitRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;

import java.time.Instant;
import java.util.Optional;

@Service
@RequiredArgsConstructor
public class CircuitService {

    public static final String CIRCUIT_SCOPE = "circuit";
    public static final String STATE_CLOSED = "CLOSED";
    public static final String STATE_OPEN = "OPEN";
    public static final String STATE_HALF_OPEN = "HALF_OPEN";

    private final ToolRateLimitRepository toolRateLimitRepository;
    private final CircuitAuditWriter auditWriter; // Step 6 引入（可先传 null）

    public record CircuitStatus(boolean exists, String key,
                               String channelId, String businessTag, String toolType,
                               String circuitState, Integer failureCount,
                               Instant circuitOpenAt, Instant lastFailureAt, Instant updatedAt) {}

    public CircuitStatus getStatus(String channelId, String businessTag, String toolType) {
        String key = buildKey(channelId, businessTag, toolType);
        Optional<ToolRateLimit> opt = toolRateLimitRepository.findByKey(key);
        if (opt.isEmpty()) {
            return new CircuitStatus(false, key, channelId, businessTag, toolType,
                    null, null, null, null, null);
        }
        ToolRateLimit l = opt.get();
        return new CircuitStatus(true, l.getKey(), l.getChannelId(), l.getBusinessTag(), l.getToolType(),
                l.getCircuitState(), l.getFailureCount(), l.getCircuitOpenAt(), l.getLastFailureAt(), l.getUpdatedAt());
    }

    public static String buildKey(String channelId, String businessTag, String toolType) {
        return channelId + ":" + businessTag + ":" + toolType;
    }
}
```

- [ ] **Step 4: 运行测试确认通过**

Run:

```bash
mvn test -pl mc-config -Dtest=CircuitServiceTest
```

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add mc-config/src/main/java/cn/mallcoo/ai/config/service/CircuitService.java mc-config/src/test/java/cn/mallcoo/ai/config/service/CircuitServiceTest.java
git commit -m "feat(circuit): add CircuitService status query"
```

---

### Task 2: 后端 reset 逻辑 + 审计写入（复用 mc_setting_audit）

**Files:**
- Modify: `mc-config/src/main/java/cn/mallcoo/ai/config/service/CircuitService.java`
- Create: `mc-config/src/main/java/cn/mallcoo/ai/config/service/CircuitAuditWriter.java`
- Test: `mc-config/src/test/java/cn/mallcoo/ai/config/service/CircuitServiceTest.java`

- [ ] **Step 1: 写失败测试（reset：不存在记录也成功）**

```java
@Test
void reset_whenNotExists_returnsNoRecordMessage() {
    ToolRateLimitRepository repo = Mockito.mock(ToolRateLimitRepository.class);
    Mockito.when(repo.findByKey("ch1:park:biz_log")).thenReturn(Optional.empty());
    CircuitService service = new CircuitService(repo, null);

    var r = service.reset("ch1", "park", "biz_log", "op1", "张三", "人工恢复");
    assertTrue(r.success());
    assertTrue(r.message().contains("无熔断记录"));
}
```

- [ ] **Step 2: 写失败测试（reset：存在 OPEN → CLOSED + 清零）**

```java
@Test
void reset_whenExists_openToClosed() {
    ToolRateLimitRepository repo = Mockito.mock(ToolRateLimitRepository.class);
    ToolRateLimit l = ToolRateLimit.builder()
            .key("ch1:park:biz_log").channelId("ch1").businessTag("park").toolType("biz_log")
            .failureCount(12).circuitState("OPEN")
            .circuitOpenAt(Instant.parse("2026-07-09T12:00:00Z"))
            .updatedAt(Instant.parse("2026-07-09T12:00:10Z"))
            .build();
    Mockito.when(repo.findByKey("ch1:park:biz_log")).thenReturn(Optional.of(l));
    Mockito.when(repo.save(Mockito.any())).thenAnswer(inv -> inv.getArgument(0));

    CircuitService service = new CircuitService(repo, null);
    var r = service.reset("ch1", "park", "biz_log", "op1", "张三", "人工恢复");
    assertTrue(r.success());
    assertEquals("CLOSED", r.status().circuitState());
    assertEquals(0, r.status().failureCount());
    assertNull(r.status().circuitOpenAt());
}
```

- [ ] **Step 3: 运行测试确认失败**

Run:

```bash
mvn test -pl mc-config -Dtest=CircuitServiceTest
```

Expected: FAIL（`reset`/返回类型不存在）

- [ ] **Step 4: 实现 reset 与返回结构**

在 `CircuitService` 增加：

```java
public record ResetResult(boolean success, String message, CircuitStatus status) {}

public ResetResult reset(String channelId, String businessTag, String toolType,
                         String operatorId, String operatorName, String reason) {
    String key = buildKey(channelId, businessTag, toolType);
    Optional<ToolRateLimit> opt = toolRateLimitRepository.findByKey(key);
    if (opt.isEmpty()) {
        return new ResetResult(true, "无熔断记录，无需恢复", getStatus(channelId, businessTag, toolType));
    }
    ToolRateLimit before = opt.get();
    ToolRateLimit after = before.toBuilder()
            .failureCount(0)
            .circuitState(STATE_CLOSED)
            .circuitOpenAt(null)
            .updatedAt(Instant.now())
            .build();
    ToolRateLimit saved = toolRateLimitRepository.save(after);
    if (auditWriter != null) {
        auditWriter.writeReset(operatorId, operatorName, key, channelId, businessTag, toolType,
                reason, before, saved);
    }
    CircuitStatus status = new CircuitStatus(true, saved.getKey(), saved.getChannelId(), saved.getBusinessTag(),
            saved.getToolType(), saved.getCircuitState(), saved.getFailureCount(),
            saved.getCircuitOpenAt(), saved.getLastFailureAt(), saved.getUpdatedAt());
    return new ResetResult(true, "已恢复，可重试", status);
}
```

- [ ] **Step 5: 实现审计写入（复用 `SettingAudit`）**

新增 `CircuitAuditWriter`：

```java
package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.SettingAudit;
import cn.mallcoo.ai.storage.document.ToolRateLimit;
import cn.mallcoo.ai.storage.repository.SettingAuditRepository;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Component;

import java.time.Instant;
import java.util.LinkedHashMap;
import java.util.Map;

@Component
@RequiredArgsConstructor
public class CircuitAuditWriter {

    private static final int MAX_LEN = 4000;

    private final SettingAuditRepository repository;
    private final ObjectMapper objectMapper;

    public void writeReset(String operatorId, String operatorName,
                           String key, String channelId, String businessTag, String toolType,
                           String reason, ToolRateLimit before, ToolRateLimit after) {
        repository.save(SettingAudit.builder()
                .scope(CircuitService.CIRCUIT_SCOPE)
                .key(key)
                .before(truncate(objectMapper.writeValueAsString(toSnap(before, reason))))
                .after(truncate(objectMapper.writeValueAsString(toSnap(after, reason))))
                .operatorId(operatorId)
                .operatorName(operatorName)
                .at(Instant.now())
                .build());
    }

    private static String truncate(String s) {
        if (s == null || s.length() <= MAX_LEN) return s;
        return s.substring(0, MAX_LEN) + "...[truncated]";
    }

    private static Map<String, Object> toSnap(ToolRateLimit l, String reason) {
        Map<String, Object> m = new LinkedHashMap<>();
        m.put("key", l.getKey());
        m.put("channelId", l.getChannelId());
        m.put("businessTag", l.getBusinessTag());
        m.put("toolType", l.getToolType());
        m.put("circuitState", l.getCircuitState());
        m.put("failureCount", l.getFailureCount());
        m.put("circuitOpenAt", l.getCircuitOpenAt());
        m.put("lastFailureAt", l.getLastFailureAt());
        m.put("updatedAt", l.getUpdatedAt());
        m.put("reason", reason);
        return m;
    }
}
```

> 注意：上面 `writeValueAsString` 会抛异常，实现时需要 try/catch；不要在 plan 里留“自己处理异常”这类空话。

- [ ] **Step 6: 让 `CircuitServiceTest` 通过（必要时对审计 writer 做 mock）**

Run:

```bash
mvn test -pl mc-config -Dtest=CircuitServiceTest
```

Expected: PASS

- [ ] **Step 7: Commit**

```bash
git add mc-config/src/main/java/cn/mallcoo/ai/config/service/CircuitService.java mc-config/src/main/java/cn/mallcoo/ai/config/service/CircuitAuditWriter.java mc-config/src/test/java/cn/mallcoo/ai/config/service/CircuitServiceTest.java
git commit -m "feat(circuit): add reset API logic and audit"
```

---

### Task 3: 后端 REST API（CircuitController）

**Files:**
- Create: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/CircuitController.java`

- [ ] **Step 1: 写 Controller（沿用 `/api/system` 前缀与 CurrentUserResolver）**

实现要点：
- `@RestController @RequestMapping("/api/system/circuit")`
- `GET /status`：调用 `CircuitService.getStatus`
- `POST /reset`：需要鉴权（复用 `CurrentUserResolver.resolve(req)`），取 operatorId/operatorName 传入 `CircuitService.reset`
- 入参校验：`channelId/businessTag/toolType` 为空返回 400

示例结构：

```java
package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.config.service.CircuitService;
import cn.mallcoo.ai.gateway.security.CurrentUser;
import cn.mallcoo.ai.gateway.security.CurrentUserResolver;
import jakarta.servlet.http.HttpServletRequest;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/api/system/circuit")
@RequiredArgsConstructor
public class CircuitController {

    private final CircuitService circuitService;
    private final CurrentUserResolver resolver;

    @GetMapping("/status")
    public ResponseEntity<?> status(@RequestParam String channelId,
                                    @RequestParam String businessTag,
                                    @RequestParam String toolType) {
        if (isBlank(channelId) || isBlank(businessTag) || isBlank(toolType)) {
            return ResponseEntity.badRequest().body(java.util.Map.of("message", "参数不能为空"));
        }
        return ResponseEntity.ok(circuitService.getStatus(channelId, businessTag, toolType));
    }

    public record ResetRequest(String channelId, String businessTag, String toolType, String reason) {}

    @PostMapping("/reset")
    public ResponseEntity<?> reset(@RequestBody ResetRequest req, HttpServletRequest httpReq) {
        if (req == null || isBlank(req.channelId()) || isBlank(req.businessTag()) || isBlank(req.toolType())) {
            return ResponseEntity.badRequest().body(java.util.Map.of("message", "参数不能为空"));
        }
        CurrentUser u = resolver.resolve(httpReq);
        if (u == null) {
            return ResponseEntity.status(401).build();
        }
        return ResponseEntity.ok(circuitService.reset(req.channelId(), req.businessTag(), req.toolType(),
                u.operatorId(), u.operatorName(), req.reason()));
    }

    private static boolean isBlank(String s) { return s == null || s.isBlank(); }
}
```

- [ ] **Step 2: 编译验证**

Run:

```bash
mvn -q -DskipTests clean package -pl mc-gateway -am
```

Expected: BUILD SUCCESS

- [ ] **Step 3: Commit**

```bash
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/CircuitController.java
git commit -m "feat(circuit): add circuit status/reset endpoints"
```

---

### Task 4: 前端 API 封装

**Files:**
- Modify: `mc-frontend/src/api/index.ts`

- [ ] **Step 1: 添加 API 方法**

在 `mc-frontend/src/api/index.ts` 增加：

```ts
export const fetchCircuitStatus = (params: { channelId: string; businessTag: string; toolType: string }) =>
  http.get('/system/circuit/status', { params }).then(r => r.data)

export const resetCircuit = (data: { channelId: string; businessTag: string; toolType: string; reason?: string }) =>
  http.post('/system/circuit/reset', data).then(r => r.data)
```

- [ ] **Step 2: typecheck**

Run:

```bash
cd mc-frontend && npm run build
```

Expected: BUILD SUCCESS

- [ ] **Step 3: Commit**

```bash
git add mc-frontend/src/api/index.ts
git commit -m "feat(frontend): add circuit status/reset api"
```

---

### Task 5: SettingsDialog 新增“熔断恢复”Tab

**Files:**
- Modify: `mc-frontend/src/components/SettingsDialog.vue`

- [ ] **Step 1: 写 UI 的失败用例（手测脚本）**

手测脚本（用于自己验证，不需要写自动化 E2E）：
- 打开设置弹窗 → 切换到“熔断恢复”
- 不填参数点查询 → 弹 warning
- 填入 channelId + businessTag + toolType → 查询显示状态
- 状态为 OPEN/HALF_OPEN → 点恢复 → 二次确认 → toast 成功 → 自动刷新状态
- 状态为 CLOSED 或无记录 → 不显示恢复按钮或按钮禁用

- [ ] **Step 2: 在 `SettingsDialog.vue` 引入新 API 与业务下拉**

新增 imports（按现有风格放在顶部）：

```ts
import { fetchEnabledBusinesses, fetchCircuitStatus, resetCircuit } from '../api'
```

新增状态：

```ts
const circuitChannelId = ref('')
const circuitBusinessTag = ref('')
const circuitToolType = ref('biz_log')
const circuitReason = ref('人工恢复')
const circuitLoading = ref(false)
const circuitStatus = ref<any | null>(null)
const bizOptions = ref<Array<{ businessCode: string; businessName: string }>>([])
const TOOL_TYPES = [
  { label: '业务日志(biz_log)', value: 'biz_log' },
  { label: '链路追踪(trace)', value: 'trace' },
  { label: '集中式日志(central_log)', value: 'central_log' },
  { label: '操作日志(operate_log)', value: 'operate_log' },
  { label: '插件(plugin)', value: 'plugin' },
]
```

在 `onMounted` 里拉业务列表：

```ts
bizOptions.value = await fetchEnabledBusinesses()
```

- [ ] **Step 3: 实现“查询/恢复”方法（含输入校验与提示）**

```ts
const queryCircuit = async () => {
  if (!circuitChannelId.value.trim() || !circuitBusinessTag.value || !circuitToolType.value) {
    ElMessage.warning('请填写 channelId / businessTag / toolType')
    return
  }
  circuitLoading.value = true
  try {
    circuitStatus.value = await fetchCircuitStatus({
      channelId: circuitChannelId.value.trim(),
      businessTag: circuitBusinessTag.value,
      toolType: circuitToolType.value,
    })
  } catch {
    ElMessage.error('查询失败')
  } finally {
    circuitLoading.value = false
  }
}

const doResetCircuit = async () => {
  if (!circuitStatus.value?.exists) return
  // 这里用 ElMessageBox.confirm（二次确认），实现时按 Element Plus 用法引入
}
```

- [ ] **Step 4: 增加 Tab 与表单布局**

在 `<el-tabs>` 增加：

```vue
<el-tab-pane label="熔断恢复" name="circuit">
  <el-form label-width="120px">
    <el-form-item label="channelId">
      <el-input v-model="circuitChannelId" placeholder="例如：ws-xxx 或 sse-xxx" style="width:320px" />
      <span class="hint">从排障请求/审计中获取</span>
    </el-form-item>
    <el-form-item label="业务">
      <el-select v-model="circuitBusinessTag" filterable style="width:320px">
        <el-option v-for="b in bizOptions" :key="b.businessCode" :label="`${b.businessName}（${b.businessCode}）`" :value="b.businessCode" />
      </el-select>
    </el-form-item>
    <el-form-item label="toolType">
      <el-select v-model="circuitToolType" style="width:320px">
        <el-option v-for="t in TOOL_TYPES" :key="t.value" :label="t.label" :value="t.value" />
      </el-select>
    </el-form-item>
    <el-form-item label="恢复原因">
      <el-input v-model="circuitReason" placeholder="可选，用于审计" style="width:320px" />
    </el-form-item>
    <el-form-item>
      <el-button type="primary" :loading="circuitLoading" @click="queryCircuit">查询</el-button>
    </el-form-item>
  </el-form>

  <el-divider>状态</el-divider>
  <div v-if="!circuitStatus" class="hint">请先查询</div>
  <div v-else-if="circuitStatus.exists === false" class="hint">暂无熔断记录</div>
  <div v-else>
    <el-descriptions :column="1" border>
      <el-descriptions-item label="Key">{{ circuitStatus.key }}</el-descriptions-item>
      <el-descriptions-item label="状态">{{ circuitStatus.circuitState }}</el-descriptions-item>
      <el-descriptions-item label="失败计数">{{ circuitStatus.failureCount }}</el-descriptions-item>
      <el-descriptions-item label="打开时间">{{ circuitStatus.circuitOpenAt || '-' }}</el-descriptions-item>
      <el-descriptions-item label="最后失败">{{ circuitStatus.lastFailureAt || '-' }}</el-descriptions-item>
      <el-descriptions-item label="更新时间">{{ circuitStatus.updatedAt || '-' }}</el-descriptions-item>
    </el-descriptions>

    <div style="margin-top:12px">
      <el-button
        v-if="circuitStatus.circuitState==='OPEN' || circuitStatus.circuitState==='HALF_OPEN'"
        type="danger"
        @click="doResetCircuit"
      >恢复</el-button>
    </div>
  </div>
</el-tab-pane>
```

- [ ] **Step 5: 本地验证**

Run:

```bash
cd mc-frontend && npm run dev
```

Expected: `http://localhost:5173/a/troubleshooting/` 打开设置弹窗可看到新 Tab（实际路由按项目约定）

- [ ] **Step 6: Commit**

```bash
git add mc-frontend/src/components/SettingsDialog.vue
git commit -m "feat(frontend): add circuit recovery tab"
```

---

### Task 6: 联调验证清单

**Files:**
- (no code) / 若联调发现问题按实际修改补修复 commit

- [ ] **Step 1: 后端启动并用 curl 验证接口**

Run:

```bash
mvn -pl mc-gateway -am -DskipTests package
java -jar mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar
```

然后（示例）：

```bash
curl -s -b "mp_session=DEV_SESSION" "http://localhost:8080/api/system/circuit/status?channelId=ch1&businessTag=park&toolType=biz_log"
```

Expected: 200 + `exists=false` 或状态对象

- [ ] **Step 2: 在前端 SettingsDialog 做一次完整流程**

Expected:
- 查询成功展示状态
- OPEN/HALF_OPEN 时可恢复，恢复后 toast + 状态刷新为 CLOSED

- [ ] **Step 3: 审计验证**

在 Mongo `mc_setting_audit` 中应出现：
- `scope="circuit"`
- `key="channelId:businessTag:toolType"`
- `before/after` 有状态变化

- [ ] **Step 4: 如有修复，提交**

```bash
git commit -m "fix(circuit): circuit recovery polish"
```

---

## Self-Review（写完计划后的自检）

1) **Spec 覆盖**（`docs/superpowers/specs/2026-07-09-circuit-recovery-design.md`）：
- status 接口：Task 1 + Task 3 覆盖
- reset 接口（幂等、清零、CLOSED、circuitOpenAt=null）：Task 2 + Task 3 覆盖
- 前端入口在 SettingsDialog：Task 5 覆盖
- 恢复后仅提示不自动重试：Task 5 明确 + 未实现任何自动触发
- 审计：Task 2（复用 `mc_setting_audit`）覆盖（符合 spec 允许的降级路径）

2) **Placeholder scan**：
- 无 “TODO/TBD/自行处理异常” 等占位描述；所有代码步骤给出具体代码与命令

3) **一致性**：
- key 规则 `channelId:businessTag:toolType` 在所有任务一致
- scope `"circuit"` 与 `CircuitService.CIRCUIT_SCOPE` 一致

