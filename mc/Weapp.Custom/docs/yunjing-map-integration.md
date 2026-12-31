# 香港置地V2 云景地图接入

## 必填配置

1. 根目录 `plugins_config.json` → `yunjingMap.content.provider`：已按提供的信息配置为 `wx0ae3a7a000bbb053`。商场 `config/app_config.json` 已启用 `yunjingMap`。
2. `yunjingMap.content.version` 当前为 `1.2.0`，保留工作区已有版本；供应商指南示例为 `1.1.2`。发布前需在微信开发者工具确认该版本已获准使用并支持指南中的接口。
3. `custom/香港置地V2/extra/config/mapConfig.js`：地图和主题 ID 必须保持字符串，测试与正式采用文档提供的同一组参数。
4. 在目标小程序微信公众平台添加并获准使用插件，按实际能力完善位置接口权限、隐私保护指引及供应商要求的项目授权。

商场 `config/app_config.json` 的插件选择、权限说明、隐私接口列表会在 `bin/a.js` 生成页面清单时合并；两套 Gulp 入口共用这段逻辑。它不改动商场 AppID、MallID，也不依赖仅发布时运行的 package_config 配置。修改插件声明后需重新完整构建。

## 入口与调用协议

宿主入口 H5 路由：`/a/custom/{MallID}/yunjingMap`，映射 `/views/yunjingMap/index/index`。首页默认地图入口已接通；配置中心若已有非空地图链接，需改成这个路由，以免继续打开旧地图。

按本次提供的接入文档，入口接受 `m/t/shareType/startIds/endIds/endName`，先解码和校验，再用 `wx.navigateTo` 打开 `plugin://yunjingMap/map`。省略 m/t 时取 mapConfig 默认值，二者均为必填字符串。中转页保留“地图”头部及返回入口，正文仅在失败时展示实际返回的错误文字，不展示重新加载按钮、加载提示或插图；从插件返回时退出中转页。

- 无 shareType：打开默认地图。
- shareType=2：选中 POI，endIds 必须为 `bd_id,fl_id,poi_id`。
- shareType=1：必须提供 startIds 和 endIds；坐标终点必须提供 endName。
- 坐标是地图平台坐标，不是经纬度。不得用宿主 ShopID、FloorID 替代地图 ID。

按接入指南 2.1 的插件 URL 示例，`startIds/endIds` 在最终 `plugin://` URL 中保留原始逗号，不转换为 `%2C`；`endName` 等文本仍使用 URL 编码。后台 H5 入口可以携带编码后的点位，宿主入口解码并校验后，再生成符合插件示例的 URL。

已提供的实际点位：川东名菜 `973,2130,169599283`；服务台 `973,2130,359382597`。二者使用 `shareType=2` 选中 POI；仅有终点不能按本指南生成 `shareType=1` 路线。地图与主题参数使用指南第 5 节项目参数，不使用第 2 节示例的 m/t。

云景插件保留在 `views/yunjingMap` 分包：注册表 `plugins_config.json` 中 `yunjingMap.root` 指定该分包，构建时插件声明合并进对应分包的 `plugins`。后台入口链接不变，先经宿主入口完成参数校验、点位查询和宿主详情回调注册，再进入插件。该方式用于避免此前插件放入主包导致的容量超限。

## 插件查看详情回到宿主

按新版指南 2.2 接入 `setHostNavigator`。由于插件在分包，首次打开地图前注册一次跳转能力，每次进入更新当前中转页的处理函数；不在 `onLaunch` 提前加载分包插件。

| 插件传入 path | 必填 query | 已注册位置 |
|---|---|---|
| `/views/shop/detail/detail` | `id` | `views/shop` 分包 |
| `/newPackage/apartment/BrandDetail/index` | `apartmentBrandId` | `newPackage` 分包 |
| `/newPackage/office/BuildingDetail/index` | `officeBuildingId` | `newPackage` 分包 |

