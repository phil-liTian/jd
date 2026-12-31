# Export ListView BizResult Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将后台 `ExportController.listView` 出参从旧 `Result<List<UserExportTaskModel>>` 改为 `BizResult<ExportListResponse>`（`data.list` + `data.total`），`DownloadFile` 不变。

**Architecture:** 对齐 `UseChannelListView`：新增 `ExportListResponse`；`UserExportTaskService.getExportList` 直接返回 `BizResult`；Controller 透传。入参仍用 `ExportTaskRequest`。

**Tech Stack:** Java 17、Spring Boot 3、`BizResult` / `BizResultUtil`、JUnit 4、Mockito

**Spec:** `docs/superpowers/specs/2026-08-11-export-listview-bizresult-design.md`

## Global Constraints

- 路径固定：原地改造 `POST|GET /Export/ListView`，不另开 V2 路径
- 入参保持 `ExportTaskRequest`（含嵌套 `uet`）
- 出参必须为 `BizResult<ExportListResponse>`，`list` + `total`
- `DownloadFile` 禁止修改
- 不扁平化请求体；不改 `UserExportTaskModel` 字段集
- 越权失败：`BizResultUtil.fail(Code.ParameterError.getCode(), "请传入商场ID或者集团ID")`（保持 code=3 与文案）

---

## File Structure

| 文件 | 职责 |
|------|------|
| `mc-cardvoucher-contractmodel/.../mp/config/ExportListResponse.java` | 分页出参 `{list, total}` |
| `mc-cardvoucher-mp-service/.../basic/UserExportTaskService.java` | `getExportList` 返回 `BizResult` |
| `mc-cardvoucher-mp-service/src/test/.../basic/UserExportTaskServiceTest.java` | 越权失败 + 成功组装单测 |
| `mc-cardvoucher-mp-website/.../controller/ExportController.java` | `listView` 返回类型切换 |
| `docs/EXPORT_KNOWLEDGE_BASE.md` | 校验示例对齐新出参（可选文档同步） |

---

### Task 1: ExportListResponse DTO

**Files:**
- Create: `mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/config/ExportListResponse.java`

**Interfaces:**
- Consumes: `UserExportTaskModel`
- Produces: `ExportListResponse`（`List<UserExportTaskModel> list`、`long total`）

- [ ] **Step 1: 创建 ExportListResponse**

创建文件 `mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/config/ExportListResponse.java`：

```java
package com.jd.mallcoo.cardvoucher.contract.dto.mp.config;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.UserExportTaskModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 导出任务列表响应（含分页数据）
 */
@Data
@Schema(description = "导出任务列表响应")
public class ExportListResponse {

    @Schema(description = "导出任务列表")
    private List<UserExportTaskModel> list;

    @Schema(description = "总数量")
    private long total;
}
```

- [ ] **Step 2: 编译 contractmodel 确认通过**

Run:

```bash
mvn -pl mc-cardvoucher-contractmodel -am compile -DskipTests
```

Expected: BUILD SUCCESS

- [ ] **Step 3: Commit**

```bash
git add mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/config/ExportListResponse.java
git commit -m "feat: add ExportListResponse for export ListView v2"
```

---

### Task 2: UserExportTaskService 返回 BizResult

**Files:**
- Modify: `mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/basic/UserExportTaskService.java`
- Create: `mc-cardvoucher-mp-service/src/test/java/com/jd/mallcoo/cardvoucher/mp/service/basic/UserExportTaskServiceTest.java`

**Interfaces:**
- Consumes: `UserExportTaskRepository.getPageList(...)` → `Tuple<List<UserExportTask>, Long>`；`CardVoucherRuleMapping.INSTANCE.toUserExportTaskModelList`
- Produces: `BizResult<ExportListResponse> getExportList(UserExportTask uet, LocalDateTime createTimeBegin, LocalDateTime createTimeEnd, int pageIndex, int pageSize)`

- [ ] **Step 1: 写失败用例（越权）**

创建文件 `mc-cardvoucher-mp-service/src/test/java/com/jd/mallcoo/cardvoucher/mp/service/basic/UserExportTaskServiceTest.java`：

