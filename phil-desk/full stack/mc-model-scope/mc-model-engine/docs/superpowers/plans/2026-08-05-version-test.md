# 版本测试功能实现计划

**存档于：** `docs/superpowers/plans/2026-08-05-version-test.md`

**目标：** 在 mp 模块实现版本测试功能，走完整识别链路验证连通性和识别能力正确性

**架构：** mp 的 VersionController → VersionService.test → Retrofit（InferenceApi）→ service 的 InferenceController（POST /inference/receipt）→ InferenceService.infer 全链路

## 请求参数

```java
VersionTestRequest {
    Long modelVersionId;      // 要测试的版本ID
    String imageUrl;          // 测试图片 URL
}
```

内部构造的 InferenceRequest：
- sourceType = 2（评估场景）
- mallId = 0L
- modelVersionId = 版本ID
- orderNo = "version_test_" + 版本ID + "_" + 时间戳
- imageUrl = 传入的测试图 URL
- imageByteData = null（走 ConvertToByteByUrl）

## 返回结构

```java
VersionTestVo {
    Integer status;           // 整笔状态 (1=SUCCESS / 2=PARTIAL / 3=FAILED)
    String orderNo;           // 测试订单号
    String message;           // 提示信息
    List<FieldTestResult> fields;
}

FieldTestResult {
    String fieldName;         // 字段名称（非 code）
    Object value;             // 识别值
    Integer fieldStatus;      // 字段状态
    String errorCode;         // 失败错误码
}
```

---

### Task 1: mp 侧 Request/Response DTO 定义

**Files:**
- 创建 `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/VersionTestRequest.java`
- 创建 `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/VersionTestVo.java`

VersionTestRequest 接收 modelVersionId + imageUrl。
VersionTestVo 包含 status/orderNo/message/字段级结果。

### Task 2: Retrofit 客户端 + application.properties 配置

**Files:**
- 创建 `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/client/InferenceApi.java`
- 修改 `mc-model-engine-mp/src/main/resources/application.properties`

RetrofitClient baseUrl="${service.inference.baseUrl}"，映射 POST /inference/receipt。
application.properties 添加 `service.inference.baseUrl` 占位符。

### Task 3: VersionService 新增 test 方法

**Files:**
- 修改 `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/service/VersionService.java`

实现 test 方法：查版本校验 → 构造 InferenceRequest → 调 InferenceApi.receipt → 转换结果。

### Task 4: VersionController 新增测试端点

**Files:**
- 修改 `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/controller/VersionController.java`

新增 POST /model/version/test 端点，@CheckPermission(MODEL_VERSION_EDIT)。

---

## 全局约束

- 遵守规范和目录结构：
  - 使用 @Autowired 字段注入（rules/quality-guidelines.md）
  - Service 返回原始对象/void，失败抛 BizException（rules/error-handling.md）
  - Controller 只调 Service，调 `BizResultUtil.success` 包裹（rules/error-handling.md）
  - Logger 手动声明（rules/logging-guidelines.md）
  - 命名：Request 后缀/包名按 directory-structure.md
- Retrofit 客户端放在 `mp/client/` 包下
- service.inference.baseUrl 用 `${}` 占位符，不硬编码
- 不需要单元测试（功能简单，编译验证即可）
- service 侧不需要任何修改