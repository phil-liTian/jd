# Export ListView 改为 v2 返回形态设计

**日期：** 2026-08-11  
**范围：** 后台 `ExportController.listView`（`POST/GET /Export/ListView`）  
**参考：** `ChannelController.useChannelListView` / `UseChannelService.getList`

## 目标

将导出任务列表查询从旧版 `Result<List<UserExportTaskModel>>`（顶层 `count`）改为 v2 形态：`BizResult<ExportListResponse>`，`data` 内为 `{list, total}`。`DownloadFile` 保持不变。

## 已确认决策

| 项 | 决策 |
|----|------|
| 路径 | 原地改造：仍用 `/Export/ListView`，不另开 V2 路径 |
| 入参 | 保持 `ExportTaskRequest`（嵌套 `uet`、时间范围、`mallID`、分页） |
| 出参 | `BizResult<ExportListResponse>`，`list` + `total` |
| 实现落点 | Service 直接返回 `BizResult`（方案 1），对齐 UseChannel |
| DownloadFile | 不改 |

## 调用链

```
POST|GET /Export/ListView
  → ExportController.listView(ExportTaskRequest)
       1. 从 request 取 uet / 时间 / mallID / 分页
       2. 注入当前用户 uid、mallID 到 uet
       3. uetService.getExportList(...)
  → UserExportTaskService.getExportList(...)
       1. 越权检查（mallID/groupID）
       2. repository.getPageList
       3. 映射 UserExportTaskModel，补全 type/status 描述
       4. 返回 BizResultUtil.success(ExportListResponse{list, total})
```

## 新增 DTO

### ExportListResponse

包路径：`com.jd.mallcoo.cardvoucher.contract.dto.mp.config`（与 `ExportTaskRequest` 同包）

| 字段 | 类型 | 说明 |
|------|------|------|
| list | `List<UserExportTaskModel>` | 当前页数据 |
| total | long | 总条数 |

`UserExportTaskModel` 字段不变。

## 入参（不变）

`ExportTaskRequest`：

| 字段 | 说明 |
|------|------|
| uet | `UserExportTask` 查询条件 |
| createTimeBegin / createTimeEnd | 创建时间范围 |
| mallID | 写入 `uet.mallID` |
| mGroupID | 保留字段（现有 ListView 未使用） |
| pageIndex / pageSize | 分页 |

Controller 仍从登录态注入 `uet.uid`。

## 出参示例

```json
{
  "bizCode": 1,
  "data": {
    "list": [
      {
        "id": 1,
        "exportTaskType": 1,
        "exportTaskTypeDesc": "...",
        "status": 2,
        "statusDesc": "...",
        "createTime": "2026-08-11T10:00:00"
      }
    ],
    "total": 1
  }
}
```

## 错误处理

| 条件 | 行为 |
|------|------|
| `uet.mallID <= 0` 且 `uet.groupID <= 0` | `BizResultUtil.fail`，提示「请传入商场ID或者集团ID」 |
| 查询成功 | `BizResultUtil.success(response)` |

错误码与文案与现有越权检查语义一致，仅包装从 `Result` 改为 `BizResult`。

## 变更文件

| 文件 | 变更 |
|------|------|
| `contractmodel/.../config/ExportListResponse.java` | 新增 |
| `mp-service/.../UserExportTaskService.java` | `getExportList` 返回 `BizResult<ExportListResponse>` |
| `mp-website/.../ExportController.java` | `listView` 返回类型改为 `BizResult<ExportListResponse>` |
| `DownloadFile` / `GroupExportController` | 不改（后者仍注释） |

## 非目标

- 不扁平化请求体
- 不新增 `/ListViewV2` 路径
- 不改下载、任务创建、导出执行链路
- 不改 `UserExportTaskModel` 字段集

## 测试要点

1. 正常分页：返回 `bizCode` 成功，`data.list` / `data.total` 正确  
2. 未传 mallID 且无 groupID：失败提示与现网一致  
3. `DownloadFile` 行为不变  
4. 列表项仍含 `exportTaskTypeDesc` / `statusDesc`
