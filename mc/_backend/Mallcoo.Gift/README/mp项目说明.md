# Mallcoo.Gift - mp 项目说明

> **重要：本项目已迁移至新仓库，请前往新仓库进行开发。**
> - HTTP 地址：http://git.mallcoo.cn/H5/mp.gift
> - SSH 地址：ssh://git@git.mallcoo.cn:33890/H5/mp.gift.git

## 项目概述

`mp` 是礼品兑换系统的**管理后台前端**，基于 **Vue 3 + TypeScript + Vite** 构建，作为 Mallcoo（猫酷）MP 平台的微前端子应用运行，挂载路径为 `/a/gift/`。

对应的后端 API 为 `netcoresource` 中的 `Mc.Gift.MP.API.HostWeb`（接口前缀 `/api/gift/`）。

---

## 技术栈

| 类别 | 技术/库 |
|---|---|
| 框架 | Vue 3.2 + TypeScript |
| 构建工具 | Vite 4 |
| UI 组件库 | Element Plus 2.3 |
| 状态管理 | Vuex 4 |
| 路由 | Vue Router 4 |
| HTTP 请求 | Axios 1.4 |
| 样式 | SCSS |
| 图表 | ECharts 5 |
| 日期处理 | Moment.js |
| 工具函数 | Lodash |
| 拖拽排序 | VueDraggable 4 |
| 二维码 | vue-qr |
| 剪贴板 | vue-clipboard3 |
| 富文本编辑器 | mc_editor_v3（猫酷内部） |
| 图片裁剪 | mc_cropper_v3（猫酷内部） |
| MP 菜单 | mp.menu（猫酷内部） |
| MP 系统基础 | mp.sys.vue3（猫酷内部） |
| 代码规范 | ESLint + Prettier + Stylelint |

---

## 环境配置

| 文件 | 环境 | BASE_URL |
|---|---|---|
| `.env.development` | 本地开发 | `''`（通过 Vite proxy 代理到测试环境） |
| `.env.test` | 测试环境 | `https://mp-t.mallcoo.cn` |
| `.env.product` | 生产环境 | `https://mp.mallcoo.cn` |

**本地开发代理配置（vite.config.ts）：**
- `/api/gift/` → `https://mp-t.mallcoo.cn`（礼品后台 API）
- `/api` → `https://mp-t.mallcoo.cn`（公共 API）
- 本地开发服务器：`https://f.mp-t.mallcoo.cn:8080`

---

## 构建命令

| 命令 | 说明 |
|---|---|
| `npm run dev` | 本地开发（HTTPS，端口 8080） |
| `npm run build` | 构建（默认环境） |
| `npm run build:test` | 构建测试包 |
| `npm run build:product` | 构建生产包 |
| `npm run build:simulation` | 构建预发布包 |
| `npm run lint` | ESLint 代码检查并修复 |

---

## 目录结构

```
mp/
├── public/                     # 静态资源（直接输出，不经 Vite 处理）
├── src/
│   ├── api/                    # API 接口层（按业务模块拆分）
│   ├── assets/                 # 静态图片资源
│   ├── components/             # 公共组件
│   ├── layout/                 # 页面布局框架
│   ├── router/                 # 路由配置
│   │   └── modules/gift.ts     # 礼品模块路由
│   ├── store/                  # Vuex 状态管理
│   │   └── modules/            # 模块化 store
│   ├── styles/                 # 全局样式
│   ├── typedec/                # TypeScript 类型声明
│   ├── utils/                  # 工具函数库
│   ├── views/                  # 页面视图（核心业务页面）
│   │   ├── gift/               #   礼品相关页面
│   │   └── redeem/             #   兑换码相关页面
│   ├── App.vue                 # 根组件
│   ├── main.ts                 # 应用入口
│   └── permission.ts           # 路由权限守卫
├── .env.development            # 开发环境变量
├── .env.test                   # 测试环境变量
├── .env.product                # 生产环境变量
├── vite.config.ts              # Vite 构建配置
├── tsconfig.json               # TypeScript 配置
└── package.json                # 项目依赖
```

---

## 路由模块（src/router/modules/gift.ts）

