# Implementation Plan

> 前置：先清掉 requirements.md「待确认事项」中的 #1 #2 #8 #9 #10，否则配置 schema 与注册无法落地。

## 阶段 0：前置确认与工程准备

- [x] 0.1 确认商场简称与配置 key（`wbc` → 页面 key `hklandhomeconfig`）、商场 ID、mallName
  - **mallId = 10232**（取自 `custom/香港置地V2/config/ext.json` 的 `ext.mallId`），appId `wxc76528472ba48eeb`
  - _Requirements: 待确认 #1 #2_
- [ ] 0.2 在配置后台各配一条真实数据，打印实际 JSON，确认 `media` / `select-shop` 的返回值形态，以及 `list` 是否支持拖拽排序
  - _Requirements: 待确认 #8 #9 #10_
- [x] 0.3 创建 `.env.local`，`MALL=香港置地V2`
- [x] 0.4 创建 `extra/apis/homeConfig.js`，实现 `getHomeConfig`（**componentsconfig 通道**：`pageRender/get` + 模块级 `configPromise` 缓存）
  - 参考 `git show origin/feature/yitiport-home-anim:custom/颐堤港/extra/apis/homeV2Config.js`
  - **不要**改动已有的 `extra/apis/config.js`（那是 `promotion_index` 走的旧 `getConfig` 通道，两套体系不可混用）
  - 不依赖 `isSavePromise`（那是旧通道机制）
- [x] 0.5 创建 `extra/extraUtils/customComponentConfig.js`，`POSITION_MAP` 含 `views/home/index_c/index → home`，`toTimestamp` 从 `activityMode` re-export（勿复制实现）
- [x] 0.6 创建 `extra/extraUtils/activityMode.js`，实现 `isActivityActive` / `getActiveBannerGroup`
  - _Requirements: 1.4, 1.5, 1.6, 2.1_
- [x] 0.7 创建 `extra/page/templateMapping_c.js`（**已直接写全 9 条**，阶段 4.1 转为核对）
- [x] 0.8 创建首页 `views/home/index_c/` 四件套 + `templateList.wxml`，`config/bin.js` 已有 `copy('views/home')`
  - 基线取自 `Mall/views/home/index/`，去掉废弃的 `getLeftMenuData`
  - `index.wxml` 用 `<include src="/utils/page/templates.wxml" />` 带入平台内置模板，无需逐个 import

### 补记：内部路由填充（2026-10-29）

`ROUTES` / `QUICK_ENTRY_DEFS` 的路径从平台路由表 `Mall/utils/route/routeConfig.js` 比对后填入，
**每条都确认过 `.wxml` 文件真实存在**（错路径线上会白屏，不能照着注释猜）：

| 常量 | 路径 | 平台路由表注释 |
|---|---|---|
| `pointDetail` | `/views/user/point/list/index` | 积分查询（另有 `point/details` 是单条详情） |
| `activityList` | `/views/activity/list/index` | 活动列表 |
| `parking` | `/views/park/index/index` | 停车首页 |
| `pointReg` | `/views/user/selfintegral/index` | 自助积分 |
| `pointGift` | `/views/gift/index/index` | 礼品列表 |
| `memberRight` | `/views/user/right/privilege/index/index` | 会员权益2.0 |

仍留 TODO 的，**是因为平台确实没有语义对应的页，不是没查到** —— 不拿平台页硬凑：

- `certification` / `officeIntro` / `apartment` / `map` / `service` → 本项目待开发的定制页
  （设计稿里是「公寓/办公身份认证」「办公商务合作」「服务公寓预约」「地图」四条独立定制流程；
  平台 `/pages/third-map/index` 是第三方寻车插件，和设计稿的地图业务域不是一回事）
- `coupon` 领券中心 → 平台有「券包列表」和「活动优惠分类」两个候选，语义都不完全吻合，待产品确认
- `visitor` / `cleaning` / `access` → 定制页待开发
- `butler` 在线管家 → 待确认供应商
- `centerIcon` 固底中间 logo → 设计稿是 53×53 BOOLEAN_OPERATION，需设计导出位图

固底默认导航的「地图」「服务」两项 `link` 暂为空，`commonBehavior.gotoPage` 有 `if (url)` 守卫，
点击静默不跳、不会报错；且 `TAB_BAR_DEFAULT` 只在后台配置缺失时才生效，线上正常走配置。

---

## 阶段 1：配置写入

