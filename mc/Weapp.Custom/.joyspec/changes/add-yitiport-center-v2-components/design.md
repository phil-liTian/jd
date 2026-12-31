# 设计：颐堤港个人中心 V2 配置化组件

## Context

颐堤港首页 homeV2 已跑通一套「配置驱动定制组件」架构：组件在 `attached` 自取配置（模块级 Promise 缓存，整页一次请求）、`templateMapping_c.js` + `extra/template/*CCode.wxml` + 页面 `usingComponents`/`<import>` 三处注册、`commonBehavior.gotoPage` 统一跳转、`scrollAnimBehavior` 进场动画、缩写 kebab 类名、色值全硬编码 rpx 样式。本次把同一套架构平移到个人中心。

个人中心当前页面 `views/user/center_c/center` 是写死标签的老页面，**没有** `pageJson` 模板渲染通道，因此 `usedForType=2` 注册的组件无处落地。后台侧个人中心页面已存在（mallID 10232、`PageType=2`、DraftID `15274`），并已挂入首页的「底部logo」「固定菜单」两个页面项。

## Goals / Non-Goals

**Goals**

- 个人中心具备与首页同构的 `pageJson` 渲染通道，运营可在后台拖拽排序与增删模块
- 6 个新组件还原设计稿 10 种状态，卡级主题可切换
- 底部返回顶部与固底菜单零成本复用首页组件
- 老个人中心页面可一键回退

**Non-Goals**

- 不重构老页面 `center_c`，也不迁移其业务逻辑
- 不动首页 `homeV2Config.js` 与既有 14 条首页注册项
- 不做生产环境（mallId 11944）注册与编排，留作独立变更
- 不引入多主题 CSS 变量机制，沿用首页硬编码色值现状

## Design Constants

| 常量 | 值 | 说明 |
|------|-----|------|
| 设计稿宽度 | 750px | 1px = 1rpx |
| 主题色 | `#c49c83` | 暖棕，按钮/描边/展开键 |
| 进度与标签色 | `#a08e7a` | 卡级进度条、级别标签、辅助文字 |
| 页面底色 | `#e7e3de` | 导航栏与页面背景 |
| 角标红 | `#8e1f42` | 数字角标底色 |
| 玻璃卡 | `#ffffff` 15% 填充 + `#ffffff` 描边 + 圆角 30rpx | 功能位/更多服务 |
| 测试 mallId | 10232 | 本次唯一目标环境 |
| 生产 mallId | 11944 | 本次不动 |
| 配置 PAGE_KEY | `bjtgfcenterconfig` | 个人中心专用，独立于首页 `bjtgfhomeconfig` |

## 后台页面编排标识（来自 PageV2/PageDoEdit 实测）

| 字段 | 值 |
|------|-----|
| 接口 | `POST https://mp-t.mallcoo.cn/PageV2/PageDoEdit`（`application/x-www-form-urlencoded`） |
| 页面 ID / DraftID | `15274` |
| `PageType` | `2`（个人中心） |
| `PlatForm` | `11` |
| `PageTemplateStyle` | `9` |
| `PageSettingName` | `北京太古坊-个人中心` |
| `AppID` | `wx4b967a22c172d061` |
| `PageAsse` | `13`（自定义页面项） |
| 复用项·底部logo | `PageAsseID` `1377` |
| 复用项·固定菜单 | `PageAsseID` `1382` |

`PageItemList` 为**有序**数组，每项 `{ PageAsse: 13, PageAsseID, PageAsseName: null }`；`strPageItemList` 为同序的完整页面项对象数组，需带 `Name` / `UsedForType` / `ID` / `MallID` / `_pageItemIndex`。

## Component Architecture

```
custom/颐堤港/
├── config/route.js                      ← 改：用户中心 path → /center_v2/center
├── views/user/
│   ├── center_c/                        ← 不动（回退用）
│   └── center_v2/                       ← 新建
│       ├── center.js                    initPageData(PageType:2, Platform:11, AppId)
│       ├── center.json                  usingComponents 登记 8 个组件
│       ├── center.wxml                  <import> 8 个模板壳 + pageJson 循环
│       └── center.scss
└── extra/
    ├── apis/centerConfig.js             ← 新建：getCenterConfig / CENTER_KEYS / clearCenterConfig
    ├── page/templateMapping_c.js        ← 改：追加 6 条
    ├── template/                        ← 新建 6 个模板壳
    │   └── ydgCenter{Card,Nav,Banner,PointsExpire,Guide,Services}CCode.wxml
    └── components/homeV2/
        ├── mc-center-card/              cc-   会员卡级信息（10 状态）
        ├── mc-center-nav/               cn-   功能导航
        ├── mc-center-banner/            cb-   banner + 品牌视频
        ├── mc-center-points-expire/     cp-   积分清零提醒
        ├── mc-center-guide/             cg-   会员攻略
        ├── mc-center-services/          cs-   更多服务
        ├── mc-footer-logo/              fl-   复用（首页已有）
        └── mc-tab-bar/                  tb-/pu- 复用（首页已有，含业态切换弹层）
```

