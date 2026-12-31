# 券码 Excel 导出 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 为已完成发券的券码导出任务生成分页 Excel 压缩包并上传 OSS，最终把 `UserExportTask` 更新为可下载状态。

**Architecture:** 复用现有 `ExportController -> ExportUnificationService -> IExportService -> ExportCore` 通道。`UserExportTask.Status=Queue` 是待处理条件和幂等边界；`CouponCodeExportTask.UserExportTaskID` 关联任务主表，明细从 `Coupon_Ext.CouponCodeExportDetail` 按 ID 升序分页读取。

**Tech Stack:** Java 17、Spring Boot 3、MyBatis-Plus、多数据源 `Coupon_Ext`、Apache POI `HSSFWorkbook`、JUnit 4、Mockito、Maven

**Design:** `docs/superpowers/specs/2026-08-14-coupon-code-export-design.md` §5

---

## File Map

- Create `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/mapper/CouponCodeExportDetailMapper.java`: 注册明细表 MyBatis-Plus Mapper。
- Create `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/task/CouponCodeExportDetailRepository.java`: 提供明细统计和稳定分页查询。
- Modify `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/task/CouponCodeExportTaskRepository.java`: 按 `UserExportTaskID` 反查券码任务。
- Create `mc-cardvoucher-mp-repository/src/test/java/com/jd/mallcoo/cardvoucher/mp/repository/task/CouponCodeExportExcelRepositoryTest.java`: 验证查询条件、排序和分页 SQL。
- Create `mc-cardvoucher-taskservice/src/main/java/com/jd/mallcoo/cardvoucher/taskservice/export/CouponCodeExportExcelService.java`: 生成 Excel、上传 OSS、流转导出状态。
- Create `mc-cardvoucher-taskservice/src/test/java/com/jd/mallcoo/cardvoucher/taskservice/export/CouponCodeExportExcelServiceTest.java`: 验证列顺序、字段映射及空明细失败。
- Modify `mc-cardvoucher-taskservice/src/main/java/com/jd/mallcoo/cardvoucher/taskservice/export/ExportUnificationService.java`: 增加券码导出锁入口。
- Modify `mc-cardvoucher-export-hostweb/src/main/java/com/jd/mallcoo/cardvoucher/export/hostweb/controller/ExportController.java`: 增加 Hangfire 触发端点。
- Modify `docs/EXPORT_KNOWLEDGE_BASE.md`: 登记第八个端点、服务实现及完整状态流转。

---

### Task 1: 增加 Coupon_Ext 查询仓储

**Files:**
- Create: `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/mapper/CouponCodeExportDetailMapper.java`
- Create: `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/task/CouponCodeExportDetailRepository.java`
- Modify: `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/task/CouponCodeExportTaskRepository.java`
- Test: `mc-cardvoucher-mp-repository/src/test/java/com/jd/mallcoo/cardvoucher/mp/repository/task/CouponCodeExportExcelRepositoryTest.java`

- [ ] **Step 1: 写查询条件失败测试**

