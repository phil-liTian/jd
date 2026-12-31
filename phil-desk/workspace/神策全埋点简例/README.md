# 神策全埋点 · 金刚图 / 轮播 / 弹窗 / 曝光示例

原生微信小程序，4 个页面，无 npm 依赖，无 Gulp、SCSS 或产物合并步骤。全部业务数据是本地 mock。

## 打开项目

1. 微信开发者工具 → 导入项目，选择当前文件夹。
2. 默认 `touristappid` 用于本地体验；有实际小程序 AppID 时修改 `project.config.json`。
3. 手工点击开发者工具「编译」。无需安装依赖或构建 npm。

真机预览、转发分享及收藏请使用实际 AppID，在微信客户端验证。

## 体验流程

- 首页默认包含 4 个金刚图入口（推荐、新品、优惠、人气），都进入同一张 mock 咖啡杯卡片。
- 首页「精选轮播」每 3 秒自动轮播，也支持左右滑动、点击圆点和点击轮播项：首次进入可视区、自动切换和手动切换都会上报 `$MPExposure`（`change_source` 区分 `viewport` / `autoplay` / `touch` / `programmatic`）；点击圆点和轮播项由全埋点生成 `$MPClick`，点击轮播项进入对应好物卡片。
- 首页「新人礼弹窗」打开自定义遮罩弹窗：入口、领取、关闭和遮罩点击均由全埋点生成 `$MPClick`，通过 `action_result` 区分。
- 首页「曝光专区」只要进入可视区就上报一次 `$MPExposure`，离开可视区后再次进入会重新上报。
- 仅提供收藏 / 取消收藏，只更新页面状态，无业务网络请求。
- 「配置区域」支持修改名称、稳定 ID、展示布局、业务入口、点击采集开关，以及新增和删除区域。配置保存在本机 Storage；`carousel` 和 `popup` 为轮播 / 弹窗示例保留 ID，不能作为自定义区域 ID。
- 「查看事件」显示 SDK 实际生成的事件，支持筛选、JSON 展开和复制。保留本次会话最近 100 条，重启清空。
- 同一入口在不同区域点击，可通过 `$element_id`、`$element_eventname`、`item_position` 区分。

## 全埋点实现

参考当前仓库 `custom/埋点/app.js` 的初始化方案；原文件引用的 SDK 不在对应目录中，因此复用仓库内置的神策 SDK 1.20.5：
`custom/吉宝PAC/aibee_sdk/aibee-vr/utils/sensors/sensorsdata.esm.js`。

`lib/sensorsdata.esm.js` 为直接复制的原 SDK，未修改。启用应用启动/显示/隐藏、页面浏览、页面停留、点击、转发分享和收藏。SDK 在 App 注册前初始化，自动代理 Page/Component 方法。

所有业务点击由 SDK 自动生成 `$MPClick`。业务方法仅调用 `analytics.annotate(event)` 补充 SDK 支持的 `event.event_prop`，没有重复调用 `sensors.track('$MPClick')`。轮播切换和元素曝光不是点击：轮播首次进入可视区及每次切换使用 `analytics.track` 上报 `$MPExposure`；曝光专区同样使用 `analytics.track` 上报 `$MPExposure`；弹窗显隐不额外上报。

| 属性 | 示例 |
| --- | --- |
| $element_id / $element_eventname | kingkong / 发现好物；carousel / 精选轮播；banner_weekend / 周末咖啡计划（轮播曝光）；popup / 新人礼弹窗；exposure_zone / 曝光专区 |
| page_ref_id / page_ref_name | recommend / 推荐好物；banner_weekend / 周末咖啡计划；popup_newcomer / 新人专享礼；exposure_zone / 曝光专区 |
| item_position | 1（区域内从 1 开始） |
| business_type | product / banner / popup / exposure |
| banner_id | banner_weekend（轮播点击与轮播曝光） |
| popup_id | popup_newcomer（弹窗点击） |
| change_source | viewport / autoplay / touch / programmatic（轮播曝光） |
| $element_visible_ratio | 0 ～ 1（$MPExposure 曝光时轮播或曝光专区的可见比例） |
| $element_top / $element_left / $element_width / $element_height | 曝光时元素位置与尺寸（px） |
| product_id | mock_cup_001（收藏按钮） |
| action_result | favorite / unfavorite；banner: open / choose；popup: open / claim / close |
| data_source | mock |