## 注册四元组对照表

| 组件目录 | `templateMapping` value | 模板壳文件 | 后台 `name` / 映射 `key` | `CENTER_KEYS` |
|---|---|---|---|---|
| `mc-center-card` | `ydgCenterCard` | `ydgCenterCardCCode.wxml` | `北京太古坊-小程序-个人中心-会员卡级信息` | `card` |
| `mc-center-nav` | `ydgCenterNav` | `ydgCenterNavCCode.wxml` | `北京太古坊-小程序-个人中心-功能导航` | `nav` |
| `mc-center-banner` | `ydgCenterBanner` | `ydgCenterBannerCCode.wxml` | `北京太古坊-小程序-个人中心-banner` | `banner` |
| `mc-center-points-expire` | `ydgCenterPointsExpire` | `ydgCenterPointsExpireCCode.wxml` | `北京太古坊-小程序-个人中心-积分清零提醒` | `pointsExpire` |
| `mc-center-guide` | `ydgCenterGuide` | `ydgCenterGuideCCode.wxml` | `北京太古坊-小程序-个人中心-会员攻略` | `guide` |
| `mc-center-services` | `ydgCenterServices` | `ydgCenterServicesCCode.wxml` | `北京太古坊-小程序-个人中心-更多服务` | `services` |

底部logo 与固定菜单沿用首页既有 key（`北京太古坊-小程序-首页-底部logo` / `-固定菜单`），**不新增注册**，仅在页面 `center.json` / `center.wxml` 中登记。

## 卡级主题表（组件内硬编码）

| 卡级 | 卡面主色 | 英文竖排名 | 来源 |
|------|---------|-----------|------|
| 电子会员 | 待核对 | 待核对 | Figma `6022:21766` |
| 银级 | `#a0a0a0` | Silver | Figma `6022:21878` fill |
| 金级 | `#624536` | Gold | Figma `6022:21936` fill |
| 铂金级 | `#a08e7a` | Platinum | Figma `6022:21994` fill |
| 钻石级 | `#1b1b1b` | Diamond | Figma `6022:22052` fill |

卡面为左右分栏结构：左侧主色底 + 十字纹理，右侧为渐变色块承载竖排英文级名。实施阶段需逐级拉取 Figma 节点核对右侧色块渐变与纹理图。

## Decisions

### Decision 1: 新建 `center_v2` 页面而非改造 `center_c`

老 `center.wxml` 166 行重度定制，插入 `pageJson` 循环有破坏现有布局的回归风险。新建页面后 `center_c` 原样留存，回退只需改 `route.js` 一行。

- **理由**：零回归风险 + 与首页 `index_c` 架构完全对齐
- **代价**：老页面暂时成为死代码，待新页稳定后另行清理

### Decision 2: 独立 `PAGE_KEY = bjtgfcenterconfig`

首页 `bjtgfhomeconfig` 一个 key 对应后台一整页配置。个人中心复用同 key 会让两页配置耦合在同一后台页面里，运营易误改。

- **理由**：配置隔离、与首页互不干扰、后台页面语义清晰
- **代价**：多一次网络请求（个人中心单独一次），但页内 6 组件仍共享同一 Promise

### Decision 3: 视频并入 `mc-center-banner`

设计稿中图片 banner 与品牌视频卡是同一轮播区的不同屏，指示点共用。拆成两个组件会导致指示点逻辑重复且无法混排。

- **理由**：与设计稿的轮播语义一致，配置项用类型字段区分即可
- **代价**：组件内多一条渲染分支

### Decision 4: 卡级主题硬编码常量表

首页 homeV2 全系组件色值均硬编码，无 CSS 变量/主题机制。个人中心引入后台可配卡面会使配置项数量翻倍且需先建 `configItems` schema。