```java
package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import org.junit.Test;

import static org.junit.Assert.assertTrue;

public class CouponCodeExportExcelRepositoryTest {

    @Test
    public void taskQueryUsesUserExportTaskId() {
        QueryWrapper<CouponCodeExportTask> query =
                new CouponCodeExportTaskRepository().buildByUserExportTaskIdWhere(88L);

        assertTrue(query.getSqlSegment().contains("UserExportTaskID"));
        assertTrue(query.getParamNameValuePairs().containsValue(88L));
    }

    @Test
    public void detailPageUsesTaskIdOrderAndLimit() {
        QueryWrapper<CouponCodeExportDetail> query =
                new CouponCodeExportDetailRepository().buildPageWhere(12L, 100, 50);

        String sql = query.getSqlSegment();
        assertTrue(sql.contains("TaskID"));
        assertTrue(sql.contains("ORDER BY id ASC"));
        assertTrue(sql.contains("LIMIT 100, 50"));
        assertTrue(query.getParamNameValuePairs().containsValue(12L));
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run:

```bash
mvn -pl mc-cardvoucher-mp-repository -am -Dtest=CouponCodeExportExcelRepositoryTest -Dsurefire.failIfNoSpecifiedTests=false test
```

Expected: compilation fails because `CouponCodeExportDetailRepository`, `buildPageWhere`, and `buildByUserExportTaskIdWhere` do not exist.

- [ ] **Step 3: 新增 Mapper 和仓储最小实现**

`CouponCodeExportDetailMapper.java`:

```java
package com.jd.mallcoo.cardvoucher.mp.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface CouponCodeExportDetailMapper extends BaseMapper<CouponCodeExportDetail> {
}
```

`CouponCodeExportDetailRepository.java`:

```java
package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.mp.repository.base.MPExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class CouponCodeExportDetailRepository
        extends MPExtCardVoucherBaseRepository<CouponCodeExportDetail, Long> {

    public long countByTaskId(long taskId) {
        return count(new QueryWrapper<CouponCodeExportDetail>().eq("TaskID", taskId));
    }

    public List<CouponCodeExportDetail> getPageByTaskId(long taskId, int offset, int limit) {
        return getList(buildPageWhere(taskId, offset, limit));
    }

    QueryWrapper<CouponCodeExportDetail> buildPageWhere(long taskId, int offset, int limit) {
        QueryWrapper<CouponCodeExportDetail> query = new QueryWrapper<>();
        query.eq("TaskID", taskId).orderByAsc("id").last("LIMIT " + offset + ", " + limit);
        return query;
    }
}
```

在 `CouponCodeExportTaskRepository` 增加：

```java
public CouponCodeExportTask getByUserExportTaskID(long userExportTaskId) {
    return get(buildByUserExportTaskIdWhere(userExportTaskId));
}

QueryWrapper<CouponCodeExportTask> buildByUserExportTaskIdWhere(long userExportTaskId) {
    return new QueryWrapper<CouponCodeExportTask>()
            .eq("UserExportTaskID", userExportTaskId)
            .last("LIMIT 1");
}
```

- [ ] **Step 4: 运行仓储测试**

Run:

```bash
mvn -pl mc-cardvoucher-mp-repository -am -Dtest=CouponCodeExportExcelRepositoryTest -Dsurefire.failIfNoSpecifiedTests=false test
```

Expected: `BUILD SUCCESS`, 2 tests pass.

- [ ] **Step 5: 提交仓储改动**

```bash
git add mc-cardvoucher-mp-repository
git commit -m "feat: add coupon code export detail queries"
```

---

### Task 2: 实现券码 Excel 导出服务

**Files:**
- Create: `mc-cardvoucher-taskservice/src/main/java/com/jd/mallcoo/cardvoucher/taskservice/export/CouponCodeExportExcelService.java`
- Test: `mc-cardvoucher-taskservice/src/test/java/com/jd/mallcoo/cardvoucher/taskservice/export/CouponCodeExportExcelServiceTest.java`

- [ ] **Step 1: 写列映射和空明细失败测试**

```java
package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportDetailState;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportDetailRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportTaskRepository;
import com.jd.mallcoo.cardvoucher.taskservice.util.ConfigHelper;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.MockitoJUnitRunner;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;
import java.util.Map;

import static org.junit.Assert.assertEquals;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@RunWith(MockitoJUnitRunner.class)
public class CouponCodeExportExcelServiceTest {

    @Mock private CouponCodeExportTaskRepository taskRepository;
    @Mock private CouponCodeExportDetailRepository detailRepository;
    @Mock private ExportCore exportCore;
    @Mock private ConfigHelper configHelper;
    @InjectMocks private CouponCodeExportExcelService service;

