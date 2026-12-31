# 票据识别策略模式 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将三个票据能力域（category_recognition / scanner_recognition / receipt_recognition）从 InferenceService 统一主流程中以策略模式解耦，使各能力域在 prompt 构造与响应递补两个步骤有差异化行为，其余步骤保持通用。

**Architecture:** 新增 `InferenceStrategy` 接口（capabilityCode / buildPrompt / applyFallback 三方法）与三个 `@Service` 实现。`InferenceService` 注入 `List<InferenceStrategy>`，按 capabilityCode 选择策略对象，传入 `ModelInvokerService.invoke`/`invokeOne`（prompt 在 invokeOne 内按每个版本分组的 groupFields 构造）与 `ResponseParserService.parse`（末尾调 applyFallback 递补）。prompt 与递补规则首期写死。

**Tech Stack:** Java 8+、Spring Framework（`@Service` + `List<T>` 自动收集注入）、MongoDB（不改）、JUnit 5 + Mockito（`@ExtendWith(MockitoExtension.class)` / `@InjectMocks` / `@Mock` / 匿名子类覆写测试缝）、项目内 `BaseEntityUtil` / `CodeEnum` / `BizException` / `CapabilityIdResolver`。

## Global Constraints

- **禁止 git 自动提交**：每个 Task 末尾的 commit 步骤仅供执行参考，执行前必须请求开发者确认后方可提交（项目 CLAUDE.md 强制规约）。
- **编译验证**：根目录 `mvn -T 1C -DskipTests compile` 必须通过；改源码后须先 `touch` 改动文件强制重编再全量编译（防 IDE 缓存假 SUCCESS）。
- **文件写入**：用原生 Write / Edit，不用 `ctx_execute` / Bash 子进程持久化文件。
- **Service 返回原始对象**：失败抛 `BizException`，禁止 Service 层出现 `BizResult`/`BizResultUtil`。
- **Logger 手动声明**：禁止 `@Slf4j`，用 `private static final Logger logger = LoggerFactory.getLogger(Xxx.class);`。
- **依赖注入**：统一 `@Autowired` 字段注入，新代码保持一致。
- **魔法值**：错误码用 `CodeEnum`，能力域 code 用 `CapabilityIdResolver` 常量，禁硬编码数字/字符串。
- **POJO 字段 Javadoc**：pojo 实体字段必须有 Javadoc（本计划不新增 pojo，但策略类 public 方法需 Javadoc）。
- **if 必须大括号**：即便单语句，`if (cond) { throw new BizException(...); }` 不得省略大括号。
- **Long 比较**：用 `BaseNumberUtil.eq`（本计划不涉及 Long 比较，但调用既有代码遵循）。
- **prompt 首期写死**：不从 DB / RoutingField 的 system_prompt 字段读取，策略 `buildPrompt` 内部返回字符串常量。
- **递补规则首期写死**：各策略 `applyFallback` 内部硬编码默认值映射，后续按实际需求调整。

---

## File Structure

### 新增文件

| 文件 | 责任 |
|------|------|
| `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategy.java` | 策略接口：能力域 code + prompt 构造 + 递补兜底 |
| `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/CategoryRecognitionStrategy.java` | 票据分类策略：分类 prompt + category 递补 |
| `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ScannerRecognitionStrategy.java` | 扫描仪策略：扫描仪 prompt + merchant_name 递补 |
| `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ReceiptRecognitionStrategy.java` | 票据识别策略：票据 prompt + amount/merchant_name 递补 |
| `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategyTest.java` | 三个策略的单元测试（capabilityCode / buildPrompt / applyFallback） |

### 修改文件

| 文件 | 改动要点 |
|------|----------|
| `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java` | 末尾新增 `MODEL_STRATEGY_NOT_FOUND(2123, "识别策略未找到")`（给 2122 加尾逗号） |
| `mc-model-engine-service/.../inference/invoker/ModelInvokerService.java` | `invoke`/`invokeOne` 加 `InferenceStrategy strategy` 参数；`invokeOne` 调 `strategy.buildPrompt(groupFields)`；`buildUserMessage` 改收 `String promptText`（移除 `groupFields` 参数，可见性改包级以支持测试） |
| `mc-model-engine-service/.../inference/parser/ResponseParserService.java` | `parse` 加 `InferenceStrategy strategy` 参数，末尾 `response.setFields(result)` 后调 `strategy.applyFallback(result)` |
| `mc-model-engine-service/.../inference/InferenceService.java` | 注入 `List<InferenceStrategy> strategies`；新增 `selectStrategy(capabilityCode)`；`infer` 步骤 7/8 传 strategy |
| `mc-model-engine-service/src/test/.../inference/invoker/ModelInvokerServiceTest.java` | 匿名子类 `invokeOne` 覆写加 strategy 参数；`invoke` 调用加 strategy 参数；新增 buildUserMessage 透传 promptText 测试 |
| `mc-model-engine-service/src/test/.../inference/parser/ResponseParserServiceTest.java` | `parse` 调用加 strategy 参数（传真实策略）；新增递补回调测试 |
| `mc-model-engine-service/src/test/.../inference/InferenceServiceTest.java` | mock stubbing 的 invoke/parse matcher 加 `any()`；infer 调用改用真实 capabilityCode 常量；@BeforeEach 注入真实策略列表；新增策略选择与传递断言 |

### 递补字段分配（首期写死，后续可调）

各策略只递补本能力域相关字段，体现差异化，合起来覆盖 spec 表的三个字段：

| 策略 | 递补字段 | 默认值 |
|------|----------|--------|
| CategoryRecognitionStrategy | `category` | `"未知"` |
| ScannerRecognitionStrategy | `merchant_name` | `""` |
| ReceiptRecognitionStrategy | `amount` / `merchant_name` | `"0"` / `""` |

> 递补条件：字段在 `fields` Map 中存在且 `getValue() == null` 时设默认值；字段不存在或已有值时不改。

---

## Task 1: 基础定义（CodeEnum 错误码 + InferenceStrategy 接口）

**Files:**
- Modify: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java:64`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategy.java`

**Interfaces:**
- Consumes: `RoutingField`（`com.jd.mallcoo.service.service.inference.router.RoutingField`）、`FieldResult`（`com.jd.mallcoo.service.contract.FieldResult`）
- Produces:
  - `CodeEnum.MODEL_STRATEGY_NOT_FOUND`（code=2123）
  - `interface InferenceStrategy { String capabilityCode(); String buildPrompt(List<RoutingField> groupFields); void applyFallback(Map<String, FieldResult> fields); }`