所有路由挂载在 `/a/gift` 根路径下，按功能分组：

| 路由路径 | 路由名称 | 页面组件 | 权限点 |
|---|---|---|---|
| `GiftConfig` | GiftConfig | `views/gift/config/index.vue` | GiftConfig |
| `Gift/List` | GiftList | `views/gift/info/list.vue` | GiftList |
| `Gift/Edit` | GiftEdit | `views/gift/info/edit.vue` | GiftList |
| `GiftOrder/List` | GiftOrderList | `views/gift/order/list.vue` | GiftExchangeRecordList |
| `RefundOrder/List` | RefundOrderList | `views/gift/refundOrder/list.vue` | RefundOrderList |
| `GiftExchange/List` | GiftExchangeList | `views/gift/giftExchange/index.vue` | MpExchangeGiftList |
| `GiftCategory/List` | GiftCategoryList | `views/gift/giftCategory/list.vue` | GiftCateogryList |
| `GiftCategory/Edit` | GiftCategoryEdit | `views/gift/giftCategory/edit.vue` | GiftCateogryEdit |
| `Preferential/Index` | PreferentialIndex | `views/gift/preferential/list.vue` | PreferentialConfig |
| `Preferential/CouponDeduction` | PreferentialCouponDeduction | `views/gift/preferential/couponDeduction.vue` | PreferentialConfig |
| `RedeemCode/List` | RedeemCodeList | `views/redeem/redeemCode/list.vue` | RedeemCodeList |
| `RedeemCode/Edit` | RedeemCodeEdit | `views/redeem/redeemCode/edit.vue` | RedeemCodeEdit |
| `RedeemCode/View` | RedeemCodeView | `views/redeem/redeemCode/view.vue` | RedeemCodeView |
| `RedeemCode/Config` | RedeemCodeConfig | `views/redeem/redeemCode/config.vue` | RedeemCodeConfig |
| `RedeemRecord/List` | RedeemRecordList | `views/redeem/redeemRecord/list.vue` | RedeemRecordList |

---

## 页面视图（src/views）

### Gift 模块

| 文件 | 功能 | 大小 |
|---|---|---|
| `gift/config/index.vue` | 礼品全局配置（兑换规则、汇率、分享内容等） | 16.5KB |
| `gift/info/list.vue` | 礼品列表（筛选、状态切换、库存/积分/金额快编） | 28.6KB |
| `gift/info/edit.vue` | 礼品新增/编辑（最大，完整表单：基础信息、库存、价格、配送、优惠等） | 66.7KB |
| `gift/order/list.vue` | 礼品订单列表（筛选、发货确认、备注、导出） | 37.6KB |
| `gift/refundOrder/list.vue` | 礼品退单列表（审核退款、查看日志） | 24.6KB |
| `gift/giftExchange/index.vue` | 客服台兑礼（客服代用户兑换礼品） | 14.4KB |
| `gift/giftCategory/list.vue` | 礼品分类列表 | 8.8KB |
| `gift/giftCategory/edit.vue` | 礼品分类编辑 | 3.4KB |
| `gift/preferential/list.vue` | 积分换礼优惠配置列表 | 4.9KB |
| `gift/preferential/couponDeduction.vue` | 券抵扣配置 | 6.1KB |

### Redeem 模块

| 文件 | 功能 | 大小 |
|---|---|---|
| `redeem/redeemCode/list.vue` | 兑换码列表 | 11.3KB |
| `redeem/redeemCode/edit.vue` | 新增/编辑兑换码 | 12.3KB |
| `redeem/redeemCode/view.vue` | 查看兑换码详情 | 11.7KB |
| `redeem/redeemCode/config.vue` | 兑换码配置 | 3.7KB |
| `redeem/redeemRecord/list.vue` | 兑换记录列表 | 6.9KB |

---

## API 接口层（src/api）

所有接口均通过 `request_auth` 封装，以 POST 方式调用，接口前缀 `/api/gift/`。