- **理由**：与现状一致、改动成本最低、卡级体系本身极少变更
- **代价**：换肤需改代码重新编译

### Decision 5: 会员卡级信息做成单一组件

会员卡、会员号、积分券包行、升级里程面板在设计稿中是一个 `会员信息` group，共享卡级主题与登录态，且展开折叠会同时影响多个子区块。

- **理由**：状态内聚，避免跨组件同步展开态与卡级主题
- **代价**：该组件体量偏大，私有逻辑按项目规范拆到同级 `*.util.js` / `*.config.js`

### Decision 6: 展开折叠为组件内部状态，不持久化

设计稿未定义展开态的记忆行为，默认折叠最符合首屏信息密度。

- **理由**：实现简单、首屏更轻
- **代价**：每次进页需重新展开

## Risks / Trade-offs

| 风险 | 影响 | 缓解 |
|------|------|------|
| `import` 相对路径层数算错 | 构建报 `Component is not found`，且报错指向「组件找不到」极具误导性 | 严格按 design 中层级表写，落盘后跑 `audit` |
| 后台 `name` 与映射 `key` 有一字之差 | `getData.js` 把该页面项置 `null`，组件静默不渲染 | 注册与映射表从同一张对照表抄写，注册后核对返回值 |
| `customComponent` 不可更新（`ID` 硬编码 0） | 重复调用产生同名多条记录，后台编排易选错 | 每组件只注册一次，注册后立即记录返回的 `CustomPageItem ID` |
| `PageDoEdit` 整体覆盖 `PageItemList` | 漏传 1377/1382 会导致底部与固底菜单从页面消失 | 编排请求中显式保留这两项并置于末尾 |
| 卡级字段映射未定 | 卡级主题、保级状态、进度百分比可能取错字段 | 实施阶段先对照 `extra/apis/user.js` 现有接口确认字段，再写映射 |
| 路由切换影响既有入口 | 所有指向个人中心的 H5 链接一并切到新页 | 新页上线前完成 6 组件的本地渲染验证；回退成本一行 |
| `center_v2` 缺少老页面的业务能力 | 如弹窗广告、消息订阅等老页面特性可能缺失 | 实施阶段比对 `center_c` 的非组件化逻辑，必要的平移到新页 |

## Migration Plan

1. 新建 `extra/apis/centerConfig.js` 配置读取层
2. 从 `views/home/index_c/` 与 `Mall/views/user/center/` 对照，新建 `views/user/center_v2/` 四件套（仅渲染通道，暂不含组件）
3. 逐个创建 6 个组件（Figma 取详细节点 → 四件套 → 模板壳 → `templateMapping_c.js` → 页面 `center.json` + `center.wxml`）
4. 页面登记复用的 `mc-footer-logo` 与 `mc-tab-bar`
5. 改 `config/route.js` 用户中心路由指向 `/center_v2/center`
6. 从 Figma 导出图标与背景图，上传 CDN，替换组件内占位地址
7. 经 mp-mcp `customComponent` 注册 6 个组件（`usedForType=2`、`mallId=[10232]`、`env=dev`），记录返回的 `CustomPageItem ID`
8. 调 `PageV2/PageDoEdit` 把 8 项按设计稿顺序写入页面 `15274`
9. 跑 `node bin/wxa.js audit` 与 `npx eslint`（只读校验，exit 0）
10. 告知开发者手工编译（`npm run gulp`），停下等反馈
11. 真机核对 10 种设计状态，再决定生产环境注册

## 实施结果（已落地）

### 后台 CustomPageItem ID（dev / mallId 10232）

| PageAsseID | Name | UsedForType |
|---|---|---|
| 1390 | 北京太古坊-小程序-个人中心-会员卡级信息 | 2 |
| 1391 | 北京太古坊-小程序-个人中心-功能导航 | 2 |
| 1392 | 北京太古坊-小程序-个人中心-banner | 2 |
| 1393 | 北京太古坊-小程序-个人中心-积分清零提醒 | 2 |
| 1394 | 北京太古坊-小程序-个人中心-会员攻略 | 2 |
| 1395 | 北京太古坊-小程序-个人中心-更多服务 | 2 |
| 1377 | 北京太古坊-小程序-首页-底部logo（复用） | 1 |
| 1382 | 北京太古坊-小程序-首页-固定菜单（复用） | 1 |

页面 `15274` 的 `PageItemList` 已按上表顺序保存并发布，已二次读取核实。

### 后台接口实测补充（与原设计的差异）