```java
package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportListResponse;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.task.UserExportTaskRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.MockitoJUnitRunner;

import java.util.List;

import static org.junit.Assert.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.when;

@RunWith(MockitoJUnitRunner.class)
public class UserExportTaskServiceTest {

    @Mock
    private UserExportTaskRepository userExportTaskRepository;

    @InjectMocks
    private UserExportTaskService service;

    @Test
    public void getExportList_rejectsWhenNoMallOrGroup() {
        UserExportTask uet = new UserExportTask();
        uet.setMallID(0);
        uet.setGroupID(0);

        BizResult<ExportListResponse> result = service.getExportList(uet, null, null, 1, 10);

        assertFalse(BizResultUtil.isSuccess(result));
        assertEquals(Code.ParameterError.getCode(), result.getBizCode());
        assertTrue(result.getMsg() != null && result.getMsg().contains("请传入商场ID或者集团ID"));
    }

    @Test
    public void getExportList_successReturnsListAndTotal() {
        UserExportTask uet = new UserExportTask();
        uet.setMallID(100L);
        uet.setUid(1L);

        UserExportTask row = new UserExportTask();
        row.setId(9L);
        row.setMallID(100L);
        row.setUid(1L);
        row.setExportTaskType(ExportTaskType.CardVoucherInfoList.getCode());
        row.setStatus(ExportTaskStatus.ExportSuccess.getCode());

        when(userExportTaskRepository.getPageList(any(), any(), any(), eq(10), eq(1)))
                .thenReturn(new Tuple<>(List.of(row), 1L));

        BizResult<ExportListResponse> result = service.getExportList(uet, null, null, 1, 10);

        assertTrue(BizResultUtil.isSuccess(result));
        assertNotNull(result.getData());
        assertEquals(1L, result.getData().getTotal());
        assertEquals(1, result.getData().getList().size());
        assertEquals(9L, result.getData().getList().get(0).getId());
        assertNotNull(result.getData().getList().get(0).getExportTaskTypeDesc());
        assertNotNull(result.getData().getList().get(0).getStatusDesc());
        assertFalse(result.getData().getList().get(0).getExportTaskTypeDesc().isEmpty());
        assertFalse(result.getData().getList().get(0).getStatusDesc().isEmpty());
    }
}
```

> 若 `ExportTaskType.CardVoucherInfoList` / `ExportTaskStatus.ExportSuccess` 枚举名与仓库不一致，打开对应 enum 文件改用真实常量名；`getCode()` 也可改为字面量 `1`/`3` 等与实体一致的值。

- [ ] **Step 2: 运行测试，确认失败（Service 仍返回 Result）**

Run:

```bash
mvn -pl mc-cardvoucher-mp-service -am test -Dtest=UserExportTaskServiceTest
```

Expected: 编译失败或断言失败（`getExportList` 尚未返回 `BizResult`）

- [ ] **Step 3: 改造 getExportList**

将 `UserExportTaskService.getExportList` 整段替换为：

```java
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportListResponse;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
// 删除不再使用的 Result import（若本类无其它引用）

/**
 * 查询列表
 *
 * @param uet             导出任务实体
 * @param createTimeBegin 导出开始时间
 * @param createTimeEnd   导出结束时间
 * @param pageSize        页记录数
 * @param pageIndex       页码
 * @return 分页结果
 */
public BizResult<ExportListResponse> getExportList(UserExportTask uet, LocalDateTime createTimeBegin,
                                                   LocalDateTime createTimeEnd, int pageIndex, int pageSize) {
    // 越权检查
    if (uet.getMallID() <= 0 && uet.getGroupID() <= 0) {
        return BizResultUtil.fail(Code.ParameterError.getCode(), "请传入商场ID或者集团ID");
    }

    Tuple<List<UserExportTask>, Long> data = userExportTaskRepository.getPageList(uet, createTimeBegin,
            createTimeEnd, pageSize, pageIndex);

    List<UserExportTaskModel> modelList = CardVoucherRuleMapping.INSTANCE.toUserExportTaskModelList(data.getItem1());
    for (UserExportTaskModel model : modelList) {
        ExportTaskType taskType = CommonEnum.getEnum(model.getExportTaskType(), ExportTaskType.class);
        model.setExportTaskTypeDesc(taskType == null ? "" : taskType.getDesc());

        ExportTaskStatus taskStatus = CommonEnum.getEnum(model.getStatus(), ExportTaskStatus.class);
        model.setStatusDesc(taskStatus == null ? "" : taskStatus.getDesc());
    }

    ExportListResponse response = new ExportListResponse();
    response.setList(modelList);
    response.setTotal(data.getItem2() == null ? 0L : data.getItem2());
    return BizResultUtil.success(response);
}
```

- [ ] **Step 4: 运行测试确认通过**

Run:

```bash
mvn -pl mc-cardvoucher-mp-service -am test -Dtest=UserExportTaskServiceTest
```

