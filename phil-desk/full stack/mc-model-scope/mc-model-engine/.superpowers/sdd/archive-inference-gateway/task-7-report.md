# Task 7 报告 — 响应解析 ResponseParserService

## 概述

实现 `ResponseParserService`：接收 `ModelInvokerService` 返回的 `Map<Long, String>`（modelVersionId → content），按 `out_field` 顶层 key 直取字段值，组装 `InferenceResponse`，null 值不阻断。

## 交付文件

| 文件 | 说明 |
|------|------|
| `mc-model-engine-service/.../service/inference/parser/ResponseParserService.java` | 响应解析服务（约 100 行） |
| `mc-model-engine-service/.../test/.../service/inference/parser/ResponseParserServiceTest.java` | 单元测试（3 用例，全部 PASS） |

## 核心实现

### `parse(Map<Long,String> contents, PlanRouting, Long capabilityId, InferenceRequest)`
1. **空内容守卫**：contents 为 null/空 → `MODEL_RESPONSE_ERROR(2118)`
2. **字段收集**：遍历 `planRouting.domains` 收集全部字段，空则 `MODEL_PLAN_ROUTING_EMPTY(2117)`
3. **JSON 解析**：每个版本 content 用 `JsonUtil.string2Obj(value, JsonNode.class)` 解析；非法 JSON（返回 null）→ `MODEL_RESPONSE_PARSE_ERROR(2119)`
4. **顶层 key 直取**：逐字段 `root.get(outField)` 提取，null 不阻断（value=null 仍放入结果）
5. **字段级路由信息**：`planVersion` 取自 PlanRouting；`routeVersion` 取自字段所属 RoutingDomain（`findRouteVersion`）；`modelVersion` 取自 RoutingField

### `findRouteVersion(PlanRouting, RoutingField)`
遍历 domains，用 `BaseEntityUtil.toFilterList` 按 fieldCode 匹配，返回所属域的 routeVersion。

### `toPlainValue(JsonNode)`
- null/isNull → null
- number → `numberValue()`
- textual → `textValue()`
- boolean → `booleanValue()`
- 其它（对象/数组）→ `toString()`

## 依赖验证（实测）

- `FieldResult`：setValue/setPlanVersion/setRouteVersion/setModelVersion 全部存在 ✅
- `InferenceResponse`：setFields(Map<String,FieldResult>) ✅
- `InferenceRequest`：getOrderNo()（L84，日志上下文）✅
- `CodeEnum`：MODEL_RESPONSE_ERROR(2118)、MODEL_RESPONSE_PARSE_ERROR(2119)、MODEL_PLAN_ROUTING_EMPTY(2117) 全部存在 ✅
- `JsonUtil.string2Obj(String, Class)` ✅（Task 5 已验证）
- `BaseEntityUtil.toFilterList` ✅（Task 5 已验证）
- `BizResultUtil.fail(CodeEnum)` / `fail(CodeEnum, String)` / `isSuccess` / `success` ✅
- `PlanRouting.getPlanVersion()/getDomains()`、`RoutingDomain.getFields()/getRouteVersion()`、`RoutingField.getOutField()/getFieldCode()/getModelVersion()/getModelVersionId()` ✅（Task 5 产物）

## 与计划代码的差异

- **测试包路径修正**：计划写 `com.jd.mallcoo.service.inference.parser`，实际修正为 `com.jd.mallcoo.service.service.inference.parser` 以匹配主类包路径（service 模块为扁平 `com.jd.mallcoo.service` 结构）
- **去掉 `HttpStatusCodeException` import**：计划注释说明 HTTP 非 200 已在 Task 6 捕获，本类无需再判；移除未使用的 import 避免告警
- 其余逻辑与计划代码完全一致

## 编译 + 测试验证

```
mvn -pl mc-model-engine-service -am test -Dtest=ResponseParserServiceTest -DfailIfNoTests=false
→ BUILD SUCCESS（33 源文件）
→ Tests run: 3, Failures: 0, Errors: 0, Skipped: 0
```

三个测试用例：
- `topLevelKeyExtractShouldParse`：验证字符串/数字/布尔/null 四种值类型提取 + 字段级路由信息 ✅
- `invalidJsonShouldReturnParseError`：非法 JSON 返回 2119 ✅
- `emptyContentShouldReturnResponseError`：空 content 返回 2118 ✅

## 关键设计决策落地

- ✅ out_field 顶层 key 直取（不引入 JSON Path，设计 §6.3）
- ✅ null 字段值不阻断其余字段
- ✅ 字段级路由信息（planVersion/routeVersion/modelVersion 快照）
- ✅ 非 200 HTTP 在 Task 6 已捕获，本类专注 JSON 解析