WXML 使用真实绑定事件的元素上的 `id`、`data-type`、`data-name`、`data-content` 提供神策标准元素属性。点击开关通过 SDK 的 `preset_events.collect_element` 过滤对应区域的自动点击。关闭后业务可继续，页面和生命周期事件仍采集。「曝光专区」和轮播使用微信 `IntersectionObserver` 采集 `$MPExposure`；轮播还会在 `bindchange` 中按当前 banner 去重补报，覆盖自动轮播、手动滑动和圆点切换。其他金刚图区域和弹窗显隐当前不包含曝光类事件。

## 轮播与弹窗示例

- 轮播（`pages/home/index`）：使用原生 `swiper`，开启 `autoplay`，每 3 秒自动切换。页面通过 `#banner-stage` 的 `IntersectionObserver` 判断轮播是否在可视区；首次进入可视区、自动轮播切换、手动滑动和点击圆点切换都会对当前 banner 上报 `$MPExposure`，`change_source` 区分 `viewport` / `autoplay` / `touch` / `programmatic`。同一 banner 持续展示时不会重复上报，离开可视区后重新进入会再次上报。轮播不在可视区时发生的自动切换只更新当前项，不产生曝光；重新进入可视区后补报当前 banner。轮播项点击进入好物卡片，圆点点击切换轮播，两者仍由 `$MPClick` 自动采集，`action_result` 分别为 `open` / `choose`。
- 弹窗：使用页面内自定义遮罩弹窗，因为原生 `wx.showModal` 不产生视图点击全埋点。打开入口、领取按钮、关闭按钮和遮罩点击由 `$MPClick` 自动采集，`action_result` 分别为 `open` / `claim` / `close`。弹窗显隐不额外上报曝光事件，领取状态仅保存在页面内存中，无业务网络请求。

## 元素曝光示例

`pages/home/index` 新增固定区域「曝光专区」（`#exposure-zone`），并在该区域前后加入滚动留白，保证首屏看不到该区域，便于体验进入、离开和重新进入可视区；卡片右上角会实时显示本次会话已触发次数。页面在 `onReady` / `onShow` 时创建 `wx.createIntersectionObserver`，通过 `relativeToViewport()` 监听该元素；`intersectionRatio > 0` 且上一次不在可视区时上报一次 `$MPExposure`，离开可视区后重置状态，再次进入会重新上报。页面 `onHide` / `onUnload` 时断开监听，避免后台残留。

`$MPExposure` 包含 `$element_id`、`$element_eventname`、`page_ref_id`、`page_ref_name`、`item_position`、`business_type`，以及 `$element_visible_ratio`、`$element_top`、`$element_left`、`$element_width`、`$element_height`。SDK 1.20.5 未内置小程序元素曝光全埋点，因此使用 `IntersectionObserver` + `analytics.track('$MPExposure', ...)` 显式上报，不修改 SDK。

## SDK 上报

默认通过神策 SDK 原生批量上报，配置在 `config/sensors.js`：

```js
serverUrl: 'https://bmp-m.gxyylp.com/api/track'
```

接收地址使用指定的 `https://bmp-m.gxyylp.com/api/track`，mall_id 与业务 app_id 沿用参考埋点项目配置。SDK 通过 POST 批量发送神策协议数据，应用隐藏时也会尝试发送队列。业务页面和商品仍是 mock 数据，埋点发送使用真实 SDK 传输。

在小程序后台将 `bmp-m.gxyylp.com` 加入 request 合法域名。更换神策项目或接收网关时，修改 serverUrl 及相应关联标识，然后手工重新编译。SDK 保持原样；没有本地预览传输插件，没有发送拦截或占位地址。

