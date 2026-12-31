# 识别元数据查询接口对接与前端展示页面

**日期：** 2026-08-06  
**范围：** mc-model-engine-mp（后端）+ mc-model-web（前端）

---

## 背景与目标

识别调用时，`MetadataPersistenceService` 已将每笔识别结果写入两张 MongoDB 集合：
- `m_recognition_metadata`（主表）
- `m_recognition_metadata_field`（字段明细表）

目前 mp 管理后台无任何元数据查询入口。本期目标：在 mp 后端新增两个查询接口，并在前端 mc-model-web 新增"识别记录"列表页与字段明细抽屉，供运营和开发调试使用。

---

## 架构设计

### 方案选择

采用**方案 A**：mp 模块按扁平结构自建 Repository，不跨模块复用 service 侧 Repository，符合项目规范。

### 后端新增文件

```
mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/
├── controller/  MetadataController.java
├── service/     MetadataService.java
├── repository/  MetadataRepository.java          # 主表只读查询
│               MetadataFieldRepository.java      # 字段表只读查询
└── contract/
    ├── MetadataPageListRequest.java
    ├── vo/MetadataVo.java
    └── vo/MetadataFieldVo.java
```

### 前端新增文件

```
mc-model-web/src/
├── views/model/metadata/index.vue
└── apis/model/metadata.ts
```

`src/apis/model/types.ts` 追加识别状态枚举。

---

## 后端接口详细设计

### 接口1：分页列表

**路径：** `POST /model/metadata/pageList`

**Request（MetadataPageListRequest）：**

| 字段 | 类型 | 说明 |
|------|------|------|
| orderNo | String | 订单号精确查询，可空 |
| mallId | Long | 商场ID，可空 |
| status | Integer | 识别状态（1成功/2失败/3部分失败），可空 |
| planId | Long | 方案ID，可空 |
| routeId | Long | 路由ID，可空；有值时触发两步查询 |
| startTime | String | 创建时间起始（yyyy-MM-dd HH:mm:ss），可空 |
| endTime | String | 创建时间截止，可空 |
| pageIndex | int | 页码，从1开始 |
| pageSize | int | 每页条数 |
| lastId | Long | 游标（lastId分页），首页传0或不传 |

**Response（MetadataVo）：**

| 字段 | 类型 | 说明 |
|------|------|------|
| id | Long | 主键 |
| orderNo | String | 订单号 |
| mallId | Long | 商场ID |
| sourceType | Integer | 来源类型（1-photobonus 2-评估） |
| imageUrl | String | 原始图片地址 |
| planId | Long | 方案ID快照 |
| planVersion | String | 方案版本快照 |
| capabilitySnapshots | String | 能力域快照JSON |
| status | Integer | 识别状态 |
| errorCode | String | 错误码（成功时为null） |
| createTime | String | 创建时间 |

**routeId 两步查询逻辑：**
1. 若请求携带 `routeId`，先从 `MetadataFieldRepository` 按 `route_id` 查出去重后的 `metadata_id` 集合
2. 将该集合作为额外过滤条件（`_id in [...]`）叠加到主表查询
3. `routeId` 为空时直接查主表，无性能影响

**totalCount：** 使用与列表相同的过滤条件（排除 lastId 游标）单独 count，保证翻页总数正确。

---

### 接口2：字段明细

**路径：** `POST /model/metadata/fieldDetail`

**Request：**

| 字段 | 类型 | 说明 |
|------|------|------|
| metadataId | Long | 主表ID，必填 |

**Response：** `List<MetadataFieldVo>`

| 字段 | 类型 | 说明 |
|------|------|------|
| id | Long | 主键 |
| metadataId | Long | 关联主表ID |
| orderNo | String | 订单号（冗余） |
| planId | Long | 方案ID快照 |
| routeId | Long | 路由ID |
| modelVersionId | Long | 版本ID |
| fieldCode | Integer | 字段编码 |
| value | String | 识别结果值 |
| status | Integer | 字段识别状态 |
| errorCode | String | 字段错误码 |