> **通道修正（2026-10-29 实施时）**：本阶段原计划走 `customComponentConfig`（`saveConfig` 写 6 个配置组），
> 实际走的是 **componentsconfig 通道** —— 组件定义 + 页面编排分离，与 0.4 的 `pageRender/get` 对齐。
> 配置项不再是「6 个配置组」而是 **9 个组件各自的 `configItems`**，一个组件一个脚本
> （`update` 整体覆盖 configItems，合并写会互相覆盖）。

- [x] 1.1 用 `.joycode/skills/visual-config-admin/scripts/create-component-template.py` 为底，
  在 `custom/香港置地V2/temp/` 下生成 9 个 `init-{slug}-component.py`
- [x] 1.2 按 design.md §4.1–§4.7 写 9 个组件的 `configItems`
  - 纯接口驱动的三个（用户信息 / 快捷功能 / 近期热门）`configItems: []`，但元信息一个不少（§4.7）
  - 固底的活动模式字段与 Banner 同名同义（`activityEnabled` / `startTime` / `endTime`）
  - `assert_depth_ok` 全部通过：最深 3 层（Banner 的 `normalBanner→bannerList→media`）
  - _Requirements: 1.1-1.3, 2.4-2.8, 6.2, 7.2, 8.2, 9.2_
- [x] 1.3 9 个组件全部 `create` 成功，`component_detail` 回读校验顶层 key 与深度
  - componentNo 清单见 `custom/香港置地V2/temp/COMPONENT_NOS.md`
- [x] 1.4 后台人工填一组样例值，供 C 端联调
  - 素材全部从 Figma 登录态主稿 `2602:78063` 裁切导出后上传，短路径清单见
    `custom/香港置地V2/temp/preview/MATERIALS.txt`，values JSON 见 `temp/values/*.json`
  - 6 个有配置项的组件填满；用户信息 / 快捷功能 / 近期热门 **配置项数=0**，无需填值（已回读确认）
  - 值形状以 C 端解析逻辑为准，不是照抄别家页面：
    `media` 是 `{mediaType,url}` 对象，其余图片字段一律**纯短路径字符串**，
    `link` 走 `extractLinkUrl` 只认 `{Url}`
  - 新店推荐的 `shop` 必须是**真实 shopId**（C 端 `filter(image && shopId)` 会整条丢弃），
    沿用商场 10232 在售商户 1011678 / 1011765 / 1011727
  - 设计稿第三张卡（`2602:78139` / `2602:78150`）横滑出屏，Figma 只导得到窄条，卡3 图复用卡1
  - `publish` 成功，版本 18；9 个实例 values 已回读核对
- [x] 1.5 导出 9 张 `previewImg` 组件示例截图（阶段 4.3 注册组件的前置素材，可与阶段 2 并行）
  - 9 个组件定义的 `previewImg` 已全部回读确认非空
  - **整张画板导出，不要逐节点导出** —— 逐节点拿不到模块间距
  - 源：登录态主稿 `2602:78063`（`01 homepage login`，393×3585），`scale: 2` → 786 宽
  - **统一取登录态**，不要混用 pre-signing；注意同名画板有 6 份，别拿错（详见 design.md §4.9）
  - PIL 缩放到 750 宽（比例 750/393 ≈ 1.9084），再按 §4.9 的 Y 区间 × 1.9084 裁剪
  - 裁剪区间已按「到下一模块起始 Y」给出，预览图自带真实间距 —— 见 `.joycode/memory/预览图裁剪方案.md`
  - Banner、固底取**非活动模式**常态效果；背景沿用 `#fbf5ee`
  - 压到 ≤ 300KB，本地存 `custom/香港置地V2/temp/preview/`（不进构建产物）
  - **用 mp-mcp 上传**，`previewImg` 存短路径 `sp_mall/xx/xx/xx/....png`，**不含域名**
  - _Design: §4.9_

## 阶段 2：配置驱动组件（优先级高，可独立验证）

- [x] 2.1 `wbc-home-banner` — Banner 组件
  - 四件套 + 活动模式判定 + `media` 图/视频分支渲染 + `sort` 排序 + 「设为首页」置顶
  - 空列表不渲染不占位；无链接项不响应点击（`gotoPage` 自带 url 判空，无需额外包装）
  - `displayPosition` 两种取值的高度设计稿未标注，按 `full=100vh` / `top=padding-top 177.78%` 实现，已在 design.md §4.1 标注待确认
  - _Requirements: 1.4-1.8_