宿主只接受这三个目标页面及完整的业务 ID，过滤空参数并统一编码 query。供应商《云景地图插件接入指南》第 2.2 节明确：插件先退出并销毁地图页，再回调宿主执行 `wx.navigateTo`。宿主保留中转页并压栈打开详情，详情返回中转页时按原入口参数重新打开插件地图，因此左上角返回可回到地图。中转页本身是页面栈根时也保留同样的返回路径。

按新版指南 2.3 接入现场恢复：`setHostNavigator` 回调入参为 `{ path, query, scene, action }`，`scene` 是插件退出前采集的地图现场快照（室内外视图、楼层区块、结果列表、详情卡、导航起终点）。宿主在中转页实例内存中原样保存 `scene`，不解析其结构、不序列化写 Storage、不指望冷启动后仍有效；用户从详情页返回中转页时，先调用 `plugin.restoreScene(scene)` 交回快照（调用即消费，取用后立即清空），再按原入口参数 `wx.navigateTo` 重新打开插件地图，由插件在 `onLoad` 中通过 `takePendingScene()` 还原现场。`restoreScene` 必须在 `navigateTo` 之前调用；插件版本不支持该接口或交回失败时，记录告警并回退为普通重新打开，不阻断返回地图。用户主动（非详情返回）进入地图时不回放历史快照。

中转页只在参数解析、打开插件、打开宿主详情或返回失败时展示错误文字，优先使用返回的 errMsg/message，缺失时展示兜底错误；保留头部导航，正常进入及返回期间正文为空，避免闪现“正在打开地图”。普通关闭地图后，中转页在 300ms 内等待插件详情回调，没有详情目标则自动返回进入地图前的页面；中转页为栈根时返回首页，不再要求用户再次点击返回。收到详情回调后取消自动返回，保留中转页并打开详情；用户主动返回或中转页卸载后忽略迟到的回调。该等待窗口用于兼容插件先退出再通知宿主的顺序，超过窗口的详情回调仍需供应商提供明确退出事件协议才能可靠区分。无效目标、缺少 ID 或导航失败时提示用户。普通退出、栈根回退、回调先于/晚于 onShow、详情返回重开地图、导航失败和卸载清理已做离线验证；真实插件回调时序仍需真机验证。中转页提示文字使用系统字体，不依赖定制字体包。

## 插件 home 返回首页

按新版指南 2.2，插件顶部 home 按钮退出插件后，通过同一个 `setHostNavigator` 回调传入 `action: 'home'`，此时无需 path，scene 为 null。宿主在详情路径校验前识别此动作，由中转页取消自动返回计时器、清空待恢复快照和详情目标，再调用 `wx.reLaunch({ url: '/views/home/index_c/index' })` 回到宿主首页。该动作不走详情导航，不触发地图现场恢复。重复回调及页面卸载后的迟到回调会被忽略；首页跳转失败时在中转页展示实际错误。

## 商户与服务台位置

店铺详情已改为宿主入口路由。旧服务设施列表和详情不在本次云景接入范围，保留原 H5 地图跳转，不要求补齐云景设施点位映射。店铺导航复用旧版 `api/customv3/GH/GetShopPOID`：请求使用当前环境域名，参数为 `{ MallID: 当前商场ID, ShopId: 当前店铺ID }`，成功时读取 `res.d.data.poi`。返回值必须是 `建筑ID,楼层ID,POI_ID` 字符串，作为插件 `endIds`；默认 `shareType=2` 选中店铺。接口失败或返回格式无效时展示错误，不跳转默认地图。店铺不再依赖本地 points 配置。

商户点位统一请求真实接口，无本地临时数据。插件指南只定义跳转参数，未定义 GH 接口响应；当前解析依据项目既有 `GetShopPOID` 调用，真实后端返回仍需联调核实。

