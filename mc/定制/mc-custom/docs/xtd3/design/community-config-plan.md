# 社区认证页配置管理 — 三端实现计划

> **日期**：2025-09-21
> **分支**：mc-custom `feature/xtd-login-auth` / mp.custom `feature/xtd-community-auth` / Weapp.Custom `feature/xtd-login-auth`
> **目标**：将社区身份认证首页从"写死 3 个类型"改造为"后台可配置卡片列表"，nearbyOffice 楼宇支持后台导入，C 端动态渲染。

---

## 一、需求拆解

### 现状
- C 端 `auth.config.js` 写死 3 个认证类型（ruianOwner/ruianOffice/nearbyOffice），首页渲染 3 张 716×240 卡片。
- nearbyOffice 楼宇列表写死 30 条（`buildingList`），按拼音分组。
- form/building/history 三页围绕这 3 个类型实现。

### 目标
1. **认证类型只保留 `nearbyOffice`**，删除 ruianOwner / ruianOffice。
2. **新增"配置管理"**：后台可配置首页卡片列表，每个配置项：
   - 类型二选一：`poster`（海报）或 `nearbyOffice`（周边办公认证）
   - 一张图片 718×240
   - `poster` 类型带跳转链接；`nearbyOffice` 类型点击进认证表单
3. **楼宇可导入**：nearbyOffice 的楼宇列表从后台导入，C 端动态拉取，不再写死。
4. **权限点复用现有**，不新建（见第四节）。

---

## 二、数据模型（MongoDB，mc-custom）

### 2.1 配置卡片 `Xtd3CommunityConfig`
集合名：`Xtd3CommunityConfig`

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| _id | long | 主键 |
| MallID | long | 商场ID（继承 BaseMallIdEntity） |
| Type | String | `poster` / `nearbyOffice` |
| Title | String | 卡片标题（海报展示用，认证类型可留空） |
| Image | String | 卡片图片 718×240 |
| SysfunctionID | String | 系统功能ID（poster 跳转用，custom-system 组件） |
| CmsType | int | 跳转类型：0=系统功能 2=自定义链接 |
| Url | String | 自定义跳转链接（CmsType=2 时用） |
| SortOrder | long | 排序权重，越小越靠前 |
| BizStatus | int | 1=启用 0=禁用 |
| IsDel | Boolean | 软删 |
| CreateTime / UpdateTime | LocalDateTime | |

### 2.2 周边办公楼宇 `Xtd3CommunityBuilding`
集合名：`Xtd3CommunityBuilding`

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| _id | long | 主键 |
| MallID | long | 商场ID |
| Name | String | 楼宇名称 |
| Letter | String | 拼音首字母（用于分组） |
| SortOrder | long | 排序 |
| IsDel | Boolean | 软删 |
| CreateTime | LocalDateTime | |

> 导入时由后端根据 Name 计算拼音首字母（用 pinyin4j 或简单映射），前端只传名称列表。

---

## 三、接口设计

### 3.1 C 端接口（host-api，无需权限，路径前缀 `/api/customv3`）

**`Xtd3CommunityConfigController`**

| 接口 | 路径 | 说明 |
| --- | --- | --- |
| 获取配置列表 | `Xtd3CommunityConfig/GetList` | 返回启用的卡片列表（BizStatus=1, IsDel≠true），按 SortOrder 升序 |
| 获取楼宇列表 | `Xtd3CommunityConfig/GetBuildingList` | 返回 nearbyOffice 楼宇，按 Letter 升序 |

### 3.2 MP 后台接口（host-mp，复用现有权限点）

**`Xtd3CommunityConfigMpController`**