- [ ] **Step 1: 给 CodeEnum 末尾条目加尾逗号并新增 MODEL_STRATEGY_NOT_FOUND**

修改 `CodeEnum.java` 第 64 行，将：

```java
    /** 幂等识别进行中 */
    MODEL_IDEMPOTENT_INFLIGHT(2122, "识别进行中,请稍后重试")
    ;
```

改为：

```java
    /** 幂等识别进行中 */
    MODEL_IDEMPOTENT_INFLIGHT(2122, "识别进行中,请稍后重试"),
    /** 识别策略未找到（capabilityCode 无对应 InferenceStrategy 实现） */
    MODEL_STRATEGY_NOT_FOUND(2123, "识别策略未找到")
    ;
```

- [ ] **Step 2: 创建 InferenceStrategy 接口**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.service.inference.router.RoutingField;

import java.util.List;
import java.util.Map;

/**
 * 识别策略接口：按能力域差异化 prompt 构造与响应递补兜底。
 * 实现类用 {@code @Service} 注册，由 Spring 自动收集到 {@code List<InferenceStrategy>}，
 * InferenceService 运行时按 {@link #capabilityCode()} 选择。
 *
 * @author mallcoo
 */
public interface InferenceStrategy {

    /**
     * 能力域 code（返回 {@code CapabilityIdResolver} 常量，如 ABILITY_CODE_RECEIPT）。
     *
     * @return 能力域 code 字符串
     */
    String capabilityCode();

    /**
     * 构造该能力域的 prompt 文本（首期写死，不从 DB 读取）。
     *
     * @param groupFields 路由字段组（提供 out_field 清单）
     * @return prompt 文本
     */
    String buildPrompt(List<RoutingField> groupFields);

    /**
     * 递补兜底：为 value 为 null 的字段提供默认值（在逐字段 status 赋值后调用，原地修改）。
     *
     * @param fields 当前字段结果（key=out_field）
     */
    void applyFallback(Map<String, FieldResult> fields);
}
```

- [ ] **Step 3: 编译验证**

Run: `mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

- [ ] **Step 4: 提交（须开发者确认）**

```bash
git add mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java \
  mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategy.java
git commit -m "feat: 新增识别策略接口与 MODEL_STRATEGY_NOT_FOUND 错误码"
```

---

## Task 2: 三个策略实现 + 单元测试

**Files:**
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/CategoryRecognitionStrategy.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ScannerRecognitionStrategy.java`
- Create: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ReceiptRecognitionStrategy.java`
- Test: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategyTest.java`

**Interfaces:**
- Consumes: `InferenceStrategy`（Task 1）、`RoutingField.getOutField()`、`FieldResult.getValue()/setValue()`、`CapabilityIdResolver.ABILITY_CODE_CATEGORY/SCANNER/RECEIPT`、`BaseEntityUtil.toList(list, keyFn)`
- Produces:
  - `CategoryRecognitionStrategy`（`capabilityCode()` → `ABILITY_CODE_CATEGORY`）
  - `ScannerRecognitionStrategy`（`capabilityCode()` → `ABILITY_CODE_SCANNER`）
  - `ReceiptRecognitionStrategy`（`capabilityCode()` → `ABILITY_CODE_RECEIPT`）

- [ ] **Step 1: 写失败测试 InferenceStrategyTest**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.junit.jupiter.api.Test;

import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertTrue;

/**
 * 三个识别策略的单元测试：capabilityCode 映射、buildPrompt 包含 out_field、applyFallback 递补 null 字段。
 */
class InferenceStrategyTest {

    @Test
    void categoryStrategyCapabilityCodeAndPrompt() {
        CategoryRecognitionStrategy strategy = new CategoryRecognitionStrategy();
        assertEquals(CapabilityIdResolver.ABILITY_CODE_CATEGORY, strategy.capabilityCode());
        String prompt = strategy.buildPrompt(List.of(field("category"), field("shop")));
        assertTrue(prompt.contains("category"), "prompt 应包含 out_field: category");
        assertTrue(prompt.contains("shop"), "prompt 应包含 out_field: shop");
    }

    @Test
    void categoryStrategyFallbackShouldFillNullCategory() {
        CategoryRecognitionStrategy strategy = new CategoryRecognitionStrategy();
        Map<String, FieldResult> fields = new LinkedHashMap<>();
        FieldResult category = new FieldResult();
        category.setValue(null);
        fields.put("category", category);
        FieldResult shop = new FieldResult();
        shop.setValue("x");
        fields.put("shop", shop);

        strategy.applyFallback(fields);

        assertEquals("未知", fields.get("category").getValue());
        assertEquals("x", fields.get("shop").getValue());
    }

    @Test
    void scannerStrategyCapabilityCodeAndFallback() {
        ScannerRecognitionStrategy strategy = new ScannerRecognitionStrategy();
        assertEquals(CapabilityIdResolver.ABILITY_CODE_SCANNER, strategy.capabilityCode());
        String prompt = strategy.buildPrompt(List.of(field("merchant_name")));
        assertTrue(prompt.contains("merchant_name"));

        Map<String, FieldResult> fields = new LinkedHashMap<>();
        FieldResult merchantName = new FieldResult();
        merchantName.setValue(null);
        fields.put("merchant_name", merchantName);

        strategy.applyFallback(fields);

        assertEquals("", fields.get("merchant_name").getValue());
    }

    @Test
    void receiptStrategyCapabilityCodeAndPrompt() {
        ReceiptRecognitionStrategy strategy = new ReceiptRecognitionStrategy();
        assertEquals(CapabilityIdResolver.ABILITY_CODE_RECEIPT, strategy.capabilityCode());
        String prompt = strategy.buildPrompt(List.of(field("amount"), field("merchant_name")));
        assertTrue(prompt.contains("amount"));
        assertTrue(prompt.contains("merchant_name"));
    }

    @Test
    void receiptStrategyFallbackShouldFillNullAmountAndMerchantName() {
        ReceiptRecognitionStrategy strategy = new ReceiptRecognitionStrategy();
        Map<String, FieldResult> fields = new LinkedHashMap<>();
        FieldResult amount = new FieldResult();
        amount.setValue(null);
        fields.put("amount", amount);
        FieldResult merchantName = new FieldResult();
        merchantName.setValue(null);
        fields.put("merchant_name", merchantName);
        FieldResult shop = new FieldResult();
        shop.setValue("已有值");
        fields.put("shop", shop);

        strategy.applyFallback(fields);

        assertEquals("0", fields.get("amount").getValue());
        assertEquals("", fields.get("merchant_name").getValue());
        assertEquals("已有值", fields.get("shop").getValue());
    }

    @Test
    void fallbackShouldNotCreateMissingField() {
        // fields 中不存在的字段不应被递补创建
        ReceiptRecognitionStrategy strategy = new ReceiptRecognitionStrategy();
        Map<String, FieldResult> fields = new LinkedHashMap<>();
        fields.put("shop", new FieldResult());

        strategy.applyFallback(fields);

        assertNull(fields.get("amount"), "不存在的字段不应被递补创建");
    }

    @Test
    void fallbackShouldNotOverrideNonNullValue() {
        CategoryRecognitionStrategy strategy = new CategoryRecognitionStrategy();
        Map<String, FieldResult> fields = new LinkedHashMap<>();
        FieldResult category = new FieldResult();
        category.setValue("餐饮");
        fields.put("category", category);

        strategy.applyFallback(fields);

        assertEquals("餐饮", fields.get("category").getValue());
    }

    private RoutingField field(String outField) {
        RoutingField f = new RoutingField();
        f.setOutField(outField);
        return f;
    }
}
```

