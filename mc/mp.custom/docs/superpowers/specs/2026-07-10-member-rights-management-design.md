# 会员权益管理 设计规格

> **范围：** 覆盖三端（mc-custom 后端 / mp.custom 后台前端 / Weapp.Custom 小程序 C 端）的整体设计。本次仅完成设计，实现按"后端先行 → 后端接口完成后再做 mp.custom 与小程序"的顺序推进，各自走独立的实现计划。
>
> **归属：** 新天地 V3（xtd3）。`mp.custom` 放 `src/views/custom/xtd/rights/`；`Weapp.Custom` 放 `custom/新天地V3`；`mc-custom` 全新设计，不复用星动权益等既有实现。

## 一、需求概述

### 后台（mp.custom）
- **两个页面**：权益分类、会员权益列表。
- 会员权益列表页筛选：权益名称、状态、展示期限、卡级、所属分类（5 个）。
- 列表页还包含两个入口：权益分类入口、全局配置入口（配置不同卡级的背景图）。
- 列表操作：新增、编辑、状态切换（启用/停用）。**不删除**。
- 权益分类页操作：新增、编辑、删除、状态切换。
- 全局配置页：配置每个卡级的背景图。
- 新增/编辑权益字段：权益名称、状态、展示期限（长期/时间段）、卡级（多选适配）、权重、类型（海报/月月领券）、调整地址、权益图片（按卡级配置）、所属权益分类。类型=月月领券时额外必选"会员优惠"。

### C 端（Weapp.Custom · 新天地V3）
- 返回当前用户卡级 + 可切换的卡级列表。
- 按卡级返回：该卡级全局背景图、分类列表（带 icon）、分类下权益列表（带该卡级图片）。
- C 端可切换查看其他卡级权益。
- **只做列表展示 + 跳转**，不实现领券/月度校验/升级逻辑（走"调整地址"跳转目标页处理）。

## 二、数据模型（mc-custom · MongoDB）

四个集合，全部带 `MallID + IsDel` 复合索引。卡级本身不维护字典，仅存 `CardLevelID` 引用会员体系。

### 2.1 `Xtd3RightsCategory`（权益分类，全局字典）
| 字段 | 类型 | 说明 |
|------|------|------|
| ID | Long | 主键 |
| Name | String | 分类名称（如"乐享无界""出行无界"） |
| Icon | String | 分类 icon 图片地址 |
| Sort | Integer | 排序 |
| Status | Integer | 状态（1启用/0停用） |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

### 2.2 `Xtd3Rights`（权益主表，全局字段）
| 字段 | 类型 | 说明 |
|------|------|------|
| ID | Long | 主键 |
| Name | String | 权益名称 |
| Status | Integer | 状态（1启用/0停用） |
| DisplayType | Integer | 展示期限类型（1长期/2时间段） |
| StartTime | DateTime | 起始时间（DisplayType=1 时为空） |
| EndTime | DateTime | 结束时间（DisplayType=1 时为空） |
| Weight | Integer | 权重（影响 C 端排序，降序） |
| Type | Integer | 类型（1海报/2月月领券） |
| RedirectUrl | String | 调整地址（跳转链接） |
| CategoryID | Long | 所属权益分类 ID |
| MemberPromotionID | String | 关联会员优惠（Type=2 时必填，Type=1 时为空） |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

### 2.3 `Xtd3RightsCardLevel`（权益-卡级关联，多对多）
| 字段 | 类型 | 说明 |
|------|------|------|
| ID | Long | 主键 |
| RightsID | Long | 权益 ID |
| CardLevelID | String | 卡级 ID（引用会员体系） |
| Image | String | 该卡级下权益图片（图片随卡级变，存在此表） |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

### 2.4 `Xtd3CardLevelBg`（卡级背景图全局配置）
| 字段 | 类型 | 说明 |
|------|------|------|
| ID | Long | 主键 |
| CardLevelID | String | 卡级 ID（引用会员体系） |
| BackgroundImage | String | 卡级背景图 |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

### 关键关系
- 权益 ↔ 卡级 = 多对多（通过 `Xtd3RightsCardLevel`）。
- 图片随卡级变化（存在关联表，不在权益主表）。
- 分类全局，不挂卡级。
- 卡级列表通过系统接口获取，本功能不维护卡级字典。

### 索引设计
| 集合 | 索引 |
|------|------|
| Xtd3RightsCategory | `MallID + IsDel`、`Status` |
| Xtd3Rights | `MallID + IsDel`、`CategoryID + IsDel`、`Status + IsDel` |
| Xtd3RightsCardLevel | `RightsID + IsDel`、`CardLevelID + IsDel`、`MallID + IsDel` |
| Xtd3CardLevelBg | `CardLevelID + IsDel`、`MallID + IsDel` |

> 各集合详细索引设计文档在实现阶段按 `docs/db/{集合名}.md` 模板补充。

## 三、接口契约（三端共用）

### 3.1 后台接口（mc-custom-mpcontract，供 mp.custom 调用）