    @Test
    public void mapsColumnsInRequiredOrder() {
        CouponCodeExportTask task = new CouponCodeExportTask();
        task.setId(10L);
        task.setRuleNo("R001");
        task.setNodeID(20L);

        CouponCodeExportDetail detail = new CouponCodeExportDetail();
        detail.setId(30L);
        detail.setBusinessID("B001");
        detail.setTraceID("T001");
        detail.setVCode("V001");
        detail.setCreateTime(LocalDateTime.of(2026, 8, 14, 12, 30, 15));
        detail.setSendState(CouponCodeExportDetailState.SendSuccess.getCode());

        List<Map<String, Object>> rows = service.createDataTable(task, Collections.singletonList(detail));

        assertEquals(List.of("券模板编号", "节点ID", "一级渠道ID", "二级渠道ID", "三级渠道ID",
                "四级渠道ID", "券码", "导出时间", "发券状态"), List.copyOf(rows.get(0).keySet()));
        assertEquals("R001", rows.get(0).get("券模板编号"));
        assertEquals(20L, rows.get(0).get("节点ID"));
        assertEquals(10L, rows.get(0).get("一级渠道ID"));
        assertEquals(30L, rows.get(0).get("二级渠道ID"));
        assertEquals("2026-08-14 12:30:15", rows.get(0).get("导出时间"));
        assertEquals("发送成功", rows.get(0).get("发券状态"));
    }