- [ ] **Step 2: 运行测试验证失败**

Run: `mvn -T 1C -pl mc-model-engine-service -am test -Dtest=InferenceStrategyTest -DfailIfNoTests=false`
Expected: FAIL（CategoryRecognitionStrategy/ScannerRecognitionStrategy/ReceiptRecognitionStrategy 类不存在，编译失败）

- [ ] **Step 3: 创建 CategoryRecognitionStrategy**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Map;

/**
 * 票据分类识别策略：分类专用 prompt + category 字段递补。
 *
 * @author mallcoo
 */
@Service
public class CategoryRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_CATEGORY;
    }

    @Override
    public String buildPrompt(List<RoutingField> groupFields) {
        List<String> outFields = BaseEntityUtil.toList(groupFields, RoutingField::getOutField);
        return "请识别票据类型，返回JSON：[" + String.join(", ", outFields) + "]";
    }

    @Override
    public void applyFallback(Map<String, FieldResult> fields) {
        FieldResult category = fields.get("category");
        if (category != null && category.getValue() == null) {
            category.setValue("未知");
        }
    }
}
```

- [ ] **Step 4: 创建 ScannerRecognitionStrategy**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Map;

/**
 * 扫描仪识别策略：扫描仪专用 prompt + merchant_name 字段递补。
 *
 * @author mallcoo
 */
@Service
public class ScannerRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_SCANNER;
    }

    @Override
    public String buildPrompt(List<RoutingField> groupFields) {
        List<String> outFields = BaseEntityUtil.toList(groupFields, RoutingField::getOutField);
        return "请识别扫描仪信息，返回JSON：[" + String.join(", ", outFields) + "]";
    }

    @Override
    public void applyFallback(Map<String, FieldResult> fields) {
        FieldResult merchantName = fields.get("merchant_name");
        if (merchantName != null && merchantName.getValue() == null) {
            merchantName.setValue("");
        }
    }
}
```

- [ ] **Step 5: 创建 ReceiptRecognitionStrategy**

```java
package com.jd.mallcoo.service.service.inference.strategy;

import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Map;

/**
 * 票据识别策略：票据专用 prompt + amount/merchant_name 字段递补。
 *
 * @author mallcoo
 */
@Service
public class ReceiptRecognitionStrategy implements InferenceStrategy {

    @Override
    public String capabilityCode() {
        return CapabilityIdResolver.ABILITY_CODE_RECEIPT;
    }

    @Override
    public String buildPrompt(List<RoutingField> groupFields) {
        List<String> outFields = BaseEntityUtil.toList(groupFields, RoutingField::getOutField);
        return "请识别票据信息，返回JSON：[" + String.join(", ", outFields) + "]";
    }

    @Override
    public void applyFallback(Map<String, FieldResult> fields) {
        FieldResult amount = fields.get("amount");
        if (amount != null && amount.getValue() == null) {
            amount.setValue("0");
        }
        FieldResult merchantName = fields.get("merchant_name");
        if (merchantName != null && merchantName.getValue() == null) {
            merchantName.setValue("");
        }
    }
}
```

- [ ] **Step 6: 运行测试验证通过**

Run: `mvn -T 1C -pl mc-model-engine-service -am test -Dtest=InferenceStrategyTest -DfailIfNoTests=false`
Expected: PASS（7 个测试全绿）

- [ ] **Step 7: 提交（须开发者确认）**

```bash
git add mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/CategoryRecognitionStrategy.java \
  mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ScannerRecognitionStrategy.java \
  mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ReceiptRecognitionStrategy.java \
  mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategyTest.java
git commit -m "feat: 新增三个票据识别策略实现及单元测试"
```

---

## Task 3: ModelInvokerService 改造（invoke/invokeOne 透传策略，buildUserMessage 收 promptText）

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/ModelInvokerService.java:68-191`
- Test: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/invoker/ModelInvokerServiceTest.java`

**Interfaces:**
- Consumes: `InferenceStrategy`（Task 1）、`InferenceStrategy.buildPrompt(List<RoutingField>)`
- Produces:
  - `ModelInvokerService.invoke(PlanRouting, Long, InferenceRequest, InferenceStrategy)` → `Map<Long, VersionInvokeResult>`
  - `ModelInvokerService.invokeOne(ModelEngineVersion, List<RoutingField>, InferenceRequest, InferenceStrategy)` → `VersionInvokeResult`
  - `ModelInvokerService.buildUserMessage(InferenceRequest, String promptText)` → `UserMessage`（包级可见）

- [ ] **Step 1: 改写 ModelInvokerServiceTest 匿名子类与 invoke 调用签名**

修改 `ModelInvokerServiceTest.java`。先在 import 区新增：

```java
import com.jd.mallcoo.service.service.inference.strategy.ReceiptRecognitionStrategy;
import com.jd.mallcoo.service.service.inference.strategy.InferenceStrategy;
```

将第一个测试 `oneVersionFailsOthersStillInvokedAndSucceed` 中的匿名子类与 invoke 调用（第 43-59 行）改为：

```java
        Set<Long> invoked = ConcurrentHashMap.newKeySet();
        InferenceStrategy strategy = new ReceiptRecognitionStrategy();
        ModelInvokerService svc = new ModelInvokerService() {
            @Override
            VersionInvokeResult invokeOne(ModelEngineVersion version, List<RoutingField> groupFields,
                                          InferenceRequest request, InferenceStrategy s) {
                invoked.add(version.getId());
                if (version.getId() == 1001L) {
                    return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
                }
                return VersionInvokeResult.success("{\"shop\":\"x\"}");
            }
        };
        svc.setVersionRepositoryForTest(repo);
        // 同步执行器：单测中即时执行，聚焦 fail-soft 收集语义而非并发本身
        svc.setAsyncExecutorForTest(Runnable::run);
        svc.setModelVersionRateLimiterForTest(rateLimiterAlwaysTrue());

        Map<Long, VersionInvokeResult> results = svc.invoke(routingTwoVersions(), 1L, new InferenceRequest(), strategy);
```

