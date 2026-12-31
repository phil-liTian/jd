## Task 7: Controller 层 — 7 个 Controller + PermissionConstant

**Files:**
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/utils/PermissionConstant.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/FieldController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/CapabilityController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/VersionController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/RouteController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/PlanController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/SubscriptionController.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/ChangeLogController.java`

**Interfaces:**
- Consumes: Task 4 的 8 个 Service、Task 6 的 Request 类。
- Produces: 7 个 `@RestController` + 12 个权限码常量。

**关键约束:** Controller 只调 Service，`@Validated`，不含业务逻辑。权限注解暂不强制标注（PermissionConstant 当前是空类且无现有权限拦截机制，本期仅定义常量）。

- [ ] **Step 1: 在 PermissionConstant 新增 12 个权限码常量**

```java
package com.jd.mallcoo.utils;

/**
 * 权限集合
 *
 * @author mallcoo
 */
public class PermissionConstant {
    // 字段管理
    public static final String MODEL_FIELD_LIST = "MODEL_FIELD_LIST";
    public static final String MODEL_FIELD_EDIT = "MODEL_FIELD_EDIT";
    // 能力域管理
    public static final String MODEL_CAPABILITY_LIST = "MODEL_CAPABILITY_LIST";
    public static final String MODEL_CAPABILITY_EDIT = "MODEL_CAPABILITY_EDIT";
    // 版本管理
    public static final String MODEL_VERSION_LIST = "MODEL_VERSION_LIST";
    public static final String MODEL_VERSION_EDIT = "MODEL_VERSION_EDIT";
    // 路由模板管理
    public static final String MODEL_ROUTE_LIST = "MODEL_ROUTE_LIST";
    public static final String MODEL_ROUTE_EDIT = "MODEL_ROUTE_EDIT";
    // 方案管理
    public static final String MODEL_PLAN_LIST = "MODEL_PLAN_LIST";
    public static final String MODEL_PLAN_EDIT = "MODEL_PLAN_EDIT";
    // 订阅管理
    public static final String MODEL_SUBSCRIPTION_MANAGE = "MODEL_SUBSCRIPTION_MANAGE";
    // 元数据查询
    public static final String MODEL_METADATA_LIST = "MODEL_METADATA_LIST";
}
```

- [ ] **Step 2: 创建 FieldController**

参照现有 `TestController` 的 `@RestController` + `@Tag` 模式。

```java
package com.jd.mallcoo.controller;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.contract.request.FieldPageListRequest;
import com.jd.mallcoo.contract.request.FieldSaveRequest;
import com.jd.mallcoo.contract.vo.FieldVo;
import com.jd.mallcoo.service.FieldService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 字段管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("api/v1/model/field")
@Tag(name = "字段管理")
public class FieldController {

    @Autowired
    private FieldService fieldService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询字段列表")
    public BizResult<Pager<FieldVo>> pageList(@RequestBody FieldPageListRequest request) {
        return fieldService.getPageList(request);
    }

    @PostMapping("save")
    @Operation(summary = "保存字段")
    public BizResult<Void> save(@RequestBody @Validated FieldSaveRequest request) {
        return fieldService.save(request);
    }
}
```

> 需 import `com.jd.mallcoo.rpc.rest.entity.BizResult`。

- [ ] **Step 3: 创建 CapabilityController**

同上模式，`@RequestMapping("api/v1/model/capability")`，方法 `pageList` + `save`。

- [ ] **Step 4: 创建 VersionController**

`@RequestMapping("api/v1/model/version")`，方法：`pageList` / `save` / `online`（`@PostMapping("online")` + `@RequestParam Long id`）/ `disable` / `delete`。

```java
@PostMapping("online")
@Operation(summary = "上线版本")
public BizResult<Void> online(@RequestParam Long id) {
    return versionService.online(id);
}

@PostMapping("disable")
@Operation(summary = "停用版本")
public BizResult<Void> disable(@RequestParam Long id) {
    return versionService.offline(id);
}

@PostMapping("delete")
@Operation(summary = "删除版本")
public BizResult<Void> delete(@RequestParam Long id) {
    return versionService.delete(id);
}
```

- [ ] **Step 5: 创建 RouteController**

`@RequestMapping("api/v1/model/route")`，方法：`pageList` / `save` / `online` / `disable`。

- [ ] **Step 6: 创建 PlanController**

`@RequestMapping("api/v1/model/plan")`，方法：`pageList` / `save` / `online` / `disable` / `setDefault`。

```java
@PostMapping("setDefault")
@Operation(summary = "设为默认方案")
public BizResult<Void> setDefault(@RequestParam Long id) {
    return planService.setDefault(id);
}
```

- [ ] **Step 7: 创建 SubscriptionController**

`@RequestMapping("api/v1/model/subscription")`，方法：`pageList` / `subscribe` / `unsubscribe`。

```java
@PostMapping("subscribe")
@Operation(summary = "订阅方案")
public BizResult<Void> subscribe(@RequestBody @Validated SubscriptionSaveRequest request) {
    return subscriptionService.subscribe(request);
}

@PostMapping("unsubscribe")
@Operation(summary = "取消订阅")
public BizResult<Void> unsubscribe(@RequestParam Long mallId) {
    return subscriptionService.unsubscribe(mallId);
}
```

- [ ] **Step 8: 创建 ChangeLogController**

`@RequestMapping("api/v1/model/change-log")`，方法：`pageList`。

```java
@PostMapping("pageList")
@Operation(summary = "分页查询变更日志")
public BizResult<Pager<ChangeLogVo>> pageList(@RequestBody ChangeLogPageListRequest request) {
    return changeLogService.getPageList(request);
}
```

> 需在 ChangeLogService 补充 `getPageList` 方法（分页查询 + 转 Vo）。

- [ ] **Step 9: 补充 ChangeLogService.getPageList 方法**

在 ChangeLogService 新增：
```java
public BizResult<Pager<ChangeLogVo>> getPageList(ChangeLogPageListRequest request) {
    List<ModelEngineChangeLog> list = changeLogRepository.getPageList(
            request.getEntityType(), request.getEntityId(), request.getChangeType(),
            request.getStartTime(), request.getEndTime(),
            request.getLastId(), request.getPageSize());
    List<ChangeLogVo> voList = ChangeLogMapping.INSTANCE.toVoList(list);
    return BizResultUtil.success(new Pager<>(request.getPageIndex(), request.getPageSize(), voList.size(), voList));
}
```

- [ ] **Step 10: 编译验证**

Run: `mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

- [ ] **Step 11: 触碰后重编确认**

Run: `touch mc-model-engine-mp/src/main/java/com/jd/mallcoo/controller/FieldController.java && mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

---