- [x] 2.2 `wbc-home-tabbar` — 固底组件
  - Tab 列表可配（文案 / 图标 / 跳转 / 排序），按 `sort` 升序；**数量 ≠ 4 时整体回退 `TAB_BAR_DEFAULT`**，不做部分渲染
  - 中间按钮图标三级回退：`activityIcon`（活动态）→ `centerIcon`（常态）→ 代码默认
  - 空 `link` 的 Tab 照常渲染但不绑跳转；`link` 可能为 `null`，取 `.Url` 前判空
  - 选中态仅文案变色（实色 / 50% 透明），**不切换图标**
  - 中间按钮上凸 19px，父容器**不能 `overflow: hidden`**
  - 默认 Tab 清单：西岸此刻 / 地图 / [中间凸起] / 活动 / 服务（design.md §4.9.1）
  - _Requirements: 2.1-2.8_
- [x] 2.3 `wbc-home-new-store` — 新店推荐
  - 横向卡片流 + 容器不足时水平滑动；按 `sort` 升序
  - 标题留空兜底取商户名、副标题留空兜底取商户简介
  - 商户失效卡片 C 端过滤；`所有` 跳商户列表页（`/views/shop/index/index`）
  - 新增 `extra/apis/shop.js` 调 `api/home/shop/get`（`mallIdKey: 'MallID'`，缓存 60s）
  - 失败分级：接口通但商户为空 → 过滤；接口本身失败 → 保留卡片按配置文案渲染，避免一次网络抖动整模块消失
  - _Requirements: 6.1, 6.4, 6.5, 6.7_
- [x] 2.4 `wbc-home-west-bund` — 精彩西岸
  - 读 `cardConfig` 渲染首页卡片流；主/副标题为空则不显示
  - `isExternal` C 端不分支 —— `common.goRoutePage` 按 url 形态自动选 webview / 小程序跳转，该开关在 B 端起提示作用
  - 最多 5 张（`DEFAULTS.maxCardCount`），超出截断防脏数据
  - _Requirements: 7.1, 7.4, 7.5_
- [x] 2.5 精彩西岸列表页 — 新增路由与页面，读 `listConfig` 渲染列表图 + 标题 + 简介
  - `views/westBund/list/` 四件套；`config/bin.js` 加 `copy('views/westBund')`
  - **补了阶段 0.8 的遗漏**：`config/route.js` 原为空数组 —— 它同时负责 h5 路由映射和 app.json pages 注册，
    首页缺 `isHome: true` 则构建产物不以 index_c 为首页，新页面不登记则 navigateTo 必失败
  - _Requirements: 7.6_
- [x] 2.6 `wbc-home-explore` — 探索更多
  - 办公/公寓双入口，跳转目标写死；素材不完整的入口不渲染
  - _Requirements: 8.1-8.4_
- [x] 2.7 `wbc-home-follow` — 关注更多
  - 二维码弹框（原生 `<image show-menu-by-longpress>`，mc-image 不透传该属性）+ 跳转西岸中環汇小程序
  - 二维码未配置则该入口不展示；两入口均不可用则整块不渲染
  - 设计稿文案冲突裁决：公众号「立即关注」/ 小程序「立刻前往」，收口到 `FOLLOW_TEXTS`
  - _Requirements: 9.1-9.4_

## 阶段 3：业务数据驱动组件

- [x] 3.0 创建 `extra/apis/userIdentity.js` — 用户身份服务（3.1 / 3.2 / 3.3 的共同依赖）
  - `isLogin` 取 `common.isLogin()`（同步读 `_token`，已登录即商业身份）；未登录直接短路为 `guest`，不发请求
  - 已登录并行请求 **C-16** `{customV3BaseUrl}/zhongHuan/officeIdentity/getCurrent`（取 `d.data.authenticated`）与 **C-21** `{customV3BaseUrl}/zhongHuan/apartmentResident/getIdentity`（取 `d.data.verified`）
  - 必须显式 `mallIdKey: 'mallId'`（小驼峰，勿套 `customV3Options` 的 `MallID`）；成功判定 `m===1 && d.bizCode===1`
  - 单接口失败只降级自身维度，静默不弹 Toast；对外只暴露 `getUserIdentity()` / `clearUserIdentity()`
  - 与 design §7.2 稿的差异：删掉 options 里的 `noShowError` —— `instance` 不消费该 option，
    真正生效的是第三个位置参数 `notShowError`，留着会误导后人以为改 option 能控制 Toast
  - _Design: §7_