服务台定制页的「查看服务台位置」按后台服务配置 `mapUrl` 跳转。需要选中服务台时，配置宿主入口并带 `shareType=2&endIds=建筑ID%2C楼层ID%2C服务台POI_ID`；真实点位 ID 由云景提供，不使用宿主楼层或设施 ID 替代。

仅有终点时采用 `shareType=2` 选中 POI；现有文档没有定义从当前位置自动开始路线的协议，不能自行伪造 `startIds`。需要直达路线时提供真实起终点参数。旧店铺接口返回的 POI 是否属于当前地图，需在当前商场及环境下联调确认。

办公、公寓经纬度 `wx.openLocation` 入口保持现有用途，未替换成室内地图。

## 权限处理

按当前接入约定，蓝牙和 GPS 权限判断、授权弹窗、异常引导、设置跳转及返回重试均由插件内部实现，宿主不再开发或调用权限处理逻辑。本约定取代原指南第三、四章的宿主权限引导示例。

宿主不注册 `onPermissionChange` 或应用级权限重试，不调用 `probePermission`、`runPermissionAction`、`retryLocationPermission`，也不要求插件导出这些接口。`plugin.js` 仅负责分包插件加载、宿主详情回调注册和现场恢复。

`config/app_config.json` 中的 `scope.userLocation`、`scope.bluetooth` 和 `requiredPrivateInfos` 继续按指南保留，作为宿主配置声明；这与插件内部处理授权交互是两件事。

## 尚需供应商补充的协议

- 只给终点、起点使用当前定位的路线规划方式。
- Figma 中动作与方向授权是否适用当前插件。

## 校验与真机验收

运行 `node docs/tests/yunjing-map-scene.test.cjs`，离线验证 home 回调先于或晚于 onShow 时回到首页、快照清理、重复和卸载后回调、首页跳转失败、三类详情参数编码及快照透传、详情返回时先恢复再导航并清空快照、普通退出及无效详情路径。该测试模拟微信生命周期，不代替真机插件验收。不执行构建、不生成 dist。

源码修改后由开发者手工执行项目完整构建流程（`npm run build`；`npm run gulp` 仅执行 scripts 任务）。检查 dist/app.json 中的分包插件、权限和 requiredPrivateInfos；在 iOS/Android 真机体验版验证默认地图、POI、路线参数、返回、定位拒绝、微信及系统蓝牙拒绝、蓝牙开关关闭、开启后恢复、打开失败反馈，以及插件顶部 home 按钮是否直接回到宿主首页、从插件详情跳宿主详情页再返回后地图现场（列表、详情卡、楼层、导航起终点）是否完整恢复。后台授权和 POI 数据均无法由模拟测试替代。


## 文档参数

基础跳转采用 `m/t`，默认值分别为 `2283928088511389696`、`2290816201829523456`，测试与线上一致。当前文档未要求定位服务 appId 或 ibeaconUUIDs，宿主不传递这些参数。插件版本以 `plugins_config.json` 注册表为准（当前 `1.2.0`，指南示例为 `1.1.2`）；现场恢复依赖 `restoreScene` 接口，代码已做能力检测，不支持时自动回退。provider 与指南一致，使用 `wx0ae3a7a000bbb053`。

宿主已移除临时参数、页面跳转、详情请求及定位采集状态调试日志，保留地图初始化、打开详情等必要错误日志。宿主无法捕获插件页面内部未通过 onLocationError 抛出的地图加载错误；插件自身的日志由插件控制。
shareType/startIds/endIds/endName 已按本次文档实现并校验；店铺通过旧接口查询真实点位，服务台通过后台 mapUrl 配置真实 POI，均需真机验收。

## 信发平台

本次资料仅给出了环境与认证信息，未给出具体接口路径、请求方法、参数及响应结构，暂未接入。认证 secret 不写入小程序源码、配置或日志；若后续接口需要该凭据，应由服务端保存并代为调用。