---

## 前端页面设计

### 页面路径

`src/views/model/metadata/index.vue`（文件即路由，自动注册为 `/model/metadata`）

### 筛选栏

| 控件 | 字段 | 说明 |
|------|------|------|
| 输入框 | orderNo | 订单号 |
| 输入框 | mallId | 商场ID |
| 下拉（动态加载） | planId | 方案，调用 planPageList 获取选项 |
| 下拉（动态加载） | routeId | 路由模板，调用 routePageList 获取选项 |
| 下拉（静态） | status | 识别状态（成功/失败/部分失败） |
| 日期时间范围 | startTime/endTime | 创建时间范围 |
| 按钮 | — | 查询 / 重置 |

### 列表列

| 列名 | 字段 | 备注 |
|------|------|------|
| ID | id | — |
| 订单号 | orderNo | — |
| 商场ID | mallId | — |
| 来源类型 | sourceType | 1-photobonus 2-评估 |
| 方案ID | planId | — |
| 方案版本 | planVersion | — |
| 识别状态 | status | el-tag，颜色映射 |
| 错误码 | errorCode | 成功时不展示 |
| 创建时间 | createTime | — |
| 操作 | — | "查看明细"按钮 |

### 字段明细抽屉

点击"查看明细"后打开右侧 `el-drawer`，内含字段明细表格：

| 列名 | 字段 |
|------|------|
| 路由ID | routeId |
| 版本ID | modelVersionId |
| 字段编码 | fieldCode |
| 识别值 | value |
| 字段状态 | status |
| 错误码 | errorCode |

### types.ts 新增枚举

```ts
/** 识别状态 */
export const RECOGNITION_STATUS = { SUCCESS: 1, FAILED: 2, PARTIAL: 3 } as const;
export const recognitionStatusMap: Record<number, string> = {
  1: '成功', 2: '失败', 3: '部分失败'
};
export const recognitionStatusTagType: Record<number, 'success' | 'danger' | 'warning'> = {
  1: 'success', 2: 'danger', 3: 'warning'
};
```

### API 文件（metadata.ts）

```ts
// src/apis/model/metadata.ts
import { modelPost } from './index';
import type { PageReq, Pager } from './types';

export interface MetadataPageReq extends PageReq {
  orderNo?: string;
  mallId?: number;
  status?: number;
  planId?: number;
  routeId?: number;
  startTime?: string;
  endTime?: string;
}

export interface MetadataVo {
  id: number;
  orderNo: string;
  mallId: number;
  sourceType: number;
  imageUrl: string;
  planId: number;
  planVersion: string;
  capabilitySnapshots: string;
  status: number;
  errorCode?: string;
  createTime: string;
}

export interface MetadataFieldVo {
  id: number;
  metadataId: number;
  orderNo: string;
  planId: number;
  routeId: number;
  modelVersionId: number;
  fieldCode: number;
  value?: string;
  status: number;
  errorCode?: string;
}

export const metadataPageList = (req: MetadataPageReq): Promise<Pager<MetadataVo>> =>
  modelPost<Pager<MetadataVo>>('/model/metadata/pageList', req);

export const metadataFieldDetail = (metadataId: number): Promise<MetadataFieldVo[]> =>
  modelPost<MetadataFieldVo[]>('/model/metadata/fieldDetail', { metadataId });
```

---

## 数据库访问规范

- `MetadataRepository` 和 `MetadataFieldRepository` 继承 mp 的 `BaseRepository`
- 查询必须加 `biz_status = BizStatusEnum.NORMAL.getCode()` 过滤
- `totalCount` 使用不含 lastId 游标的条件单独 count
- 均为只读查询，无需 `AuthRepUtil.buildUpdate()`

---

## 不在本期范围内

- 删除/修改元数据记录
- 元数据导出
- 字段名称关联展示（fieldCode 到字段名映射）