- [x] 3.1 `wbc-home-userinfo` — 会员小卡
  - 登录/未登录双态；时段问候语；长姓名截断；等级圆标（尚/臻/誉/瑞/缙/隽）；二维码；积分
  - 身份认证三态：已认证实色→积分明细 / 未认证置灰→认证页 / 认证完成→文案切换并隐藏入口
  - 认证完成后需调 `clearUserIdentity()` 再刷新，避免拿到旧身份
  - **解开待确认 #5**：等级字段就是平台用户卡的 `CardTitle`（成都光环在用），形如「尚享卡」，
    徽标取首字 + `MEMBER_LEVELS` 配色表；映射未覆盖的档位走默认色照常渲染，不会因为漏配就不显示
  - 新增 `extra/apis/user.js` 本地重声明 `getUserAndMallCard` —— `apis/common.js` 那份把
    `notShowError` 写死为 `false`，失败会弹 Toast，违背首页静默降级原则
  - _Requirements: 3.1-3.8_
- [x] 3.2 `wbc-home-quick-entry` — 快捷功能
  - **解开待确认 #7**：四套入口顺序 requirements §4.2 已写全，design.md 标 TODO 属过度保守，
    已填入 `QUICK_ENTRY` / `QUICK_ENTRY_DEFS`
  - 目标页未落地（`route` 为空）的入口**不渲染**并 `console.warn` —— 渲染出来点了没反应对用户是坏的，
    路径补齐后自动出现；`在线管家` 同此处理（待确认 #6 不再阻塞本任务）
  - 设计稿 13 项中「班车服务 / 设施预约 / 行程规划」不在 requirements 四套清单内，已记入常量注释待确认
  - _Requirements: 4.1-4.6_
- [x] 3.3 `wbc-home-hot-content` — 近期热门
  - TAB 展示逻辑（未登录/仅商业不展示 TAB；无数据的业态 TAB 不展示；仅「所有」有数据则不展示 TAB）
  - 未登录仅展示商业业态数据；二级分类（宠物/艺术）预留不展示
  - 消费字段：标题 / 内容概要 / 背景图；`查看更多` 当前页展开
  - 数据走 `api/content/article/GetList?_type=3`（`mallIdKey: 'mallid'` 全小写），
    新增 `extra/apis/content.js`，图片路径还原沿用平台 `initPageData.js:1296` 的拼法
  - **TAB 必须等数据回来才能定**：展示条件是「有身份 且 该业态有数据」，
    只按身份出 TAB 会出现点进去空白的 TAB
  - 业态一级分类 ID 待后台建好回填（`HOT_CONTENT_CATEGORIES`），为空则跳过该业态不发请求
  - _Requirements: 5.1-5.8_
  - _阻塞：待确认 #3（内容管理内链改造）—— 内链 `url` 字段目前依赖后台改造，外链 `olu` 已可用_

## 阶段 4：注册与接入

- [x] 4.1 `templateMapping_c.js` 补齐 9 条映射，`key` 用 `香港置地-小程序-首页-{组件名}`，`value` 不带 `CCode`
  - _Requirements: 10.1-10.3_
- [x] 4.2 创建 9 个模板文件 `extra/template/wbcXxxCCode.wxml`，`template name` 带 `CCode` 后缀
  - 模板只做「壳」，内部一行自定义组件标签，**不透传 data** ——
    配置统一由组件自己走 `homeConfig.js` 读，9 个组件共享同一次 `pageRender/get` 请求
- [x] 4.3 注册 9 个组件定义（测试环境 mallId=10232）
  - 实际走 `visual-config-admin` 的 `component_create`，不是 `mp-mcp customComponent`（通道修正见阶段 1）
  - `name` 与 `templateMapping_c.js` 的 key 逐字一致：`香港置地-小程序-首页-{组件名}组件`
  - `type: 2` + `supportMallIds: [10232]` —— **定制组件 supportMallIds 留空则搭建页显示「定义缺失」**
  - componentNo 清单见 `custom/香港置地V2/temp/COMPONENT_NOS.md`
  - `previewImg` 9 个已于 1.5 补齐（回读确认非空）
  - _Requirements: 10.2, 10.4_
- [x] 4.4 首页 `index.json` 以绝对路径 `/extra/components/homeV2/{name}/index` 注册 9 个组件；
  `templateList.wxml` import 9 个模板（`index.wxml` 已 include 该文件，无需改平台模板）
  - _Requirements: 10.5_
