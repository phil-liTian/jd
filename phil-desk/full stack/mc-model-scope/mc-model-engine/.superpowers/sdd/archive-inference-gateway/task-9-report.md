# Task 9 报告 — 输入校验 InferenceValidationService

## 概述

实现 `InferenceValidationService`：对识别请求做大小/必填兜底校验（mallId 正数、orderNo ≤64、单图 ≤10MB、payload ≤20MB），只读不修改原图，超限返回 `BAD_REQUEST(400)`。

## 交付文件

| 文件 | 说明 |
|------|------|
| `mc-model-engine-service/.../service/inference/validation/InferenceValidationService.java` | 输入校验服务 |
| `mc-model-engine-service/.../test/.../service/inference/validation/InferenceValidationServiceTest.java` | 单元测试（5 用例全 PASS） |

## 核心实现

### `validate(InferenceRequest) -> BizResult<Void>`
1. **mallId 正数**：null 或 ≤0 → BAD_REQUEST
2. **orderNo**：blank 或 length > 64 → BAD_REQUEST
3. **单图大小**：base64 解码后字节数 > 10MB → BAD_REQUEST（主图 + 对比图分别校验）
4. **payload 总量**：解码后总字节 + orderNo 文本 > 20MB → BAD_REQUEST
5. 通过返回 `success()`

### `decodeQuietly(String)`
- blank → null
- 非法 base64（`IllegalArgumentException`）→ 捕获返回 null（不误杀，交模型调用兜底）

## 依赖验证（实测）

- `CodeEnum.BAD_REQUEST(400)` ✅
- `BizResultUtil.success()`（无参）、`fail(CodeEnum, String)`、`isSuccess` ✅
- `InferenceRequest`：getMallId/getOrderNo/getImageByteData/getCompareImageByteData + setter ✅
- Hutool `StrUtil.isBlank`/`StrUtil.length` ✅

## 关键约束落地

- ✅ 单图 ≤10MB、payload ≤20MB
- ✅ mallId 正数、orderNo ≤64（与 Controller @Validated 双保险）
- ✅ 只读不修改 request 任何字段
- ✅ 图片 URL 不做大小校验（需下载才能知大小，本期不处理）
- ✅ base64 非法不抛异常（解码失败→大小视为 0，记 debug 日志，模型调用兜底）

## 编译 + 测试验证

```
mvn -pl mc-model-engine-service -am test -Dtest=InferenceValidationServiceTest -DfailIfNoTests=false
→ BUILD SUCCESS（35 源文件）
→ Tests run: 5, Failures: 0, Errors: 0, Skipped: 0
```

5 用例：validRequestShouldPass、oversizeImageShouldReturnBadRequest、invalidMallIdShouldReturnBadRequest、blankOrderNoShouldReturnBadRequest、invalidBase64ShouldNotThrow 全 PASS。
