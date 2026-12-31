# Export getList 入参平铺设计

**日期：** 2026-08-11  
**范围：** `POST /Export/V2/getList` 请求体去掉嵌套 `uet`，改为平铺筛选字段  
**前置：** `docs/superpowers/specs/2026-08-11-export-getlist-simplify-design.md`（按当前用户 uid 查询、BizResult 出参）

## 目标

将导出任务列表查询入参从嵌套 `ExportTaskRequest.uet` 改为平铺字段：导出类型、导出状态、导出时间（起/止），并保留分页。出参与下载接口不变。

## 已确认决策

| 项 | 决策 |
|----|------|
| 路径 / Controller | 仍 `POST /Export/V2/getList`，`ExportV2Controller` 透传 |
| DTO 策略 | 方案 1：原地改造 `ExportTaskRequest`，不新建 ListRequest |
| 分页 | 保留 `pageIndex` / `pageSize`；`<=0` 时分别回落 1 / 20 |
| 时间字段名 | `exportTimeBegin` / `exportTimeEnd`（对应库字段 `ExportInTime`） |
| 筛选空值语义 | 仅 `null` 表示不过滤；`0` 为合法等值查询条件 |
| 类型字段 | `exportTaskType`、`status` 使用 `Integer`（可空） |
| 查询范围 | 仍仅按当前登录用户 `uid` |
| DownloadFile / 出参 | 不改；仍 `BizResult<ExportListResponse>{list,total}` |

## 入参（平铺后）

`ExportTaskRequest`：

| 字段 | 类型 | 说明 |
|------|------|------|
| exportTaskType | Integer | 导出类型；`null`=不过滤 |
| status | Integer | 导出状态；`null`=不过滤 |
| exportTimeBegin | LocalDateTime | 导出时间起 |
| exportTimeEnd | LocalDateTime | 导出时间止 |
| pageIndex | int | 页码 |
| pageSize | int | 页大小 |

**删除字段：** `uet`、`createTimeBegin`、`createTimeEnd`（以及此前已删除的 `mallID` / `mGroupID`）。

### 请求示例

```json
{
  "exportTaskType": 1,
  "status": null,
  "exportTimeBegin": "2026-08-01T00:00:00",
  "exportTimeEnd": "2026-08-11T23:59:59",
  "pageIndex": 1,
  "pageSize": 10
}
```

## 调用链

```
POST /Export/V2/getList
  → ExportV2Controller.getList(ExportTaskRequest)
  → UserExportTaskService.getList(req)
       1. req == null → BizResultUtil.fail("查询参数不能为空")
       2. uid = AuthContextUtil.getCurrentUser().getId()（可测重载注入 uid）
       3. repository.getPageList(uid, exportTaskType, status,
              exportTimeBegin, exportTimeEnd, pageSize, pageIndex)
       4. 映射 UserExportTaskModel，补全 type/status 描述
       5. BizResultUtil.success(ExportListResponse{list, total})
```

## Repository 查询条件

`UserExportTaskRepository.getPageList` / `buildSelectWhere` 改为平铺参数，不再接收 `UserExportTask` 作查询条件：

| 条件 | 行为 |
|------|------|
| UID | 始终 `eq("UID", uid)` |
| exportTaskType | `!= null` 时 `eq("ExportTaskType", value)`（含 0） |
| status | `!= null` 时 `eq("Status", value)`（含 0） |
| 时间 | 起/止均有且 end≥begin → `ExportInTime` 闭区间；仅起 / 仅止 → 单边；否则不加时间条件 |
| 排序 / 分页 | `_id` 降序 + LIMIT skip,pageSize |

**注意：** 不再使用 `BaseNumberUtil.gtZero` 判断 type/status（避免把合法 `0` 当成「不过滤」）。

## 变更文件

| 文件 | 变更 |
|------|------|
| `contractmodel/.../config/ExportTaskRequest.java` | 去 `uet`；加平铺字段；时间改名 |
| `mp-repository/.../UserExportTaskRepository.java` | `getPageList`/`buildSelectWhere` 平铺参数与 null 语义 |
| `mp-service/.../UserExportTaskService.java` | 传平铺字段，不再读 `req.uet` |
| `mp-service/.../UserExportTaskServiceTest.java` | 对齐新入参；覆盖 null 不过滤 / 0 会过滤 |
| `docs/EXPORT_KNOWLEDGE_BASE.md` §7.3 | 请求示例与路径对齐 `/Export/V2/getList` |

`ExportV2Controller` 仅依赖类型字段变化，方法体保持透传即可。

## 非目标

- 不新建 `ExportListRequest` DTO
- 不改 `DownloadFile`、任务创建、导出执行链路
- 不改 `UserExportTaskModel` 字段集与 `ExportListResponse` 出参形态
- 不恢复 mall/group 过滤或越权校验

## 测试要点

1. 正常分页：返回成功，`data.list` / `data.total` 正确，含 type/status Desc  
2. `exportTaskType` / `status` 为 `null`：不向 repository 条件拼对应等值  
3. `exportTaskType` 或 `status` 为 `0`：带等值条件  
4. 时间字段使用 `exportTimeBegin` / `exportTimeEnd` 传入 repository  
5. `DownloadFile` 行为不变  