    @Test
    public void emptyDetailsMarkTaskFailed() {
        UserExportTask exportTask = new UserExportTask();
        exportTask.setId(88L);
        exportTask.setExportTaskType(ExportTaskType.CouponCodeExport.getCode());
        CouponCodeExportTask couponTask = new CouponCodeExportTask();
        couponTask.setId(10L);

        when(exportCore.checkExportIn(88L)).thenReturn(false);
        when(taskRepository.getByUserExportTaskID(88L)).thenReturn(couponTask);
        when(detailRepository.countByTaskId(10L)).thenReturn(0L);

        service.export(exportTask);

        assertEquals("当前任务无券码明细", exportTask.getDesc());
        verify(exportCore).exportIn(exportTask);
        verify(exportCore).failure(exportTask);
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run:

```bash
mvn -pl mc-cardvoucher-taskservice -am -Dtest=CouponCodeExportExcelServiceTest -Dsurefire.failIfNoSpecifiedTests=false test
```

Expected: compilation fails because `CouponCodeExportExcelService` does not exist.

- [ ] **Step 3: 实现最小导出服务**

创建 `CouponCodeExportExcelService.java`：

```java
package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.common.utils.ExcelHelper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportDetailState;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportDetailRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportTaskRepository;
import com.jd.mallcoo.cardvoucher.taskservice.util.ConfigHelper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.File;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.UUID;

@Service
public class CouponCodeExportExcelService implements IExportService {

    private static final DateTimeFormatter DATE_TIME_FORMAT =
            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
    private static final DateTimeFormatter FILE_TIME_FORMAT =
            DateTimeFormatter.ofPattern("yyyyMMddHHmmss");
    private static final int XLS_MAX_DATA_ROWS = 60_000;

    @Autowired private CouponCodeExportTaskRepository taskRepository;
    @Autowired private CouponCodeExportDetailRepository detailRepository;
    @Autowired private ExportCore exportCore;
    @Autowired private ConfigHelper configHelper;

    @Override
    public void export(UserExportTask exportTask) {
        if (exportTask.getExportTaskType() != ExportTaskType.CouponCodeExport.getCode()
                || exportCore.checkExportIn(exportTask.getId())) {
            return;
        }

        exportCore.exportIn(exportTask);
        CouponCodeExportTask task = taskRepository.getByUserExportTaskID(exportTask.getId());
        if (task == null) {
            fail(exportTask, "未找到对应券码导出任务");
            return;
        }

        long count = detailRepository.countByTaskId(task.getId());
        if (count == 0) {
            fail(exportTask, "当前任务无券码明细");
            return;
        }

        try {
            int pageSize = Math.min(Integer.parseInt(configHelper.getSingleQueryCount()), XLS_MAX_DATA_ROWS);
            LocalDateTime now = LocalDateTime.now();
            String root = System.getProperty("user.dir") + File.separator;
            String relative = "CouponExport/" + now.getYear() + "/" + now.getMonthValue() + "/"
                    + now.getDayOfMonth() + "/" + exportTask.getUid() + "/CouponCodeExport/";
            String batch = UUID.randomUUID().toString().replace("-", "").substring(0, 16);
            String tempPath = root + relative + batch + File.separator;
            String saveAbsolutePath = root + relative + "Release/" + batch + File.separator;

            int pages = (int) Math.ceil((double) count / pageSize);
            for (int page = 0; page < pages; page++) {
                List<CouponCodeExportDetail> details =
                        detailRepository.getPageByTaskId(task.getId(), page * pageSize, pageSize);
                if (details == null || details.isEmpty()) {
                    throw new IllegalStateException("券码明细分页查询结果为空, page=" + page);
                }
                String fileName = "券码列表 " + now.format(FILE_TIME_FORMAT) + "-[" + page + "].xls";
                ExcelHelper.exportExcel(createDataTable(task, details), tempPath, fileName);
            }

            String fileKey = configHelper.getUploadBaseKey() + "/CouponCodeExport/" + exportTask.getUid();
            exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath, "券码列表", exportTask);
        } catch (Exception ex) {
            fail(exportTask, "生成失败，异常原因：【" + ex.getMessage() + "】");
        }
    }

    List<Map<String, Object>> createDataTable(CouponCodeExportTask task,
                                               List<CouponCodeExportDetail> details) {
        List<Map<String, Object>> rows = new ArrayList<>(details.size());
        for (CouponCodeExportDetail detail : details) {
            Map<String, Object> row = new LinkedHashMap<>();
            row.put("券模板编号", task.getRuleNo());
            row.put("节点ID", task.getNodeID());
            row.put("一级渠道ID", task.getId());
            row.put("二级渠道ID", detail.getId());
            row.put("三级渠道ID", detail.getBusinessID());
            row.put("四级渠道ID", detail.getTraceID());
            row.put("券码", detail.getVCode());
            row.put("导出时间", detail.getCreateTime() == null ? "" : detail.getCreateTime().format(DATE_TIME_FORMAT));
            CouponCodeExportDetailState state = CommonEnum.getEnum(
                    detail.getSendState(), CouponCodeExportDetailState.class);
            row.put("发券状态", state == null ? "" : state.getDesc());
            rows.add(row);
        }
        return rows;
    }

    private void fail(UserExportTask task, String message) {
        task.setDesc(message);
        exportCore.failure(task);
    }
}
```

- [ ] **Step 4: 运行服务测试**

Run:

```bash
mvn -pl mc-cardvoucher-taskservice -am -Dtest=CouponCodeExportExcelServiceTest -Dsurefire.failIfNoSpecifiedTests=false test
```

Expected: `BUILD SUCCESS`, 2 tests pass.

- [ ] **Step 5: 提交服务改动**

```bash
git add mc-cardvoucher-taskservice/src/main/java/com/jd/mallcoo/cardvoucher/taskservice/export/CouponCodeExportExcelService.java mc-cardvoucher-taskservice/src/test/java/com/jd/mallcoo/cardvoucher/taskservice/export/CouponCodeExportExcelServiceTest.java
git commit -m "feat: export coupon codes to excel"
```

---

### Task 3: 接入统一调度和 HTTP 触发端点

**Files:**
- Modify: `mc-cardvoucher-taskservice/src/main/java/com/jd/mallcoo/cardvoucher/taskservice/export/ExportUnificationService.java`
- Modify: `mc-cardvoucher-export-hostweb/src/main/java/com/jd/mallcoo/cardvoucher/export/hostweb/controller/ExportController.java`

- [ ] **Step 1: 在 ExportUnificationService 增加锁和分发入口**

在锁 key 常量区增加：

```java
private static final String KEY_EXPORT_COUPONCODEEXPORTSERVICE_NAME = "Export_CouponCodeExportService";
```

在其他公开锁方法旁增加：

```java
public void couponCodeExportServiceTaskLock() {
    taskLockRedis.jobLock(KEY_EXPORT_COUPONCODEEXPORTSERVICE_NAME, 7200,
            this::couponCodeExportServiceTask);
}

private void couponCodeExportServiceTask() {
    handleTask(ExportTaskType.CouponCodeExport);
}
```

- [ ] **Step 2: 在 ExportController 增加触发端点**

在类末尾增加：

```java
@PostMapping("CouponCodeExportServiceTask")
@GetMapping("CouponCodeExportServiceTask")
@Operation(summary = "数据导出 - 券码列表")
public JobResponse<String> couponCodeExportServiceTask() {
    CompletableFuture.runAsync(exportUnificationService::couponCodeExportServiceTaskLock);
    return JobResponse.ok(null, "触发完成");
}
```

- [ ] **Step 3: 编译触发链**

Run:

```bash
mvn -pl mc-cardvoucher-export-hostweb -am -DskipTests package
```

Expected: `BUILD SUCCESS`; `CouponCodeExportExcelService` 被 taskservice 编译，mp detail mapper 被 export-hostweb 的现有 `@MapperScan("com.jd.mallcoo.cardvoucher.mp.repository.mapper")` 覆盖。

- [ ] **Step 4: 提交调度端点**

```bash
git add mc-cardvoucher-taskservice/src/main/java/com/jd/mallcoo/cardvoucher/taskservice/export/ExportUnificationService.java mc-cardvoucher-export-hostweb/src/main/java/com/jd/mallcoo/cardvoucher/export/hostweb/controller/ExportController.java
git commit -m "feat: add coupon code export job endpoint"
```

---

### Task 4: 更新知识库并完成验证

**Files:**
- Modify: `docs/EXPORT_KNOWLEDGE_BASE.md`

- [ ] **Step 1: 更新长期文档**

在 `docs/EXPORT_KNOWLEDGE_BASE.md` 同步以下事实：

```markdown
- ExportController 现有 8 个导出触发端点；券码导出端点为 `/Export/CouponCodeExportServiceTask`。
- `CouponCodeExportExcelService` 处理 `ExportTaskType.CouponCodeExport(19)`。
- 数据流：ts 发券完成将 UserExportTask 回置 Queue → export 取一条任务 → 按 UserExportTaskID 反查 CouponCodeExportTask → 分页读取 CouponCodeExportDetail → 多个 xls 压缩上传 OSS。
- Excel 列为：券模板编号、节点ID、一级渠道ID、二级渠道ID、三级渠道ID、四级渠道ID、券码、导出时间（明细 CreateTime）、发券状态。
```

同时把 §4 类型清单补充：

```markdown
| 19 | CouponCodeExport（券码导出） | `/Export/CouponCodeExportServiceTask` | CouponCodeExportExcelService |
```

- [ ] **Step 2: 运行聚焦测试**

Run:

```bash
mvn -pl mc-cardvoucher-mp-repository,mc-cardvoucher-taskservice -am -Dtest=CouponCodeExportExcelRepositoryTest,CouponCodeExportExcelServiceTest -Dsurefire.failIfNoSpecifiedTests=false test
```

Expected: `BUILD SUCCESS`, 4 tests pass.

- [ ] **Step 3: 运行最终构建**

Run:

```bash
mvn -pl mc-cardvoucher-export-hostweb -am clean package -DskipTests
```

Expected: `BUILD SUCCESS`.

- [ ] **Step 4: 检查最终差异**

Run:

```bash
git status --short
```

Expected: only intended coupon-code Excel export and knowledge-base files are changed; `git diff --check` prints nothing.

- [ ] **Step 5: 提交文档**

```bash
git add docs/EXPORT_KNOWLEDGE_BASE.md
git commit -m "docs: document coupon code excel export"
```