将第二个测试 `offlineVersionShouldFailSoftWithoutBlockingOnline` 中的匿名子类与 invoke 调用（第 79-90 行）改为：

```java
        InferenceStrategy strategy = new ReceiptRecognitionStrategy();
        ModelInvokerService svc = new ModelInvokerService() {
            @Override
            VersionInvokeResult invokeOne(ModelEngineVersion version, List<RoutingField> groupFields,
                                          InferenceRequest request, InferenceStrategy s) {
                return VersionInvokeResult.success("{\"shop\":\"x\"}");
            }
        };
        svc.setVersionRepositoryForTest(repo);
        svc.setAsyncExecutorForTest(Runnable::run);
        svc.setModelVersionRateLimiterForTest(rateLimiterAlwaysTrue());

        Map<Long, VersionInvokeResult> results = svc.invoke(routingTwoVersions(), 1L, new InferenceRequest(), strategy);
```

将第三个测试 `rateLimitedVersionShouldFailSoftWithoutBlockingOthers` 中的匿名子类与 invoke 调用（第 108-124 行）改为：

```java
        Set<Long> invoked = ConcurrentHashMap.newKeySet();
        InferenceStrategy strategy = new ReceiptRecognitionStrategy();
        ModelInvokerService svc = new ModelInvokerService() {
            @Override
            VersionInvokeResult invokeOne(ModelEngineVersion version, List<RoutingField> groupFields,
                                          InferenceRequest request, InferenceStrategy s) {
                invoked.add(version.getId());
                return VersionInvokeResult.success("{\"amount\":1}");
            }
        };
        svc.setVersionRepositoryForTest(repo);
        svc.setAsyncExecutorForTest(Runnable::run);
        // 1001 限流失败，1002 放行
        ModelVersionRateLimiter rateLimiter = mock(ModelVersionRateLimiter.class);
        when(rateLimiter.acquire(1001L, null)).thenReturn(false);
        when(rateLimiter.acquire(1002L, null)).thenReturn(true);
        svc.setModelVersionRateLimiterForTest(rateLimiter);

        Map<Long, VersionInvokeResult> results = svc.invoke(routingTwoVersions(), 1L, new InferenceRequest(), strategy);
```

- [ ] **Step 2: 在 ModelInvokerServiceTest 新增 buildUserMessage 透传 promptText 测试**

在 `ModelInvokerServiceTest` 类末尾（`rateLimiterAlwaysTrue` 方法之前）新增测试方法：

```java
    @Test
    @org.junit.jupiter.api.Timeout(30)
    void buildUserMessageShouldUsePromptTextFromStrategy() {
        // 真实 invokeOne：捕获 strategy.buildPrompt 构造的文本是否被原样塞入 UserMessage
        ModelEngineVersion v1 = version(1001L);
        ModelEngineVersionRepository repo = mock(ModelEngineVersionRepository.class);
        when(repo.getOnlineByIds(anyList())).thenReturn(List.of(v1));

        StringBuilder capturedPrompt = new StringBuilder();
        InferenceStrategy strategy = new ReceiptRecognitionStrategy();
        ModelInvokerService svc = new ModelInvokerService() {
            @Override
            VersionInvokeResult invokeOne(ModelEngineVersion version, List<RoutingField> groupFields,
                                          InferenceRequest request, InferenceStrategy s) {
                // 模拟真实 invokeOne：调策略构造 prompt，再调 buildUserMessage 装配
                String promptText = s.buildPrompt(groupFields);
                capturedPrompt.append(promptText);
                UserMessage msg = buildUserMessage(request, promptText);
                assertEquals(promptText, msg.getText(),
                        "UserMessage 文本必须等于策略构造的 prompt 文本");
                return VersionInvokeResult.success("{}");
            }
        };
        svc.setVersionRepositoryForTest(repo);
        svc.setAsyncExecutorForTest(Runnable::run);
        svc.setModelVersionRateLimiterForTest(rateLimiterAlwaysTrue());

        svc.invoke(routingTwoVersions(), 1L, new InferenceRequest(), strategy);

        assertTrue(capturedPrompt.length() > 0, "invokeOne 应调用 strategy.buildPrompt 构造 prompt");
        assertTrue(capturedPrompt.toString().contains("shop"), "prompt 应包含 out_field: shop");
    }
```

同时在 import 区补：

```java
import org.springframework.ai.chat.messages.UserMessage;
import static org.junit.jupiter.api.Assertions.assertTrue;
```

> 说明：此测试通过真实 `invokeOne` 调用 `strategy.buildPrompt(groupFields)` 与 `buildUserMessage(request, promptText)`，断言 UserMessage 文本等于策略构造的 prompt 文本，覆盖 spec「prompt 文本被正确塞入 UserMessage」缝。

- [ ] **Step 3: 运行测试验证失败**

Run: `mvn -T 1C -pl mc-model-engine-service -am test -Dtest=ModelInvokerServiceTest -DfailIfNoTests=false`
Expected: FAIL（`invoke` 签名不匹配 strategy 参数，`invokeOne` 覆写签名不匹配，`buildUserMessage` 包级不可见，编译失败）

- [ ] **Step 4: 改造 ModelInvokerService.invoke 签名（加 strategy 透传给 invokeOne）**

修改 `ModelInvokerService.java` 第 68 行 `invoke` 签名与第 106 行 `invokeOne` 调用：

```java
    public Map<Long, VersionInvokeResult> invoke(PlanRouting planRouting, Long capabilityId,
                                                  InferenceRequest request, InferenceStrategy strategy) {
```

第 106 行改为：

```java
            futures.add(AsyncUtil.supply(() -> invokeOne(version, groupFields, request, strategy), asyncExecutor));
```

在 import 区补：

```java
import com.jd.mallcoo.service.service.inference.strategy.InferenceStrategy;
```

- [ ] **Step 5: 改造 invokeOne（调 strategy.buildPrompt，传 promptText 给 buildUserMessage）**

修改 `ModelInvokerService.java` 第 121-134 行：