| 接口 | 路径 | 权限 | 说明 |
| --- | --- | --- | --- |
| 配置列表 | `Xtd3CommunityConfig/GetList` | XTD3ServiceView | 全量列表（含禁用） |
| 新建/编辑配置 | `Xtd3CommunityConfig/Save` | XTD3ServiceManage | id>0 编辑，否则新建 |
| 删除配置 | `Xtd3CommunityConfig/Delete` | XTD3ServiceManage | 软删 |
| 切换启停 | `Xtd3CommunityConfig/ChangeStatus` | XTD3ServiceManage | |
| 拖拽排序 | `Xtd3CommunityConfig/Sort` | XTD3ServiceManage | |
| 楼宇列表 | `Xtd3CommunityConfig/GetBuildingList` | XTD3ServiceView | 全量 |
| 导入楼宇 | `Xtd3CommunityConfig/ImportBuildings` | XTD3ServiceManage | Excel 上传（EasyExcel），后端算拼音首字母，覆盖式写入 |
| 删除楼宇 | `Xtd3CommunityConfig/DeleteBuilding` | XTD3ServiceManage | 软删 |

---

## 四、权限点（复用现有，不新建）

| Code | 用途 | 测试ID | 生产ID |
| --- | --- | --- | --- |
| `XTD3ServiceView` | 配置/楼宇 列表查看 | 6037 | 5432 |
| `XTD3ServiceManage` | 配置/楼宇 增删改 + 导入 | 6038 | 5433 |

> 复用服务管理的查看/管理权限点，不新增权限点常量，不新增权限注册。

---

## 五、后端 mc-custom 实现清单

### 5.1 pojo（mc-custom-pojo）
- `pojo/mongo/custom/xtd3community/Xtd3CommunityConfig.java` — 继承 BaseMallIdEntity
- `pojo/mongo/custom/xtd3community/Xtd3CommunityBuilding.java` — 继承 BaseMallIdEntity

### 5.2 contract（mc-custom-contract，C端）
- `request/xtd3community/Xtd3CommunityConfigListRequest.java`（继承 IdRequest）
- `response/xtd3community/Xtd3CommunityConfigListResponse.java`（含 ConfigItem 列表）
- `response/xtd3community/Xtd3CommunityBuildingListResponse.java`（含 BuildingItem 列表）

### 5.3 mpcontract（mc-custom-mpcontract，MP端）
- `request/xtd3community/Xtd3CommunityConfigRequest.java`（id/type/title/image/sysfunctionID/cmsType/url）
- `request/xtd3community/Xtd3CommunityStatusRequest.java`（id/status）
- `request/xtd3community/Xtd3CommunitySortRequest.java`（ids 列表）
- `request/xtd3community/Xtd3CommunityBuildingImportRequest.java`（names 列表）
- `response/xtd3community/Xtd3CommunityConfigListResponse.java`
- `response/xtd3community/Xtd3CommunityBuildingListResponse.java`

### 5.4 core service（mc-custom-core，C端）
- `service/custom/Xtd3CommunityConfigService.java`
  - `getConfigList(mallId)` → 查启用列表
  - `getBuildingList(mallId)` → 查楼宇按字母分组

### 5.5 mpcore service（mc-custom-mpcore，MP端）
- `service/custom/Xtd3CommunityConfigMpService.java`（继承 ServiceBase）
  - 配置：getList / save / delete / changeStatus / sort
  - 楼宇：getBuildingList / importBuildings（含拼音首字母计算）/ deleteBuilding

### 5.6 controller
- C端：`host/open/web/controller/Xtd3CommunityConfigController.java`（2 接口）
- MP：`host/mp/web/controller/Xtd3CommunityConfigMpController.java`（8 接口）

---

## 六、MP 后台 mp.custom 实现清单

### 6.1 API 封装
- `src/api/xtd3-community-config-api.js`（配置 5 函数 + 楼宇 3 函数）

### 6.2 页面
- `src/views/custom/xtd/communityConfig/index.vue` — 配置列表
  - 表格：ID、类型(poster/nearbyOffice)、图片缩略、标题、跳转链接、状态、排序、操作
  - 新建/编辑弹窗：类型选择 → poster 用 `custom-system` 组件配置跳转，nearbyOffice 无跳转
  - 图片上传（custom-upload，限制 718×240）
  - 拖拽排序 + 启停开关 + 删除
- `src/views/custom/xtd/communityConfig/building.vue` — 楼宇管理
  - 楼宇列表（表格：名称、字母、操作）
  - 导入按钮 → Excel 上传（EasyExcel 模板：单列「楼宇名称」），覆盖式导入
  - 单条删除