- `CustomPageItem/DoSaveList` **只支持新增**：传 `CustomPageItem[ID]` 非 0 时返回 `{"success":false,"err":"仅支持新增操作！"}`。
- 成功响应形如 `{"success":true,"err":""}`；`PageDoEdit` 成功响应为 `{"success":true,"err":"","data":15274}`。
- mp-mcp 的 `customComponent` 与 `uploadImage` 工具**内置 cookie 已过期**，且 `customComponent` 在失败时仍返回 `success: true`（真实失败信息藏在 `customPageItemResult` 的 HTML 里）。本次改为直连接口 + 用户提供的 `DEV_T_ACCOUNT_IDENTITY` 会话 cookie。
- 可用自定义页面项清单在 `PageV2/PageEdit/{id}?...&step=2` 页面中以 `<option value="ID">Name</option>` 形式服务端渲染；该控制器未发现删除接口。
- 图片上传走 `https://upload3-t.mallcoo.cn/`（header `ssocookie`），返回 `fullPath` 形如 `https://i1.mallcoo.cn/sp_mall/<guid>.png`（**测试 CDN**）。

### 各组件配置项结构（建后台 configItems 用）

**会员卡级信息**（文案类全部可留空取默认）：`pointsLabel` / `couponLabel` / `pointsDetailText` / `guideText` / `upgradeDetailText` / `collapseText` / `guestTitle` / `guestSub` / `guestBtnText`（文本）；`pointsDetailUrl` / `couponUrl` / `qrUrl` / `editUrl` / `medalUrl` / `guideUrl` / `upgradeDetailUrl`（链接）；`avatarDefault` / `texDianzi` / `texYin` / `texJin` / `texBojin` / `texZuan`（图片）。`qrUrl` 留空时组件冒泡 `qrtap`，由页面唤起基座会员码弹层。

**功能导航**：`list`（数组，空则整体不渲染），每项 `name`（文本）/ `icon`（图片）/ `linkUrl`（链接）/ `badge`（数字，>0 才渲染角标）。缺字段按下标回落设计稿默认值。

**banner**：`interval`（数字，默认 4000）；`bannerList`（数组，空则不渲染），每项 `type`（`image`/`video`，留空按是否配 `video` 自动推断）/ `media`（图片，视频卡用作封面）/ `video`（视频地址）/ `videoTitle`（文本，默认「点击并播放品牌视频」）/ `link`（链接）/ `startTime` / `endTime`（上下架时间）。

**积分清零提醒**：`linkUrl`（链接，默认回落积分明细）/ `plusLinkUrl`（链接，留空同 `linkUrl`）/ `showPlus`（布尔，默认 true）。积分数与过期日期**不走配置**，取自接口 `api/user/Bonus/GetUserExpiredBonus` 的 `res.d.ExpiredBounsTips`（整句文案，正则抽数字与日期）。

**会员攻略**：`title`（文本，默认「会员攻略」）；`list`（数组，空则不渲染），每项 `name` / `icon`（图片）/ `bgImage`（图片，白色半透明线稿）/ `bgColor`（hex 文本）/ `linkUrl`（链接）。四卡默认底色 `#8e1f42` / `#624536` / `#143735` / `#2a70b8`。

**更多服务**：`tipText`（文本，默认「点击查看更多服务」）；`services`（数组），每项 `name`（≤4 字）/ `icon`（图片，74×74 透明、不含圆环）/ `linkUrl`（链接）/ `action`（留空=普通跳转，`logout`=退出账号，未登录时该项不渲染）。展开态为 **5 列**网格（Figma 实测，非 3 列）。

### 卡级主题最终值（组件内硬编码）

| 卡级 | 主色 | 竖排英文名 |
|---|---|---|
| 电子会员 | `#8e1f42` | E-member |
| 银级 | `#a0a0a0` | Silver |
| 金级 | `#624536` | Gold |
| 铂金级 | `#a08e7a` | Platinum |
| 钻石级 | `#1b1b1b` | Diamond |

页面卡级渐变背景另有 5 套色标（见 `mc-center-card/card.config.js`）；钻石级渐变起点 `#676767` 不等于卡面主色，为设计稿实测值。

### 已解决的原 Open Questions