| 文件 | 接口前缀 | 说明 |
|---|---|---|
| `gift.ts` | `/api/gift/Gift/` `/api/gift/GiftConfig/` | 礼品 CRUD、状态变更、配置管理 |
| `order.ts` | `/api/gift/GiftOrder/` | 订单查询、发货确认、备注、导出 |
| `refundOrder.ts` | `/api/gift/RefundOrder/` | 退单查询、退款审核 |
| `category.ts` | `/api/gift/GiftCategory/` | 礼品分类管理 |
| `giftExchange.ts` | `/api/gift/GiftExchange/` | 客服台兑礼 |
| `preferential.ts` | `/api/gift/Preferential/` | 优惠配置 |
| `redeem.ts` | `/api/gift/RedeemCode/` `/api/gift/RedeemRecord/` | 兑换码 + 兑换记录 |
| `expressCompanys.ts` | `/api/gift/ExpressCompany/` | 快递公司列表 |
| `upload.ts` | 上传服务 | 图片上传 |
| `common.ts` | `/api/gift/Common/` | 公共接口 |
| `sysfunction.ts` | `/api/pmsn/` | 系统功能权限 |
| `auth.ts` | `/api/pmsn/` | 菜单、用户信息、权限点获取 |

---

## 公共组件（src/components）

| 组件 | 说明 |
|---|---|
| `Upload/index.vue` | 图片上传组件（支持裁剪、预览） |
| `customUpload/index.vue` | 自定义单图上传 |
| `customBatchUpload/index.vue` | 批量图片上传 |
| `customDatePicker/index.vue` | 自定义日期选择器 |
| `customDateTime/index.vue` | 自定义日期时间选择器 |
| `Pagination/index.vue` | 分页组件 |
| `aigc/index.vue` | AIGC 文案生成（通过 iframe 嵌入 AI 服务，postMessage 通信） |
| `discountCore/index.vue` | 折扣核心组件 |
| `selectCoupon/index.vue` | 选择优惠券组件 |
| `Statistics/Anysic.vue` | 统计分析图表 |
| `Statistics/SumaryItem.vue` | 统计汇总项 |
| `MP/empty.vue` | 空状态占位组件 |
| `MP/loading.vue` | 加载状态组件 |

---

## 状态管理（src/store）

| 模块 | 说明 |
|---|---|
| `user.ts` | 用户信息、Token、菜单、商场信息、权限点管理（核心模块） |
| `app.ts` | 应用全局状态（侧边栏、设备类型） |
| `permission.ts` | 动态路由权限控制 |
| `settings.ts` | 系统设置（环境配置、主题等） |

---

## 工具函数（src/utils）

| 文件 | 说明 |
|---|---|
| `request.ts` | Axios 封装（统一处理响应码、Token 失效跳转登录） |
| `request_auth.ts` | 带鉴权的请求封装 |
| `auth.ts` | Token 读写（基于 js-cookie） |
| `config.ts` | 运行时全局配置（API 地址、登录地址、图片域名等，由基座注入） |
| `permission.ts` | 权限点校验函数 |
| `permission_config.ts` | 成长值相关权限点常量 |
| `img.ts` | 图片处理工具 |
| `chat.ts` / `chattime.ts` | 聊天/时间工具 |
| `common.ts` | 通用工具函数 |
| `index.ts` | 路由扁平化等工具 |
| `directive/input/` | 自定义输入框指令（格式化/校验） |

---

## 权限系统（src/permission.ts）

路由全局守卫流程：
1. 检查 Cookie 中是否存在 Token，无 Token 则重定向到登录页
2. 从 URL Query 中读取 `mallID`、`mgroupID`，设置当前商场上下文
3. 按需拉取菜单（`getMenu`）、商场信息（`getBasic`）、用户信息（`getUserInfo`）、权限点（`getPermission`）
4. 校验目标路由的 `meta.permission` 权限点，无权限则提示并阻止跳转
5. 页面 Title 格式：`{路由标题} - 互动商场管理系统`

---

## 微前端集成

本项目作为**微前端子应用**运行，与基座通过 `window.eventCenterForGift` 事件通信：

| 事件类型 | 说明 |
|---|---|
| `navigate` | 基座下发路由跳转指令 |
| `userPermissionData` | 基座下发用户权限数据 |

构建时通过自定义 Vite 插件处理相对路径，确保静态资源在微前端环境下正确加载。