| 接口 | 用途 |
|------|------|
| `Xtd3RightsCategory/QueryList` | 分类列表（分页/筛选） |
| `Xtd3RightsCategory/Save` | 新增/编辑分类 |
| `Xtd3RightsCategory/ChangeStatus` | 分类启用/停用 |
| `Xtd3RightsCategory/Delete` | 分类删除 |
| `Xtd3Rights/QueryPage` | 权益分页（筛选：名称/状态/展示期限/卡级/分类） |
| `Xtd3Rights/Save` | 新增/编辑权益（含卡级-图片关联列表；月月领券带会员优惠） |
| `Xtd3Rights/ChangeStatus` | 权益启用/停用 |
| `Xtd3Rights/Get` | 编辑回显（含已配卡级图片） |
| `Xtd3CardLevelBg/Get` | 全局配置回显（卡级→背景图列表） |
| `Xtd3CardLevelBg/Save` | 保存卡级背景图配置 |

后台下拉数据来源（系统接口，非本功能维护）：
- 卡级列表：会员体系系统接口。
- 分类下拉：`Xtd3RightsCategory/QueryList` 全量。
- 会员优惠列表：系统接口。

### 3.2 C 端接口（mc-custom-contract，供 Weapp.Custom 调用）

`Xtd3MemberRights/GetMyRights` —— 单接口一次返回全部：

```
{
  currentCardLevel: { id, name },        // 当前用户卡级（系统取）
  cardLevels: [{ id, name }],            // 可切换的卡级列表（系统取）
  selectedCardLevelBg: "url",            // 当前卡级背景图
  categories: [                          // 分类列表（全局，带 icon，按 sort）
    { id, name, icon, sort,
      rights: [                          // 该分类下、按当前卡级过滤的权益（按 weight 降序）
        {
          id, name, type,                // type: 1海报/2月月领券
          image,                         // 该卡级下的权益图片
          redirectUrl,                   // 调整地址
          weight,
          displayType, startTime, endTime  // 展示期限（C 端展示有效期文案）
        }
      ]
    }
  ]
}
```

**请求参数**：`cardLevelId`（可选，用户切换卡级时传；不传默认当前用户卡级）。

### 3.3 约定
- 成功判断：`res.d.bizCode === 1`，取数 `res.d.data`（mp.custom 标准，禁止 `res.d.data || res.d` fallback）。
- 卡级、会员优惠下拉数据来自系统接口，本功能不维护。
- 权益按 `weight` 降序排（权重影响 C 端排序）。

## 四、后台前端设计（mp.custom）

### 4.1 文件结构
```
src/api/xtd3-rights-api.js                    # API 封装
src/views/custom/xtd/rights/                  # 权益模块
  ├── list.vue                                 # 会员权益列表页（含两个入口）
  ├── edit.vue                                 # 权益新增/编辑页
  ├── category.vue                             # 权益分类维护页
  └── globalConfig.vue                         # 全局配置-卡级背景图
src/router/modules/xtd.js                     # 追加 4 条路由（合并进现有 children）
```

> 命名：后端用 `xtd3`（对应新天地V3）；前端目录沿用现有 `xtd/`（合并现有路由模块），权益子目录叫 `rights`；API 文件 `xtd3-rights-api.js` 与后端契约对齐。

### 4.2 路由追加（合并进 `xtd.js` 的 children）
```js
{ path: "rightsList",         name: "XTD3RightsList",         title: "会员权益" }
{ path: "rightsEdit",         name: "XTD3RightsEdit",         title: "权益编辑", activeMenu: "XTD3RightsList" }
{ path: "rightsCategory",     name: "XTD3RightsCategory",     title: "权益分类", activeMenu: "XTD3RightsList" }
{ path: "rightsGlobalConfig", name: "XTD3RightsGlobalConfig", title: "全局配置", activeMenu: "XTD3RightsList" }
```

### 4.3 页面职责

**`list.vue` — 会员权益列表**
- 筛选区：权益名称、状态、展示期限、卡级、分类（5 个）。
- 按钮区：「权益分类」入口、「全局配置」入口、「新增权益」按钮。
- 表格列：权益名称、分类、类型、状态、展示期限、卡级（多 tag）、权重、操作（编辑/状态切换）。
- 分页。

**`edit.vue` — 权益新增/编辑**（独立页面，非弹窗）
- 表单：权益名称、状态、展示期限（长期/时间段，时间段显示起止时间）、分类（下拉）、类型（海报/月月领券）、权重、调整地址、会员优惠（类型=月月领券时显示且必填，用已有选择优惠组件）。
- 卡级-图片配置区：动态行，每行选一个卡级 + 上传一张图片（多对多，至少一条，图片用已有上传组件）。
- 保存/取消。

**`category.vue` — 权益分类维护**
- 表格：名称、icon（缩略图）、排序、状态、操作（编辑/删除/状态切换）。
- 新增/编辑弹窗：名称、icon 上传、排序、状态。