- **卡级字段映射**：升级走 `getMallCardUpConditionStandard()` 的 `GradeConditionList[]`（`ConditionNumberValue` 门槛 / `CurrentValue` 已达成）与 `GradingGradeConditionList[]`、`NextMemberCardName`；保级走 `getNewMallCardPreDeCondition()` 的 `EndTime` / `ConditionValue` / `MallCardConditionValue`。逻辑照搬老页面 `center_c`。
- **展开折叠持久化**：沿用老页面的 `wx.setStorageSync('showGrade')` 同 key 同语义（默认折叠），修正了原 Decision 6「不持久化」的判断。
- **电子会员主题**：已补全（见上表）。
- **环形进度实现**：改用 `<canvas type="2d">`（同层渲染）而非老页面的 `createCanvasContext` + `canvasToTempFilePath`——后者产出 `wxfile://` 临时路径会被 `mc-image` 的域名拼接逻辑破坏，且旧版 canvas 为原生组件会压住环内文字。
- **二维码入口**：组件 `triggerEvent('qrtap')` → 模板壳 `bindqrtap` → 页面 `onCenterCardQrTap` 调基座 `getMallCard({ currentTarget: { dataset: { type: 1 } } })`。**同时修掉一个真 bug**：原兜底跳 `a/user/{mallId}/center`，而该路由已指向 `center_v2` 本页，会自跳。
- **楼层间距**：统一 40rpx（Figma `content` 帧实测：164→204、518→558、960→1000、1440→1480）。

## Open Questions

- **「品牌视频」并入 banner 带来的版式偏移（最需产品确认）**：设计稿里 banner 图（650×212，其下紧跟积分清零胶囊）与品牌视频卡（650×366 + 指示点）是**两个独立楼层**；按「并入 banner 组件」的决策，二者变成同一轮播的不同屏，于是「banner 与视频同时可见」变为「只能轮播切换」，且视频楼层的位置被并到 banner 处。swiper 固定取较大值 366rpx，banner 屏上下各留 77rpx 空白。若要还原设计稿版式，需拆出独立的 `mc-center-video` 组件（约半天）。
- **积分清零提醒的 `+` 按钮归属**：`+` 现与胶囊同属一个组件，故「无待过期积分 / 未登录」时 `+` 会一起消失；但设计稿未登录态里 `+` 是在的。若要求 `+` 恒显，应把它移到 `mc-center-banner`。
- **测试 CDN 地址**：本次资产上传到 `i1-t.mallcoo.cn`（dev）。生产上线需重新上传到 `upload3.mallcoo.cn` 并替换 URL。
- **待清理脏数据**：`CustomPageItem` ID `1389` 名为 `__probe_donotuse__`（接口探测期间误建，未挂载任何页面、映射表中无对应 key 故不会渲染）。该控制器未发现删除接口，需在后台 UI 手动删除。
- **跳转目标待产品确认**：会员攻略 4 张卡（会员礼遇 / 会员权益 / 积分规则 / 条款细则）全部留空；更多服务的「我的预约」「智能客服」留空（智能客服有 AI 客服 `a/ics/{mallId}` 与消费助手 `a/view/assistant2/{mallId}/index` 两个候选）；「无感积分」默认取 `selfintegral` 主页，若应进认证流程需改 `selfintegralidentify`；功能导航 4 项链接全部留空。
- **功能导航角标数据源**：仓库内无匹配计数接口，当前为后台静态 `badge` 数字。建议后端提供聚合计数接口（如 `activityCount` / `benefitCount` / `orderCount` / `exchangeCount`），组件侧补一次登录态守卫的 `setData` 即可（约 10 行）。
- **金额单位**：升级/保级门槛沿用老页面处理（直接千分位 + 显示「元」）。若接口实际返回「分」，金额会放大 100 倍，需真实账号验证。
- **升级环取值**：左环取 `GradeConditionList[0]`；老页面曾取 `slice(0,2)` 画 2 个升级环。若某卡级第 2 项才是「今日消费」口径，左环数据会错，需真实数据核对。
- **生产环境**（`env=prod`、mallId `11944`）注册与编排时机，本次按指令只做 dev/10232。
- **老页面逻辑平移**：`center_c` 的弹窗广告、消息订阅等非组件化逻辑是否需要平移到 `center_v2`（新页已带 `mc-popad` / `mc-floatad` / `subscribeMessageConfig`，但未逐条比对）。
- **玻璃卡顶边凹口**：设计稿中玻璃卡顶边在圆形按钮两侧有反向圆角凹口（Figma 中该卡是 `VECTOR`），纯 wxss 无法实现，已降级为普通圆角卡 + 按钮骑顶。还原需导出可拉伸的卡边框图。