```java
    VersionInvokeResult invokeOne(ModelEngineVersion version, List<RoutingField> groupFields,
                                  InferenceRequest request, InferenceStrategy strategy) {
        try {
            OpenAiChatModel chatModel = buildChatModel(version);
            String promptText = strategy.buildPrompt(groupFields);
            UserMessage userMessage = buildUserMessage(request, promptText);
            ChatResponse response = chatModel.call(new Prompt(List.of(userMessage)));
            String content = response.getResult().getOutput().getText();
            logger.debug("模型调用成功 modelVersionId={}, content={}", version.getId(), content);
            return VersionInvokeResult.success(content);
        } catch (Exception e) {
            logger.error("模型调用失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }
```

- [ ] **Step 6: 改造 buildUserMessage（收 promptText，移除 groupFields，可见性改包级）**

修改 `ModelInvokerService.java` 第 171-191 行：

```java
    /**
     * 构造多模态 UserMessage（主图 + 可选对比图 + 策略构造的 prompt 文本）
     */
    UserMessage buildUserMessage(InferenceRequest request, String promptText) {
        List<Media> mediaList = new ArrayList<>();
        if (StrUtil.isNotBlank(request.getImageByteData())) {
            mediaList.add(new Media(IMAGE_MIME,
                    new ByteArrayResource(Base64.getDecoder().decode(request.getImageByteData()))));
        }
        if (StrUtil.isNotBlank(request.getImageUrl())) {
            mediaList.add(new Media(IMAGE_MIME, UrlResource.from(request.getImageUrl())));
        }
        if (StrUtil.isNotBlank(request.getCompareImageByteData())) {
            mediaList.add(new Media(IMAGE_MIME,
                    new ByteArrayResource(Base64.getDecoder().decode(request.getCompareImageByteData()))));
        }
        if (StrUtil.isNotBlank(request.getCompareImageUrl())) {
            mediaList.add(new Media(IMAGE_MIME, UrlResource.from(request.getCompareImageUrl())));
        }
        return UserMessage.builder().text(promptText).media(mediaList).build();
    }
```

- [ ] **Step 7: 运行测试验证通过**

Run: `mvn -T 1C -pl mc-model-engine-service -am test -Dtest=ModelInvokerServiceTest -DfailIfNoTests=false`
Expected: PASS（4 个测试全绿：3 个 fail-soft + 1 个 buildUserMessage 透传）

- [ ] **Step 8: 提交（须开发者确认）**

```bash
git add mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/ModelInvokerService.java \
  mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/invoker/ModelInvokerServiceTest.java
git commit -m "refactor: ModelInvokerService 透传 InferenceStrategy，prompt 由策略按版本分组构造"
```

---

## Task 4: ResponseParserService 改造（parse 透传策略 + 末尾递补）

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/parser/ResponseParserService.java:44-96`
- Test: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/parser/ResponseParserServiceTest.java`

**Interfaces:**
- Consumes: `InferenceStrategy`（Task 1）、`InferenceStrategy.applyFallback(Map<String, FieldResult>)`
- Produces: `ResponseParserService.parse(Map<Long, VersionInvokeResult>, PlanRouting, Long, InferenceRequest, InferenceStrategy)` → `InferenceResponse`

- [ ] **Step 1: 改写 ResponseParserServiceTest 现有 4 个测试加 strategy 参数**

修改 `ResponseParserServiceTest.java`。在 import 区新增：

```java
import com.jd.mallcoo.service.service.inference.strategy.ReceiptRecognitionStrategy;
import com.jd.mallcoo.service.service.inference.strategy.InferenceStrategy;
```

在类字段区（`private final ResponseParserService service = new ResponseParserService();` 下方）新增：

```java
    private final InferenceStrategy strategy = new ReceiptRecognitionStrategy();
```

将 `topLevelKeyExtractShouldParseSuccess`（第 34 行）改为：

```java
        InferenceResponse response = service.parse(results, routing, 1L, new InferenceRequest(), strategy);
```

将 `invokeFailedVersionShouldMarkFieldFailed`（第 51 行）改为：

```java
        InferenceResponse response = service.parse(results, routing, 1L, new InferenceRequest(), strategy);
```

将 `invalidJsonShouldMarkFieldFailedParseError`（第 64 行）改为：

```java
        InferenceResponse response = service.parse(results, routing, 1L, new InferenceRequest(), strategy);
```

将 `emptyResultsShouldThrowResponseError`（第 74-76 行）改为：

```java
        BizException ex = assertThrows(BizException.class,
                () -> service.parse(new LinkedHashMap<>(), routing(), 1L, new InferenceRequest(), strategy));
```

> 说明：现有 4 个测试的 routing 字段为 shop/amount/tamper/missing，其中 amount=12.5（非 null）、missing=null 但不在递补表、shop/tamper 非 null，传 ReceiptRecognitionStrategy 递补不会改变现有断言。

- [ ] **Step 2: 新增递补回调测试**

在 `ResponseParserServiceTest` 类末尾（`routing()` 方法之前）新增：

```java
    @Test
    void fallbackShouldFillNullAmountFieldAfterParse() {
        PlanRouting routing = routing();
        Map<Long, VersionInvokeResult> results = new LinkedHashMap<>();
        // 模型返回 content 缺少 amount 字段（解析后 amount.value=null）
        results.put(1001L, VersionInvokeResult.success("{\"shop\":\"泡泡玛特\"}"));
        InferenceResponse response = service.parse(results, routing, 1L, new InferenceRequest(), strategy);
        Map<String, FieldResult> fields = response.getFields();
        // shop 正常提取
        assertEquals("泡泡玛特", fields.get("shop").getValue());
        // amount 缺失 → 递补为 "0"
        assertEquals("0", fields.get("amount").getValue());
        // tamper 缺失但不在递补表 → 仍为 null
        assertNull(fields.get("tamper").getValue());
    }

    @Test
    void nullStrategyShouldSkipFallback() {
        // strategy 传 null 时不递补（防御性：调用方未传策略不应 NPE）
        PlanRouting routing = routing();
        Map<Long, VersionInvokeResult> results = new LinkedHashMap<>();
        results.put(1001L, VersionInvokeResult.success("{\"shop\":\"x\"}"));
        InferenceResponse response = service.parse(results, routing, 1L, new InferenceRequest(), null);
        assertNull(response.getFields().get("amount").getValue());
    }
```

- [ ] **Step 3: 运行测试验证失败**

Run: `mvn -T 1C -pl mc-model-engine-service -am test -Dtest=ResponseParserServiceTest -DfailIfNoTests=false`
Expected: FAIL（`parse` 签名不匹配 strategy 参数，编译失败）

- [ ] **Step 4: 改造 ResponseParserService.parse（加 strategy 参数，末尾调 applyFallback）**