- [x] 4.6 登录态变化联动（原计划未列，实现时补）
  - 三个身份组件用 **`pageLifetimes.show`** 自行感知页面 show，不改平台 `index_c/index.js`，
    也不需要页面 `selectComponent` 去逐个 `refresh`
  - 新增 `refreshUserIdentity()`：同一 tick 内只清一次缓存，避免三个组件各清一次变成三次请求
- [x] 4.5 后台页面搭建与发布（测试环境 mallId=10232）
  - 建页面壳 `hklandhomeconfig`「香港置地V2首页」
  - 挂 9 个组件实例，`sort` 按设计稿自上而下：
    Banner(0) → 用户信息(1) → 快捷功能(2) → 近期热门(3) → 新店推荐(4) → 精彩西岸(5) → 探索更多(6) → 关注更多(7) → 固底(8)
  - 固底 `sort=8` 只是挂载位，不参与首页模块流式排序（它是页面级固定元素），
    但**必须挂上去** —— `pageRender/get` 只返回已挂载且已发布的组件
  - `publish` 成功，版本 11；`effective` 回读：生效组件数 **9**，层级=商场自有(effectiveScope=1)
  - 配置值已于 1.4 填入样例值并重新发布（版本 18）

## 阶段 5：验证

- [x] 5.0 静态自查（原计划未列，实现时补 —— 真机回归前先把能静态查的查掉）
  - 9 个组件的 `import` 全部可解析（与常量 / apis / extraUtils 的导出名逐一比对）
  - `templateMapping key` ↔ `HOME_KEYS` ↔ 模板文件 ↔ `index.json` 注册 ↔ 模板内组件标签，五处 9/9 对齐
  - **查出真缺陷并修复**：`wbc-home-tabbar` 的 `getHomeConfig()` catch 分支只打日志，
    `leftTabs` / `rightTabs` 仍是初始空数组 → 配置接口挂掉时整条固底导航空白、用户失去全部入口。
    已抽出 `render()` 并在 catch 里回退 `TAB_BAR_DEFAULT`，与「数量≠4 整体回退」同一原则
  - `wbc-home-tabbar` / `wbc-home-userinfo` 没有空态隐藏开关是**预期**：
    固底栏必须常驻，会员小卡未登录态要展示「请登录/注册」

- [x] 5.1 逐组件跑 `node bin/wxa.js audit --path custom/香港置地V2/extra/components/homeV2/{name}`，9/9 exit 0
  - **整目录扫描会漏报组件级规则**：原生 `<image>` 检查只在 `--path` 指向单个组件目录时才触发，
    扫 `custom/香港置地V2` 全目录时报「无违规」，逐组件扫才暴露出来。验收必须逐组件扫
  - 据此修掉 `wbc-home-follow` 的原生 `<image show-menu-by-longpress>` ——
    改用 `mc-image` + `previewList`，点击进微信全屏预览，预览界面自带长按保存/识别二维码，覆盖更全
  - _Requirements: 10.6_
- [ ] 5.2 **（待真机/后台环境：需后台配好活动时间段）** 活动模式四态回归：关闭 / 开启未开始 / 开启进行中 / 开启已过期，验证 Banner 与固底图标联动一致
  - _Requirements: 1.4-1.6, 2.2, 2.3_
- [ ] 5.3 **（待真机/后台环境：需五类身份的测试账号）** 身份组合回归：未登录 / 商业 / 商业+办公 / 商业+公寓 / 商业+办公+公寓，验证快捷功能顺序与近期热门 TAB
  - _Requirements: 4.2, 5.3, 5.4_
- [ ] 5.4 **（待真机/后台环境：需真机 + 可控的断网/脏数据环境）** 降级回归：断网、配置为空、列表项缺素材、商户/文章失效 — 确认静默降级、无 Toast、首页其余部分正常
  - _Requirements: 10.7_
- [ ] 5.5 **（待真机/后台环境：需 iOS / Android 真机）** iOS / Android 真机验证 Banner 视频播放与 swiper 混排
- [ ] 5.6 **（待真机/后台环境：需真机截图与 Figma 逐屏对照）** 对照 Figma `IA and UI` 页面走查视觉还原

---

## 任务依赖

```
阶段0 ──► 阶段1 ──► 阶段2 ─┐
      └──────────► 阶段3 ─┴──► 阶段4 ──► 阶段5
```

- 阶段 2 与阶段 3 可并行
- 阶段 3 的三个组件均有外部阻塞项，排期时留缓冲
- 阶段 4.3 的 MCP 注册必须在 4.1 之后（`name` 取自映射表的 `key`）
