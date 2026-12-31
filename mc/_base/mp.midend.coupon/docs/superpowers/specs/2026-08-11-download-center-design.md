# 下载中心（导出任务列表）设计

## 目标

在本仓库新增「下载中心」列表页：按导出类型、导出状态、导出时间筛选导出任务；展示任务信息；仅在导出成功时可下载文件（直接落盘，不跳转新业务页）。

## 不做

- 不改 `handlerExportCommon` 及外部「前往下载中心」跳转（仍指向 `/a/shopping/DownLoadCenter/Index`）。
- 不配置前端菜单（菜单由后端 + mp-layout 下发）。
- 不做高级筛选、批量下载、列表自动轮询刷新。
- 本次不强制沉淀 `docs/knowledge/download-center/prd.md`（实现后可补）。

## 决策摘要

| 项                | 结论                                                    |
| ----------------- | ------------------------------------------------------- |
| 模块目录          | `downloadCenter`                                        |
| 页面标题          | 下载中心                                                |
| 实现方式          | 标准业务域模块（types + apis + views + mock + 单测）    |
| 用户列            | `userName`（接口稍后补字段；缺失显示 `-`）              |
| 下载按钮          | 仅 `status === 3`（导出成功）显示；点击直接下载文件     |
| 导出时间列 / 筛选 | 对应 `exportInTime` / `exportTimeBegin`+`exportTimeEnd` |

## 页面结构与交互

**路由**：`src/views/downloadCenter/List.vue`

```ts
definePage({
  name: 'DownloadCenterList',
  meta: { title: '下载中心' },
});
```

自动路由 path 以 `unplugin-vue-router` 生成为准（预期 `/downloadCenter/List`，基路径 `/a/mpv-coupon`）。

**布局**（对齐现有列表如第三方券）：

- 单个 `el-card` + `h3`「下载中心」+ `el-divider`
- 筛选表单：`label-width="120px"`，`el-row` / `el-col` 栅格
- 查询 / 重置：`round plain type="primary"`；重置回第一页
- 表格 + `el-pagination`（`prev, pager, next, sizes`，`prev-text`/`next-text` 中文）

**筛选字段**

| UI       | 控件                  | API 字段                            |
| -------- | --------------------- | ----------------------------------- |
| 导出类型 | `el-select` clearable | `exportTaskType`                    |
| 导出状态 | `el-select` clearable | `status`                            |
| 导出时间 | `daterange`           | `exportTimeBegin` / `exportTimeEnd` |

**表格列**：id、用户（`userName`）、导出数据类型、导出状态、描述、导出时间（`exportInTime`）、操作（下载）。

**下载**：调用下载接口后触发浏览器保存文件；不打开下载中心以外的业务页。

## 模块结构

```
mock/downloadCenter/index.ts
src/types/downloadCenter.ts
src/apis/downloadCenter/index.ts
src/apis/downloadCenter/__tests__/index.spec.ts
src/views/downloadCenter/List.vue
src/views/downloadCenter/types.ts          # re-export @/types/downloadCenter
src/views/downloadCenter/constants.ts
src/views/downloadCenter/__tests__/constants.spec.ts
src/views/downloadCenter/__tests__/List.spec.ts
```

遵循 `vue-table-form-page` skill：views / components **禁止**直接 `import defHttp`；统一走 `@a/downloadCenter`。

## 接口契约

前缀与现有域一致：`/api/mpv-coupon`。

### 导出列表分页查询

- **方法 / 路径**：`POST /Export/V2/getList`
- **请求体**（`ExportTaskRequest`）：

| 字段              | 说明                          |
| ----------------- | ----------------------------- |
| `exportTaskType`  | 导出类型；不传 / null 不过滤  |
| `status`          | 导出状态；不传 / null 不过滤  |
| `exportTimeBegin` | 导出时间起（按 ExportInTime） |
| `exportTimeEnd`   | 导出时间止                    |
| `pageIndex`       | 页码                          |
| `pageSize`        | 页大小                        |

- **响应**：双层包装；业务层 `bizCode === 1` 取 `data`：

| 字段    | 说明                    |
| ------- | ----------------------- |
| `list`  | `UserExportTaskModel[]` |
| `total` | 总数                    |

列表项关键字段：`id`、`userName`（待后端补充）、`exportTaskType`、`exportTaskTypeDesc`、`status`、`statusDesc`、`desc`、`exportInTime`、`downloadUrl` 等。

### 下载文件

- **方法 / 路径**：`GET /Export/V2/DownloadFile?id={id}`
- **行为**：`responseType: 'blob'`（或等价 `fetch`）触发文件下载；失败 `ElMessage.error`。

### UI → API 转换

- 枚举筛选项 UI 用 `''` 表示「全部」→ API 传 `undefined`
- 空日期不传
- 分页：UI `page` / `pageSize` → API `pageIndex` / `pageSize`

## 枚举

### 导出状态 `ExportStatus`

| 值  | 文案     |
| --- | -------- |
| 1   | 排队中   |
| 2   | 导出中   |
| 3   | 导出成功 |
| 4   | 失败     |
| 5   | 已失效   |

表格可用 `el-tag`；优先展示接口 `statusDesc`，缺省回退本地 map。

### 导出类型 `ExportTaskType`

| 值  | 文案                   |
| --- | ---------------------- |
| 1   | 券详细                 |
| 2   | 第三方券               |
| 3   | 渠道领取详细           |
| 5   | 猫管家发券             |
| 6   | 线下主动发券操作记录   |
| 7   | 导出投放点数据         |
| 9   | 导出发券详情数据       |
| 10  | 猫管家发券列表         |
| 11  | 猫管家券操作列表       |
| 12  | 猫管家发券记录列表     |
| 13  | 撤销核销记录列表       |
| 14  | 券库存投放渠道记录列表 |
| 15  | 券码导出-纯券码        |
| 16  | 券码导出-可扫券码      |
| 17  | 券转赠记录列表         |
| 18  | 猫管家券核销明细       |

（无 4、8。）下拉与展示优先 `exportTaskTypeDesc`，缺省回退本地 map。类型用联合类型，不用 TS `enum`。

## 错误处理

- 列表：`try/catch/finally`；失败提示；`loading` 在 finally 关闭。
- 下载：仅成功态可见；请求失败或非文件响应时提示，不打开空白页。
- `userName` 缺失：显示 `-`。

## 测试与验收

**单测**

- `apis`：列表入参转换 + 解包；下载请求参数
- `constants`：状态 / 类型 options 完整
- `List`：筛选重置；仅成功态渲染下载按钮（mock `@a/downloadCenter`）

**验收**

1. 可按导出类型、导出状态、导出时间筛选并分页。
2. 表格列含 id、用户、导出数据类型、导出状态、描述、导出时间、操作。
3. 仅「导出成功」显示下载；点击直接落盘。
4. 页面结构与现有列表页一致。