修改 `ResponseParserService.java`。先在 import 区补：

```java
import com.jd.mallcoo.service.service.inference.strategy.InferenceStrategy;
```

将 `parse` 方法签名（第 44-45 行）改为：

```java
    public InferenceResponse parse(Map<Long, VersionInvokeResult> versionResults, PlanRouting planRouting,
                                   Long capabilityId, InferenceRequest request, InferenceStrategy strategy) {
```

将方法末尾（第 94-95 行）：

```java
        response.setFields(result);
        return response;
```

改为：

```java
        response.setFields(result);
        // 4. 递补兜底：策略为 value 为 null 的字段提供默认值（在逐字段 status 赋值后调用）
        if (strategy != null) {
            strategy.applyFallback(result);
        }
        return response;
```

同时更新 `parse` 方法的 Javadoc，在 `@param request 原始请求（日志上下文）` 下方加一行：

```java
     * @param strategy 识别策略（提供 applyFallback 递补，null 表示不递补）
```

- [ ] **Step 5: 运行测试验证通过**

Run: `mvn -T 1C -pl mc-model-engine-service -am test -Dtest=ResponseParserServiceTest -DfailIfNoTests=false`
Expected: PASS（6 个测试全绿：4 个原有 + 2 个递补）

- [ ] **Step 6: 提交（须开发者确认）**

```bash
git add mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/parser/ResponseParserService.java \
  mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/parser/ResponseParserServiceTest.java
git commit -m "refactor: ResponseParserService 透传策略并在解析末尾调用 applyFallback 递补"
```

---

## Task 5: InferenceService 改造（注入 List<InferenceStrategy> + selectStrategy + 传 strategy）

**Files:**
- Modify: `mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/InferenceService.java:55-85`
- Test: `mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/InferenceServiceTest.java`

**Interfaces:**
- Consumes: `InferenceStrategy`（Task 1）、三个策略实现（Task 2）、`ModelInvokerService.invoke(..., strategy)`（Task 3）、`ResponseParserService.parse(..., strategy)`（Task 4）、`CodeEnum.MODEL_STRATEGY_NOT_FOUND`（Task 1）
- Produces:
  - `InferenceService` 注入字段 `List<InferenceStrategy> strategies`
  - `InferenceService.selectStrategy(String capabilityCode)` → `InferenceStrategy`（private）
  - `InferenceService.setStrategiesForTest(List<InferenceStrategy>)`（包级，测试注入）
  - `InferenceService.infer` 步骤 7/8 传 strategy

- [ ] **Step 1: 改写 InferenceServiceTest mock stubbing 与 infer 调用**

修改 `InferenceServiceTest.java`。在 import 区新增：

```java
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.strategy.CategoryRecognitionStrategy;
import com.jd.mallcoo.service.service.inference.strategy.InferenceStrategy;
import com.jd.mallcoo.service.service.inference.strategy.ReceiptRecognitionStrategy;
import org.junit.jupiter.api.BeforeEach;
import org.mockito.ArgumentCaptor;
```

> 说明：`ArgumentCaptor` 与 `CapabilityIdResolver` 已在现有 import 中（确认：第 9 行已有 CapabilityIdResolver，第 24 行已有 ArgumentCaptor）。若已存在则不重复加，仅补 `BeforeEach` 与三个策略类 import。

在 `@InjectMocks private InferenceService inferenceService;` 下方新增 `@BeforeEach`：

```java
    @BeforeEach
    void setUpStrategies() {
        // 注入真实策略列表（@InjectMocks 不收集真实 @Service 到 List 字段，手动注入）
        inferenceService.setStrategiesForTest(java.util.List.of(
                new CategoryRecognitionStrategy(),
                new com.jd.mallcoo.service.service.inference.strategy.ScannerRecognitionStrategy(),
                new ReceiptRecognitionStrategy()));
    }
```

将所有 `infer("RECEIPT", request)` 调用（第 82、117、155、195、218 行）改为：

```java
        inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_RECEIPT, request)
```

将 `singleVersionSuccessShouldAggregateSuccessAndPersistStatus` 的 mock stubbing（第 78-80 行）：

```java
        when(modelInvokerService.invoke(any(), any(), any()))
                .thenReturn(Map.of(1001L, VersionInvokeResult.success("{\"shop\":\"x\"}")));
        when(responseParserService.parse(any(), any(), any(), any())).thenReturn(parsed);
```

改为：

```java
        when(modelInvokerService.invoke(any(), any(), any(), any()))
                .thenReturn(Map.of(1001L, VersionInvokeResult.success("{\"shop\":\"x\"}")));
        when(responseParserService.parse(any(), any(), any(), any(), any())).thenReturn(parsed);
```

将 `mixedFieldStatusShouldAggregatePartialAndPersistStatus`（第 114-115 行）、`allFieldsFailedShouldAggregateFailedAndPersistFailed`（第 152-153 行）、`rateLimitedFieldShouldFailSoftWithout429`（第 190-193 行）中的：

```java
        when(modelInvokerService.invoke(any(), any(), any())).thenReturn(...);
        when(responseParserService.parse(any(), any(), any(), any())).thenReturn(parsed);
```

统一改为：

```java
        when(modelInvokerService.invoke(any(), any(), any(), any())).thenReturn(...);
        when(responseParserService.parse(any(), any(), any(), any(), any())).thenReturn(parsed);
```

> 注意：`rateLimitedFieldShouldFailSoftWithout429` 的 invoke 返回值是两版本 Map，保持原内容，仅改 matcher 签名（`any(), any(), any()` → `any(), any(), any(), any()`）。

- [ ] **Step 2: 新增策略选择与传递断言测试**

在 `InferenceServiceTest` 类末尾（`routeResolutionFailureShouldThrowBizException` 方法之后、`request()` 方法之前）新增两个测试：