**`globalConfig.vue` — 全局配置（卡级背景图）**
- 列出系统所有卡级，每个卡级一行：卡级名称 + 背景图上传。
- 一键保存。

### 4.4 技术约定
- 复用光环宠物模块模式（`src/views/custom/gh/pet/`）：`el-table` + `el-pagination` + `el-dialog` + `checkPermission` 指令。
- 样式优先 Tailwind 工具类（项目规范）；仅覆盖 Element UI 内部样式时写 scoped CSS 并注释。
- 图片上传复用已有上传组件（`@/api/upload`）。
- 选择会员优惠复用已有选择优惠组件。
- `mallID` 由 request 拦截器自动注入，无需手动传递。

## 五、C 端小程序设计（Weapp.Custom · 新天地V3）

### 5.1 页面结构（对照 `005__UI__我的权益.json` 设计稿）
```
[顶部 top]        状态栏 + 导航栏（返回 + 标题"会员中心"）
[会员卡卡级区]    横向卡级切换 tab：金卡/白金卡/黑金卡/银卡（无等级状态文案）
[卡级背景图]      整页 hero 背景图（selectedCardLevelBg）— signature element
[分类区]          按分类分组（icon + 名称）→ 该卡级下权益卡片（按 weight 降序）
[底部 menu]       底部 tabbar（首页/我的）
```

设计稿含 4 个卡级整页（金/白金/黑金/银），印证"卡级可切换 + 每卡级独立背景图"。

### 5.2 权益卡片（两种类型，对照设计稿）
- **海报类型**：大图卡片（如"新天地会员 专享生日礼遇"）。展示权益图 + 标题 + 描述 + 按钮（立即领取/了解更多）。
- **月月领券类型**：券样式卡片（如"满100减50""12,000积分"）。展示券图 + 优惠信息 + 按钮（立即领券/立即兑换）+ 有效期（来自展示期限）。

按钮逻辑：有调整地址→跳转；按钮文案前端按类型处理。领券/兑换/升级流程不在本功能范围。

### 5.3 数据流
- 进入页面 → `GetMyRights`（不传 cardLevelId，后端返回当前用户卡级数据）。
- 切换卡级 tab → `GetMyRights({ cardLevelId })`（后端返回该卡级背景图 + 适配权益 + 图片）。

### 5.4 frontend-design 落地要点
- **视觉身份**：卡级背景图是 signature element，把视觉重心花在这一处，其余克制；不堆砌通用渐变 blob。
- **Hero 即主旨**：顶部卡级区用背景图 + 卡级名确立"我的权益"身份感。
- **类型区分**：海报 vs 月月领券用清晰视觉区分（大图 vs 券样式），引导点击预期。
- **排序有意义**：权益按 `weight` 降序，重要权益在前。
- **空状态**：该卡级无权益时给出有方向性的引导提示。

### 5.5 设计稿换算
设计稿基于 390 宽，换算为 rpx：`尺寸 × (750/390)`。

## 六、实施范围与顺序

### 执行边界
- **后端先行**：mc-custom 后端接口全部开发完成后，才继续 mp.custom 与小程序。
- 三端各自走独立的实现计划（writing-plans）。

### mp.custom 实施范围（后端就绪后）
**包含：**
- `src/api/xtd3-rights-api.js` — 9 个后台 API 封装。
- `src/views/custom/xtd/rights/` 下 4 个页面（list/edit/category/globalConfig）。
- `src/router/modules/xtd.js` — 追加 4 条路由。
- 权限点注册（走 permission-management skill，**测试/生产双环境强制注册**）。

**权限点（name / desc）：**
| name | desc |
|------|------|
| `XTD3RightsView` | 会员权益-列表查看 |
| `XTD3RightsManage` | 会员权益-增删改 |
| `XTD3RightsCategoryManage` | 权益分类-增删改 |
| `XTD3RightsGlobalConfigManage` | 全局配置-增删改 |

### mp.custom 内部执行顺序
1. API 封装 + 路由注册。
2. 权益分类页（先跑通 CRUD + 权限）。
3. 会员权益列表页（筛选 + 状态切换 + 两个入口）。
4. 权益编辑页（表单 + 卡级-图片动态区 + 类型联动会员优惠）。
5. 全局配置页（卡级背景图）。
6. 权限点注册 + `v-if="checkPermission(...)"` 接入。

### 风险与假设
- **后端接口未就绪**：前端在后端完成后才启动，避免 mock 联调返工。需后端确认卡级/会员优惠系统接口名。
- **图片上传**：复用已有上传组件（`@/api/upload`）。
- **选择优惠**：复用已有选择优惠组件。
- **权限点**：测试/生产双环境强制注册（permission-management skill）。

## 七、范围边界（明确不做）
- 领券、月度校验、核销逻辑（走调整地址跳转目标页处理）。
- 会员升级流程（"去升级"暂忽略，卡级 tab 不展示等级状态文案）。
- 后端不管理券模板（会员优惠仅记录关联）。
- 不删除权益（仅状态切换）；权益分类可删除。
