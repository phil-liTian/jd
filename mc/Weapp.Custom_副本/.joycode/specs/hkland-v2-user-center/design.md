# 香港置地V2 个人中心 设计方案

## 1. 组件拆分

页面由 **3 个自定义页面项**组成（`usedForType=2` 个人中心），背景图与状态栏不单独成组件（写死在页面壳）。

| # | 组件定义名（key） | 标签 / value | 驱动方式 |
|---|---|---|---|
| 1 | 香港置地-小程序-个人中心-会员信息组件 | `wbc-center-member-info` / `wbcCenterMemberInfo` | **纯接口驱动**（`configItems: []`） |
| 2 | 香港置地-小程序-个人中心-会员服务组件 | `wbc-center-service` / `wbcCenterService` | **配置驱动**（核心，见 §3） |
| 3 | 香港置地-小程序-个人中心-固底组件 | `wbc-center-tabbar` / `wbcCenterTabbar` | 配置驱动（形状同首页固底） |

> 会员信息组件为何无配置项：卡片背景写死、动态背景按卡级固定规则、3 天到期提醒不可配、
> 积分与升级规则在「会员规则」处配置 —— 标注 `2602:122305`/`2602:101917`/`2602:116888` 已明确。

## 2. 数据流

```
页面 views/user/center_c/index
  ├─ getData.js      → gethomepage（pagejson：挂了哪 3 个组件、顺序）
  └─ 各组件 attached
       ├─ centerConfig.js  → pageRender/get?key=hklandcenterconfig（配置值，3 组件共享一次请求）
       └─ userIdentity.js  → getUserIdentity()（身份键，复用首页，模块级缓存共享）
```

- 配置读取层新建 `extra/apis/centerConfig.js`，结构照抄 `homeConfig.js`（模块级 `configPromise` 缓存 + 静默降级）
- 常量新建 `extra/config/centerConstants.js`：`CENTER_PAGE_KEY` / `CENTER_KEYS` / `SERVICE_DEFS` / `SERVICE_VISIBLE`
- `extra/extraUtils/customComponentConfig.js` 的 `POSITION_MAP` 追加
  `'views/user/center_c/index': 'center'`
- 身份服务**零改动**复用：`getUserIdentity().key ∈ {guest,business,office,apartment,office_apartment}`

## 3. 会员服务组件 configItems（可配置核心）

实践深度 2（`services` → 子字段），满足 `assert_depth_ok ≤ 3`。

| 字段 | 类型 | 说明 |
|---|---|---|
| `title` | text | 区块标题，默认「我的会员服务」 |
| `services` | list | 功能入口列表，顺序按 `sort` 升序 |
| `services[].icon` | image | 48×48 图标 |
| `services[].text` | text | 入口文案（Noto Serif SC/14 `#000000`） |
| `services[].link` | link | 跳转地址，取 `link.Url`；**空则该入口不渲染** |
| `services[].visibleTo` | select | `all`（默认）/ `office`（仅办公）/ `apartment`（仅公寓） |
| `services[].sort` | number | 排序，缺省视为 0 |
| `services[].startTime` | date | 上架时间，空=不限 |
| `services[].endTime` | date | 下架时间，空=不限 |

读取侧统一经 `customComponentConfig.js` 已有工具：
`toArray` → `filterByOnlineTime` → `sortBySort` → `extractLinkUrl`，再按 `visibleTo` 与身份键过滤。

**兜底**：配置缺失或过滤后为空时，用 `centerConstants.js` 的 `SERVICE_DEFS` 默认 10 项渲染（文案/可见性照设计稿，`link` 为空的项不渲染）。

## 4. 视觉还原关键值

### 会员信息组件
- 卡片区 356×218 @18,112；用户小卡 353×124（复用首页 `wbc-home-userinfo` 的样式与交互）
- 消费进度 356×66：底槽 `#ffffff@0.16`、填充 `#fbf5ee`、宽度比 165/351
- 进度文案 PingFang SC/14 `#ffffff@0.80`「再消费 {X} 元升级到下一级会员」
- CASE3 未登录：整区降为 353×70，仅登录引导条

### 会员服务组件

#### 结构示意图