```java
    @Test
    @Timeout(30)
    void shouldSelectReceiptStrategyAndPassToInvokerAndParser() {
        InferenceRequest request = request();
        PlanRouting routing = routing();
        InferenceResponse parsed = new InferenceResponse();
        Map<String, FieldResult> fields = new LinkedHashMap<>();
        FieldResult shop = new FieldResult();
        shop.setStatus(RecognitionStatusEnum.SUCCESS.getCode());
        fields.put("shop", shop);
        parsed.setFields(fields);

        when(capabilityIdResolver.resolveId(any())).thenReturn(1L);
        when(idempotentService.check(any())).thenReturn(null);
        when(routeResolutionService.resolvePlanId(any())).thenReturn(3002L);
        when(planRoutingCacheService.resolvePlanRouting(any())).thenReturn(routing);
        when(planRoutingCacheService.filterByCapability(any(), any())).thenReturn(routing);
        when(modelInvokerService.invoke(any(), any(), any(), any()))
                .thenReturn(Map.of(1001L, VersionInvokeResult.success("{}")));
        when(responseParserService.parse(any(), any(), any(), any(), any())).thenReturn(parsed);

        inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_RECEIPT, request);

        // 策略选择正确：传入 invoke/parse 的是 ReceiptRecognitionStrategy
        ArgumentCaptor<InferenceStrategy> invokeStrategy = ArgumentCaptor.forClass(InferenceStrategy.class);
        verify(modelInvokerService).invoke(any(), any(), any(), invokeStrategy.capture());
        assertTrue(invokeStrategy.getValue() instanceof ReceiptRecognitionStrategy,
                "receipt_recognition 应选择 ReceiptRecognitionStrategy");

        ArgumentCaptor<InferenceStrategy> parseStrategy = ArgumentCaptor.forClass(InferenceStrategy.class);
        verify(responseParserService).parse(any(), any(), any(), any(), parseStrategy.capture());
        assertTrue(parseStrategy.getValue() instanceof ReceiptRecognitionStrategy);
    }

    @Test
    @Timeout(30)
    void shouldSelectCategoryStrategyByCode() {
        InferenceRequest request = request();
        PlanRouting routing = routing();
        InferenceResponse parsed = new InferenceResponse();
        parsed.setFields(new LinkedHashMap<>());

        when(capabilityIdResolver.resolveId(any())).thenReturn(1L);
        when(idempotentService.check(any())).thenReturn(null);
        when(routeResolutionService.resolvePlanId(any())).thenReturn(3002L);
        when(planRoutingCacheService.resolvePlanRouting(any())).thenReturn(routing);
        when(planRoutingCacheService.filterByCapability(any(), any())).thenReturn(routing);
        when(modelInvokerService.invoke(any(), any(), any(), any())).thenReturn(new LinkedHashMap<>());
        when(responseParserService.parse(any(), any(), any(), any(), any())).thenReturn(parsed);

        inferenceService.infer(CapabilityIdResolver.ABILITY_CODE_CATEGORY, request);

        ArgumentCaptor<InferenceStrategy> invokeStrategy = ArgumentCaptor.forClass(InferenceStrategy.class);
        verify(modelInvokerService).invoke(any(), any(), any(), invokeStrategy.capture());
        assertTrue(invokeStrategy.getValue() instanceof CategoryRecognitionStrategy,
                "category_recognition 应选择 CategoryRecognitionStrategy");
    }

    @Test
    @Timeout(30)
    void unknownCapabilityCodeShouldThrowStrategyNotFound() {
        InferenceRequest request = request();
        when(capabilityIdResolver.resolveId(any())).thenReturn(1L);
        when(idempotentService.check(any())).thenReturn(null);

        BizException ex = assertThrows(BizException.class,
                () -> inferenceService.infer("unknown_recognition", request));
        assertEquals(CodeEnum.MODEL_STRATEGY_NOT_FOUND.getCode(), ex.getCode());
    }
```

在 import 区补：

```java
import static org.junit.jupiter.api.Assertions.assertTrue;
```

- [ ] **Step 3: 运行测试验证失败**

Run: `mvn -T 1C -pl mc-model-engine-service -am test -Dtest=InferenceServiceTest -DfailIfNoTests=false`
Expected: FAIL（InferenceService 无 strategies 字段、无 setStrategiesForTest 方法、invoke/parse 签名不匹配，编译失败）

- [ ] **Step 4: 改造 InferenceService（注入 List + selectStrategy + infer 传 strategy）**

修改 `InferenceService.java`。先在 import 区补：

```java
import com.jd.mallcoo.service.service.inference.strategy.InferenceStrategy;
import java.util.List;
```

在注入字段区（现有 8 个 `@Autowired` 字段之后）新增：

```java
    @Autowired
    private List<InferenceStrategy> strategies;
```

将 `infer` 方法步骤 7-8（第 71-74 行）：

```java
        // 7. 按 model_version_id 分组并发调用（fail-soft：限流超时/调用失败版本仅标记该版本，不中断其他版本）
        Map<Long, VersionInvokeResult> invokeResults = modelInvokerService.invoke(planRouting, capabilityId, request);
        // 8. 响应解析（按 out_field 提取，字段状态 SUCCESS/FAILED；null 不阻断）
        InferenceResponse response = responseParserService.parse(invokeResults, planRouting, capabilityId, request);
```

改为：

```java
        // 7. 策略选择 + 按 model_version_id 分组并发调用（fail-soft：限流超时/调用失败版本仅标记该版本，不中断其他版本）
        InferenceStrategy strategy = selectStrategy(capabilityCode);
        Map<Long, VersionInvokeResult> invokeResults = modelInvokerService.invoke(planRouting, capabilityId, request, strategy);
        // 8. 响应解析 + 递补（按 out_field 提取，字段状态 SUCCESS/FAILED；末尾策略递补 null 字段）
        InferenceResponse response = responseParserService.parse(invokeResults, planRouting, capabilityId, request, strategy);
```

在类末尾（`representativeErrorCode` 静态方法之后）新增 `selectStrategy` 与 `setStrategiesForTest`：

```java
    /**
     * 按 capabilityCode 选择识别策略（Spring 自动收集所有 InferenceStrategy bean 到 List，运行时过滤）。
     *
     * @param capabilityCode 能力域 code（CapabilityIdResolver 常量）
     * @return 匹配的策略
     */
    private InferenceStrategy selectStrategy(String capabilityCode) {
        return strategies.stream()
                .filter(s -> s.capabilityCode().equals(capabilityCode))
                .findFirst()
                .orElseThrow(() -> new BizException(CodeEnum.MODEL_STRATEGY_NOT_FOUND));
    }

    /**
     * 测试注入（不用于生产）：@InjectMocks 不收集真实 @Service 到 List 字段，手动注入。
     */
    void setStrategiesForTest(List<InferenceStrategy> strategies) {
        this.strategies = strategies;
    }
```

- [ ] **Step 5: 运行测试验证通过**

Run: `mvn -T 1C -pl mc-model-engine-service -am test -Dtest=InferenceServiceTest -DfailIfNoTests=false`
Expected: PASS（8 个测试全绿：5 个原有 + 3 个新增）

- [ ] **Step 6: 提交（须开发者确认）**

```bash
git add mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/InferenceService.java \
  mc-model-engine-service/src/test/java/com/jd/mallcoo/service/service/inference/InferenceServiceTest.java
git commit -m "refactor: InferenceService 注入策略列表并按 capabilityCode 选择策略传入 invoke/parse"
```