「查看事件」只旁观 SDK 的 send 通知，不影响发送。该通知代表数据已交给 SDK，不保证服务端成功接收；请在开发者工具 Network 面板和神策后台确认请求与入库结果。当前尚未在微信开发者工具中验证真实接口接收。

## 页面自动采集排除配置

参考 `custom/埋点/app.js` 的 `autotrack_exclude_page: { pageShow: common.getDetailPages() }`，本示例在 `config/sensors.js` 配置并传入 SDK：

```js
autotrack_exclude_page: {
  pageShow: ['pages/business/index'],
  pageLeave: []
}
```

`pageShow` 排除对应页面的 `$MPViewScreen`，`pageLeave` 排除 `$MPPageLeave`。路径使用完整页面路径，不带开头的 `/`，按精确路径匹配。默认仅排除 mock 好物详情页的自动浏览事件，点击和停留仍采集；其他页面浏览正常采集。改为自动浏览时，应同时移除详情页手动浏览上报，避免重复。好物详情页在 `onShow` 中通过 `sensors.track` 手动上报一次 `$MPViewScreen`，自定义 `page_ref_id: product.id` 和 `page_ref_name: product.name`（当前为 `mock_cup_001` / `随行咖啡杯`）。同时附带 `$url_path`、`$title`；每次页面显示上报一次，自动浏览排除配置避免重复事件。通过 SDK 1.20.5 提供的 `onshow` 回调显式执行排除配置；`autoTrackIsFirst.pageShow` 让 SDK 先更新页面来源，再执行页面手动上报。控制台 `[神策页面采集]` 会显示实际 route、排除列表及是否发送自动浏览，便于检查运行配置。

## 用户身份关联

`config/sensors.js` 的 `userId` 默认是 `1001067769`。SDK 初始化并注册公共属性后调用 `sensors.login(config.userId)`，将匿名身份与该登录用户关联。后续事件使用该用户身份；相同 ID 重复初始化时由 SDK 判断是否需要再次关联。

接入真实登录时，使用稳定的用户唯一 ID 替换 mock ID。配置为空时不调用 login；该操作不会清除 SDK 已持久化的登录身份。真实退出登录应调用 `sensors.logout()`。

## 手工验证

1. 冷启动 → 查看应用和首页页面浏览事件。
2. 点击首页「推荐好物」 → 检查 $MPClick 的 kingkong / recommend / 位置 1。
3. 首页轮播静置 3 秒 → 检查 $MPExposure 的 banner_id / item_position / change_source=autoplay；左右滑动轮播 → 检查 change_source=touch；点击轮播圆点 → 检查 change_source=programmatic；点击轮播圆点 → 检查 $MPClick 的 carousel / 精选轮播 / action_result=choose / banner_id；点击轮播项 → 检查 action_result=open，并进入好物卡片，入口来源显示「精选轮播」；把轮播滚出可视区再滚入 → 检查重新上报 $MPExposure（change_source=viewport）。
4. 滚动首页到「曝光专区」→ 检查 $MPExposure 的 exposure_zone / 曝光专区 / business_type=exposure / $element_visible_ratio；滚出可视区再滚入 → 再次上报；在「查看事件」选择「曝光」筛选。
5. 点击「新人礼弹窗」→ 检查 $MPClick 的 popup / 新人礼弹窗 / action_result=open；点击领取、关闭或遮罩 → 检查 action_result=claim / close 和 popup_id。
6. 点击收藏 → 检查 product_id 和 action_result 为 favorite。
7. 进入好物详情页 → 仅产生一次自定义 $MPViewScreen，page_ref_id 为 mock_cup_001，page_ref_name 为随行咖啡杯；返回首页 → 仍产生详情页停留与首页浏览事件。
8. 修改区域名称、添加自定义区域并保存 → 点击对应入口，检查区域属性。
9. 关闭某区域采集 → 该区域点击不产生 $MPClick，仍能进入业务页。
10. 在真实微信客户端测试右上角收藏与转发分享。
11. 在 Network 面板检查配置接收地址的 POST 请求及响应，并在神策后台检查数据。

项目创建期间仅执行静态检查和 SDK 的 Node mock 运行验证，未自动编译或打开开发者工具。