### 6.3 路由（src/router/modules/xtd.js）
在 `communityAuth` 菜单组下新增：
```js
{
  path: "/a/custom/xtd/communityAuth",
  children: [
    { path: "auditList", ... },           // 已有
    { path: "config",  name: "XTD3CommunityConfig",  ... },  // 新增：配置管理
    { path: "building", name: "XTD3CommunityBuilding", ... }, // 新增：楼宇管理
  ]
}
```

---

## 七、C 端小程序 Weapp.Custom 实现清单

均在 `custom/新天地V3/views/communityAuth/`。

### 7.1 api.js — 新增 2 接口
```js
export const getConfigList = () => instance(`${BASE_URL_CONFIG}/GetList`, ...)
export const getBuildingList = () => instance(`${BASE_URL_CONFIG}/GetBuildingList`, ...)
```
> BASE_URL 指向 `api/customv3/Xtd3CommunityConfig`。

### 7.2 auth.config.js — 精简
- 删除 `authTypes`（3 个写死类型）
- 删除 `buildingList` / `groupByLetter`（移到后台）
- 删除 `authStatusMap` / `historyRecords`（mock 数据）
- 保留 `AUTH_STATUS` / `statusTextMap` / `historyStatusText` / `historyStatusColor`（状态常量）

### 7.3 buildings.js — 删除
（已创建的文件删除，楼宇改从接口拉）

### 7.4 index 页（首页）
- `index.js`：`fetchStatusList` → 改为 `fetchConfigList`，拉配置卡片列表；只对 nearbyOffice 类型拉认证状态
- `index.wxml`：渲染配置卡片，点击逻辑：
  - `poster` → `goRoutePage(linkUrl)` 跳转
  - `nearbyOffice` → 跳认证表单页
- `index.scss`：卡片 716×240 保持不变

### 7.5 form 页
- 仅 nearbyOffice，表单不变（楼宇+公司+名片）

### 7.6 building 页
- `building.js`：从 `import { buildingList } from '../auth.config'` 改为 `import { getBuildingList } from '../api'`，onLoad 异步拉取
- 分组逻辑 `groupByLetter` 保留在页面内（或 utils）

### 7.7 history 页
- `authTypeTitleMap` 精简为 `{ nearbyOffice: '周边办公认证' }`，或从配置接口取标题

---

## 八、实施顺序

1. **后端 mc-custom**：pojo → contract → core/mpcore service → controller（C 端 + MP 端）
2. **MP 后台 mp.custom**：api 封装 → 配置页 → 楼宇页 → 路由
3. **C 端 Weapp.Custom**：api.js → auth.config.js 精简 → index 改造 → building 改造 → form/history 精简
4. **联调**：MP 配置卡片 + 导入楼宇 → C 端首页渲染 → nearbyOffice 认证流程

---

## 九、已确认方案（原待确认项）

1. **拼音首字母**：引入 `pinyin4j`（`com.belerweb:pinyin4j:2.5.1`，轻量纯 Java 库，将中文转拼音取首字母）。Excel 导入楼宇后，后端自动计算 Letter 字段，前端不传。
   - pinyin4j 是什么：一个开源 Java 库，能把中文字符串转为拼音，支持取首字母（如"博银国际大厦"→"B"），用于楼宇按拼音分组。
   - mc-custom 当前无此依赖，需在 mc-custom-core（或 pojo）模块 pom 新增。
2. **楼宇导入方式**：**Excel 导入**（EasyExcel 已有依赖，多模块可用）。模板：单列「楼宇名称」，导入后后端算拼音首字母，覆盖式写入（先删后增或 upsert）。
3. **poster 跳转**：使用项目已有 **`custom-system` 跳转组件**（关联系统功能 SysfunctionID + 支持自定义链接 CmsType=2），与 jywy/homeConfig 等模块一致。后端存储 SysfunctionID / CmsType / Url 三字段，C 端按系统功能配置跳转。
4. **权限点**：复用 `XTD3ServiceView` / `XTD3ServiceManage`，不新建。