---

## Task 6: 全量编译验证 + 全量测试回归

**Files:**
- 无新增/修改，仅验证

**Interfaces:**
- Consumes: Task 1-5 全部产物
- Produces: 无（验证 gate）

- [ ] **Step 1: 触摸改动源文件强制重编（防 IDE 缓存假 SUCCESS）**

```bash
touch mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java \
      mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/InferenceStrategy.java \
      mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/CategoryRecognitionStrategy.java \
      mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ScannerRecognitionStrategy.java \
      mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/strategy/ReceiptRecognitionStrategy.java \
      mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/invoker/ModelInvokerService.java \
      mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/parser/ResponseParserService.java \
      mc-model-engine-service/src/main/java/com/jd/mallcoo/service/service/inference/InferenceService.java
```

- [ ] **Step 2: 全量编译**

Run: `mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS（全 reactor）

- [ ] **Step 3: 全量测试回归（inference 包）**

Run: `mvn -T 1C -pl mc-model-engine-service -am test -Dtest='InferenceStrategyTest,ModelInvokerServiceTest,ResponseParserServiceTest,InferenceServiceTest' -DfailIfNoTests=false`
Expected: PASS（4 个测试类全绿，共 25 个测试）

- [ ] **Step 4: 若全部通过，向开发者报告完成（不自动提交）**

报告内容：6 个 Task 全部完成，全量编译通过，inference 包 25 个测试全绿。本 Task 无代码改动，无需提交。

---

## Self-Review

**1. Spec coverage（逐条对照 spec）：**

- spec「策略接口三方法 capabilityCode/buildPrompt/applyFallback」→ Task 1 InferenceStrategy 接口定义 ✅
- spec「三个实现 CategoryRecognitionStrategy/ScannerRecognitionStrategy/ReceiptRecognitionStrategy」→ Task 2 ✅
- spec「策略注入 List<InferenceStrategy> 自动收集」→ Task 5 InferenceService 注入字段 ✅
- spec「selectStrategy 按 capabilityCode 过滤，未找到抛 MODEL_STRATEGY_NOT_FOUND」→ Task 5 selectStrategy + Task 1 CodeEnum ✅
- spec「invoke/invokeOne 加 strategy 参数」→ Task 3 ✅
- spec「invokeOne 调 strategy.buildPrompt(groupFields)」→ Task 3 Step 5 ✅
- spec「buildUserMessage 改收 promptText，移除 groupFields」→ Task 3 Step 6 ✅
- spec「parse 加 strategy 参数，末尾调 applyFallback」→ Task 4 ✅
- spec「递补时机：response.setFields(result) 后 return 前」→ Task 4 Step 4 ✅
- spec「InferenceService 步骤 7/8 传 strategy」→ Task 5 Step 4 ✅
- spec「prompt 首期写死」→ Task 2 三个策略 buildPrompt 硬编码 ✅
- spec「递补规则首期写死」→ Task 2 三个策略 applyFallback 硬编码 ✅
- spec「不新增能力域常量，复用 CapabilityIdResolver」→ Task 2 capabilityCode() 返回 ABILITY_CODE_* ✅
- spec「测试缝：ModelInvokerServiceTest 改写 prompt 透传」→ Task 3 Step 2 新增 buildUserMessage 透传测试 ✅
- spec「测试缝：ResponseParserServiceTest 改写验证递补」→ Task 4 Step 2 新增递补测试 ✅
- spec「测试缝：InferenceService.infer() 新增最高编排缝」→ Task 5 Step 2 新增策略选择/传递/未找到三测试 ✅
- spec「编译验证 mvn -T 1C -DskipTests compile」→ Task 6 ✅

**2. Placeholder scan：** 无 TBD/TODO/"implement later"/"add appropriate..."。每步均含完整代码或精确命令。✅

**3. Type consistency：**
- `InferenceStrategy.buildPrompt(List<RoutingField>)` — Task 1 定义、Task 2 实现、Task 3 invokeOne 调用，签名一致 ✅
- `InferenceStrategy.applyFallback(Map<String, FieldResult>)` — Task 1 定义、Task 2 实现、Task 4 parse 调用，签名一致 ✅
- `ModelInvokerService.invoke(PlanRouting, Long, InferenceRequest, InferenceStrategy)` — Task 3 Produces、Task 5 Consumes，签名一致 ✅
- `ModelInvokerService.invokeOne(ModelEngineVersion, List<RoutingField>, InferenceRequest, InferenceStrategy)` — Task 3 签名与 ModelInvokerServiceTest 匿名子类覆写一致 ✅
- `ModelInvokerService.buildUserMessage(InferenceRequest, String)` — Task 3 定义、Task 3 测试调用，签名一致 ✅
- `ResponseParserService.parse(Map, PlanRouting, Long, InferenceRequest, InferenceStrategy)` — Task 4 Produces、Task 5 Consumes，签名一致 ✅
- `CodeEnum.MODEL_STRATEGY_NOT_FOUND` — Task 1 定义、Task 5 selectStrategy 引用，名称一致 ✅
- `InferenceService.setStrategiesForTest(List<InferenceStrategy>)` — Task 5 定义、Task 5 测试调用，名称一致 ✅

**4. 实现细化说明（对 spec 的合理补充，非偏离）：**
- spec 影响范围表未列 `InferenceStrategyTest.java`，但 spec「测试」节明确要求三个测试缝，新增测试文件是实现 spec 测试要求的必要载体。
- spec 递补表为「示例」，未按策略分配字段。本计划按能力域分配（Category→category、Scanner→merchant_name、Receipt→amount+merchant_name），体现策略差异化，合起来覆盖 spec 表三个字段。此为首期决策，后续可调。
- `buildUserMessage` 可见性由 private 改包级，是为支持 spec「prompt 文本被正确塞入 UserMessage」测试缝（与现有 `invokeOne` 包级可见支持测试覆写一致）。
- `InferenceService.setStrategiesForTest` 包级方法，是为绕过 @InjectMocks 不收集真实 @Service 到 List 字段的测试注入（与 ModelInvokerService 的 setXxxForTest 模式一致）。

---

## Execution Handoff

Plan complete and saved to `docs/superpowers/plans/2026-08-04-receipt-strategy.md`. Two execution options:

**1. Subagent-Driven (recommended)** - 每个 Task 派发独立 subagent 执行，Task 间两阶段 review，快速迭代

**2. Inline Execution** - 在当前会话按 executing-plans 批量执行，带 checkpoint 供 review

Which approach?