Expected: BUILD SUCCESS，两测 PASS

- [ ] **Step 5: Commit**

```bash
git add mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/basic/UserExportTaskService.java \
        mc-cardvoucher-mp-service/src/test/java/com/jd/mallcoo/cardvoucher/mp/service/basic/UserExportTaskServiceTest.java
git commit -m "feat: UserExportTaskService.getExportList returns BizResult"
```

---

### Task 3: ExportController.listView 切换返回类型

**Files:**
- Modify: `mc-cardvoucher-mp-website/src/main/java/com/jd/mallcoo/cardvoucher/mp/website/controller/ExportController.java`
- Modify: `docs/EXPORT_KNOWLEDGE_BASE.md`（§7.3 校验示例，对齐新出参）

**Interfaces:**
- Consumes: `UserExportTaskService.getExportList(...)` → `BizResult<ExportListResponse>`
- Produces: `BizResult<ExportListResponse> listView(ExportTaskRequest request)`；`downloadFile` 签名与实现不变

- [ ] **Step 1: 改 listView 方法签名与返回**

在 `ExportController.java`：

1. 调整 import：

```java
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportListResponse;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
// 删除 listView 不再需要的：
// import com.jd.mallcoo.cardvoucher.contract.dto.Result;
// import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.UserExportTaskModel;
```

（若文件内已无 `Result` / `UserExportTaskModel` 引用再删；`DownloadFile` 不依赖它们。）

2. 将 `listView` 替换为：

```java
/**
 * 导出列表分页查询
 *
 * @param request 查询条件
 * @return 分页结果
 */
@Operation(summary = "导出列表分页查询")
@RequestMapping(value = "ListView", method = {RequestMethod.GET, RequestMethod.POST})
public BizResult<ExportListResponse> listView(
        @RequestBody ExportTaskRequest request) {
    UserExportTask uet = request.getUet();
    LocalDateTime createTimeBegin = request.getCreateTimeBegin();
    LocalDateTime createTimeEnd = request.getCreateTimeEnd();
    long mallID = request.getMallID();
    int pageIndex = request.getPageIndex();
    int pageSize = request.getPageSize();
    var currentUser = AuthContextUtil.getCurrentUser();
    uet.setMallID(mallID);
    uet.setUid(currentUser != null ? currentUser.getId() : 0L);

    return uetService.getExportList(uet, createTimeBegin, createTimeEnd, pageIndex, pageSize);
}
```

**禁止修改** `downloadFile` 方法体与签名。

清理未使用 import（如 `ResultBuilder`、`ExportTaskStatus`、`UploadUtil`、`HashMap`、`Map`、`List` 等若本文件已无引用）。

- [ ] **Step 2: 编译 mp-website**

Run:

```bash
mvn -pl mc-cardvoucher-mp-website -am compile -DskipTests
```

Expected: BUILD SUCCESS

- [ ] **Step 3: 更新 EXPORT_KNOWLEDGE_BASE §7.3**

将 `docs/EXPORT_KNOWLEDGE_BASE.md` 中 §7.3 校验说明改为（保留请求示例，补充响应形态）：

```markdown
### 7.3 验证导出列表查询（mp 管理端）

mp 管理端 `ExportController.listView` 查询导出历史：
```
POST http://127.0.0.1:8083/Export/ListView
Body: {"uet": {"mallID": <mallID>}, "pageIndex": 1, "pageSize": 10}
```

需传入有效 mallID 或 groupID，否则返回参数错误（`UserExportTaskService.getExportList` 越权检查）。

成功时返回 v2 形态：
```json
{
  "bizCode": 1,
  "data": {
    "list": [ /* UserExportTaskModel */ ],
    "total": 10
  }
}
```
```

- [ ] **Step 4: Commit**

```bash
git add mc-cardvoucher-mp-website/src/main/java/com/jd/mallcoo/cardvoucher/mp/website/controller/ExportController.java \
        docs/EXPORT_KNOWLEDGE_BASE.md
git commit -m "feat: Export ListView returns BizResult with list/total"
```

---

## Spec Coverage Checklist

| Spec 要求 | Task |
|-----------|------|
| 原地 `/Export/ListView` | Task 3 |
| 入参 `ExportTaskRequest` 不变 | Task 3 |
| `BizResult<ExportListResponse>{list,total}` | Task 1–3 |
| Service 直接返回 BizResult | Task 2 |
| 越权文案/code 语义 | Task 2 |
| DownloadFile 不变 | Task 3 明确禁止改 |
| 描述字段 type/status Desc | Task 2 成功用例断言 |