```
卡片层（页面 center_c/index.scss 铺底 #fbf5ee）
═══════════════════════════════════════════════════════════
Rectangle 3467875 (393×540, #fbf5ee, 圆角mixed) — 设计稿 19127:53923
┌─────────────────────────────────────────────────────────┐
│                                                         │ 32px 顶部留白
│   Frame 1982662398 (354×388 @20,32) — 组件 19127:53925 │
│   ┌───────────────────────────────────────────────────┐ │
│   │ "我的会员服务"  Noto Serif SC 24px/700 #000      │ │ 36px 标题行
│   │                                                   │ │
│   │  ┌────┐ ┌────┐ ┌────┐ ┌────┐                    │ │ 16px 标题→网格
│   │  │⚪icon│ │⚪icon│ │⚪icon│ │⚪icon│                    │ │
│   │  │ 文字 │ │ 文字 │ │ 文字 │ │ 文字 │                    │ │ 96px 行1
│   │  └────┘ └────┘ └────┘ └────┘                    │ │
│   │          16px 列间距                              │ │ 24px 行间距
│   │  ┌────┐ ┌────┐ ┌────┐ ┌────┐                    │ │
│   │  │⚪icon│ │⚪icon│ │⚪icon│ │⚪icon│                    │ │ 96px 行2
│   │  │ 文字 │ │ 文字 │ │ 文字 │ │ 文字 │                    │ │
│   │  └────┘ └────┘ └────┘ └────┘                    │ │
│   │          24px 行间距                              │ │
│   │  ┌────┐ ┌────┐ ┌────┐ ┌────┐                    │ │
│   │  │⚪icon│ │⚪icon│ │⚪icon│ │⚪icon│                    │ │ 96px 行3
│   │  │ 文字 │ │ 文字 │ │ 文字 │ │ 文字 │                    │ │
│   │  └────┘ └────┘ └────┘ └────┘                    │ │
│   └───────────────────────────────────────────────────┘ │
│                                                         │ 120px 底部留白
└─────────────────────────────────────────────────────────┘

单个入口 (76.5×96px)
═══════════════════════════════════════════════════════════
┌──────────────────┐ 76.5px
│                  │
│    ┌────────┐    │ 48×48 白色圆形背景 (cornerRadius:99, #fff)
│    │  线稿  │    │   内含 36×36 线稿区域 (#000 stroke)
│    └────────┘    │ 16px 上padding + 16px 下padding = 80px 图标区
│                  │
├──────────────────┤
│    我的账户      │ 14px Noto Serif SC, #000, 居中
└──────────────────┘ 16px 文字区
                     96px 总高

图标层级 (Figma INSTANCE 嵌套)
═══════════════════════════════════════════════════════════
Frame (76.5×80, cornerRadius:99, 透明) — 定位容器
└─ INSTANCE (48×48, cornerRadius:99, 透明) — 圆形裁剪层
   └─ INSTANCE (48×48, cornerRadius:0, #fff) — 白色底
      └─ INSTANCE (48×48, cornerRadius:0, #fff)
         ├─ Rectangle (36×36, stroke:#f00) — 红色参考线(不导出)
         └─ Vector/Ellipse (stroke:#000) — 线稿

视觉效果: 48×48 白色圆 + 黑色线稿
CSS 实现: wrap view 设 background:#fff + border-radius:50% + overflow:hidden
```

#### 关键值

- 外层圆角底 `#fbf5ee`，容器 393×540 @0,258（CASE3 为 393×691 @0,110）
- 标题行 354×36，Noto Serif SC/24
- 网格 354×336：4 列 × 3 行，项 76.5×96，列间距 16px，行间距 24px
- 图标 48×48 白色圆形背景 + 透明线稿 PNG（导出 PNG 不含白底，CSS 补圆形背景）
- 文字区 76.5×16，Noto Serif SC/14 #000

### 固底导航
- `Component 107` 353×90 @20,807，`#ffffff` 圆角 999，5 项：左 2 + 中间凸起（60×106 @146,-19）+ 右 2
- 与首页同形状，配置项沿用 `tabs(list)` + `centerIcon` + `centerLink`

## 5. 文件清单

```
custom/香港置地V2/
├─ extra/
│  ├─ apis/centerConfig.js                        ← 新建（照 homeConfig.js）
│  ├─ config/centerConstants.js                   ← 新建
│  ├─ components/centerV2/
│  │  ├─ wbc-center-member-info/index.{js,wxml,scss,json}
│  │  ├─ wbc-center-service/index.{js,wxml,scss,json}
│  │  └─ wbc-center-tabbar/index.{js,wxml,scss,json}
│  ├─ template/wbcCenterMemberInfoCCode.wxml      ← 新建 3 个模板壳
│  ├─ template/wbcCenterServiceCCode.wxml
│  ├─ template/wbcCenterTabbarCCode.wxml
│  ├─ page/templateMapping_c.js                   ← 追加 3 项
│  └─ extraUtils/customComponentConfig.js         ← POSITION_MAP 追加 center
├─ views/user/center_c/
│  ├─ index.{js,wxml,scss,json}                   ← 页面壳
│  └─ templateList.wxml                           ← import 3 个模板
└─ config/{route.js,bin.js}                       ← 登记路由与拷贝视图目录
```

## 6. 不做的事

- 卡级差异化卡片背景（等 Eva）
- 会员权益 6 个卡级页（臻/臻+/誉/瑞/缙/隽，画板 `16034:*`）—— 独立页面，不在本次整页范围
- 会员卡片四态弹层（`2602:119976` 等）—— 属会员卡业务域，另行评估
