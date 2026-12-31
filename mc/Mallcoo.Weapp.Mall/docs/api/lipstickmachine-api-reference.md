# lipstickmachine(口红机/派样机) 接口调用清单

> 本文档整理 `views/lipstickmachine/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名为 `getApp().globalData.domain`。模块涵盖口红机抽奖、派样机领码、京东小魔方/云鼎合作活动、中奖记录与物流追踪等业务。

## 模块概览
- `index/`：口红机活动列表页（我的中奖入口）（有接口调用）
- `winninglist/`：中奖记录列表页（有接口调用）
- `winningrecord/`：虚拟奖品兑换页（手机号充值）（有接口调用）
- `winningresults/`：奖品结果页（无后端接口调用）
- `logistics/`：物流信息页（有接口调用）
- `webview/`：游戏 H5 容器页（无后端接口调用）
- `jdxmf/`：京东小魔方领码页（有接口调用）
- `ydmf/`：云鼎合作领码页（有接口调用）
- `lqxmf/`：领券小魔方活动列表页（有接口调用）
- `pyj/index/`：派样机活动列表页（有接口调用）
- `pyj/detail/`：派样机兑换码详情页（有接口调用）
- `pyj/record/`：派样机领取记录页（有接口调用）
- `components/lottery-countdown/`：倒计时组件（无后端接口调用）
- `components/mc-game-alert/`：游戏弹窗组件（无后端接口调用）
- `components/mc-game-head/`：游戏头部组件（无后端接口调用）

## API 根路径约定
- `getApp().globalData.domain` → 主接口域名
- `api/fun/Lottery/V1/Lipstic/*` → 口红机活动配置与列表接口
- `api/fun/Lottery/V1/Record/*` → 中奖记录相关接口（含收货、领取）
- `api/smartvend/*` → 派样机/京东小魔方/云鼎等智能贩卖合作活动接口
- `api/shopping/Express/*` → 物流公司列表与物流跟踪接口
- `api/user/user/*` → 用户基础信息接口
- `a/lipstickmachine/<mid>/...` → H5 页面路由前缀，用于跳转列表/记录/物流/webview 等页

---

## api/user/user/GetUserAndMallCard
- **调用文件**：`views/lipstickmachine/index/index.js`
- **调用方法**：`getPersonInfo`
- **所属模块**：口红机列表-用户信息
- **触发时机**：进入列表页 `onShow` 时调用（已登录才会发起）
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`Avatar`、`Bonus`
- **业务用途**：获取当前用户信息与会员卡积分（`Bonus` 用于游戏入口判断），头像字段做 CDN 域名拼接与 `sp_mall/` 路径修复后渲染；未登录时直接跳过本接口。

---

## api/fun/Lottery/V1/Lipstic/GetLSConfig
- **调用文件**：`views/lipstickmachine/index/index.js`、`views/lipstickmachine/winninglist/index.js`
- **调用方法**：`getConfig`
- **所属模块**：口红机列表-配置、中奖记录-客服配置
- **触发时机**：列表页 `onReady` 时调用；中奖记录页 `onLoad` 时调用
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`RuleDesc`、`WeixinRelay`（列表页）、`IsTag`、`IsOpenWeComContacts`、`WeComContactsQrCodeID`（中奖记录页）
- **业务用途**：列表页获取活动规则文案与分享配置（`WeixinRelay` 包含分享标题与图片），用于规则弹窗与 `onShareAppMessage`；中奖记录页获取客服配置，决定点击「联系客服」时是唤起企业微信二维码组件还是跳转 H5 反馈页。

---

## api/fun/Lottery/V1/Lipstic/GetList
- **调用文件**：`views/lipstickmachine/index/index.js`
- **调用方法**：`getList`
- **所属模块**：口红机列表
- **触发时机**：`onShow` 时调用，下拉刷新 `onPullDownRefresh`、上拉加载 `onReachBottom`、切换分类/排序时复用
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `PrizeType`(string, 奖品类型筛选，空为全部)
  - `BonusSort`(string, 积分排序，1/2)
  - `CountSort`(string, 参与人数排序，1/2)
  - `PageSize`(number, 每页条数，固定 10)
  - `PageIndex`(number, 页码)
- **关键字段**：`Photo`、`ID`、`IsStart`
- **业务用途**：分页获取口红机活动列表，按 `PageIndex` 决定是替换还是拼接列表，单页不足 10 条时标记 `isAll` 停止上拉；每条记录格式化封面图，用户点击「开始游戏」时跳转 H5 webview 携带活动 ID 与用户积分。

---

## api/fun/Lottery/V1/Record/GetUserWinRecord
- **调用文件**：`views/lipstickmachine/winninglist/index.js`
- **调用方法**：`getList`
- **所属模块**：中奖记录列表
- **触发时机**：进入中奖记录页 `onShow` 时调用，下拉刷新、上拉加载、切换奖品类型筛选时复用
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `UserID`(string, 用户ID，来自 cookie `_uid`)
  - `PrizeType`(string, 奖品类型筛选，空为全部，1 实物 2 虚拟 3 券 4 积分)
  - `LotteryType`(string, 抽奖类型，来自页面参数，可空)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，固定 10)
- **关键字段**：`PrizePhoto`、`WinRecordId`、`PrizeType`、`ReceiveStatus`、`ExpNo`、`ExpComany`、`CompanyCode`、`RemarkBack`、`IsTag`、`IsOpenWeComContacts`、`WeComContactsQrCodeID`
- **业务用途**：分页获取用户中奖记录列表，单页不足 10 条时标记 `isAll`，每条记录格式化奖品图片；依据 `PrizeType` 区分实物（`addAdress` 调起地址选择并领取）、虚拟（跳转 `winningrecord` 填手机号兑换）、券（跳转券列表）；`IsTag`/`IsOpenWeComContacts` 控制客服入口展示。

---

## api/fun/Lottery/V1/Record/User/Confirm
- **调用文件**：`views/lipstickmachine/winninglist/index.js`
- **调用方法**：`sureGoods`（确认收货按钮事件）
- **所属模块**：中奖记录-确认收货
- **触发时机**：用户在中奖记录列表点击某条实物奖品的「确认收货」并在弹窗中确认时调用
- **请求参数**：
  - `WinRecordID`(string, 中奖记录ID)
  - `UserID`(string, 用户ID，来自 cookie `_uid`)
- **关键字段**：`m`（结果码，1 表示成功）
- **业务用途**：对已收货的实物奖品进行确认收货，成功时将对应记录的 `ReceiveStatus` 更新为 4。

---

## api/fun/Lottery/V1/Record/User/Receive
- **调用文件**：`views/lipstickmachine/winninglist/index.js`、`views/lipstickmachine/winningrecord/index.js`
- **调用方法**：`getPrize`（winninglist 页）、`submit`（winningrecord 页）
- **所属模块**：中奖记录-实物领取、虚拟奖品兑换
- **触发时机**：winninglist 页用户点击实物奖品「兑换」并完成地址授权后调用；winningrecord 页用户填写手机号并点击提交时调用
- **请求参数**：
  - `WinRecordID`(string, 中奖记录ID，winninglist 来自 `dataList[index].WinRecordId`，winningrecord 来自 `pageInfo.WinRecordId`)
  - `UserID`(string, 用户ID，来自 cookie `_uid`)
  - `Receiver`(string, 收货人，仅 winninglist 携带，来自 `wx.chooseAddress` 返回的 `userName`)
  - `Phone`(string, 联系电话，winninglist 来自 `address.telNumber`，winningrecord 为用户输入手机号)
  - `Address`(string, 收货地址，winninglist 为省市区+详细地址拼接，winningrecord 固定空字符串)
  - `AddressRemark`(string, 地址备注，winninglist 固定空字符串，winningrecord 固定空字符串)
- **关键字段**：`m`（结果码，1 表示成功）
- **业务用途**：提交实物奖品的收货信息或虚拟奖品的手机号兑换信息。winninglist 页成功时 toast「兑换成功」；winningrecord 页成功时 toast「兑换成功」并按 `options.from` 与 `LotteryType` 跳转回对应中奖记录列表。

---

## api/fun/Lottery/V1/Express/User/GetExp
- **调用文件**：`views/lipstickmachine/winninglist/index.js`（已注释）
- **调用方法**：`checkExp`
- **所属模块**：中奖记录-物流查询（已废弃）
- **触发时机**：用户点击「查看物流」时调用（当前代码已注释，改为直接跳转 `logistics` 页携参数）
- **请求参数**：
  - `WinRecordID`(string, 中奖记录ID)
  - `UserID`(string, 用户ID)
- **关键字段**：`ExpCompany`、`ExpNo`
- **业务用途**：原本用于在中奖记录页内联展示物流信息，当前已改为跳转独立物流页（`logistics/index`）通过 `api/shopping/Express/GetExpressList` 查询，本接口保留代码注释作为历史记录。

---

## api/shopping/Express/GetExpressList
- **调用文件**：`views/lipstickmachine/logistics/index.js`
- **调用方法**：`getDetails`
- **所属模块**：物流信息
- **触发时机**：进入物流页 `onLoad` 时调用
- **请求参数**：
  - `ExpressCompanyCode`(string, 物流公司编码，来自页面参数 `companyCode`)
  - `ExpressNumber`(string, 物流单号，来自页面参数 `num`)
  - `SourceType`(string, 来源类型，来自页面参数 `type`，口红机传 10)
- **关键字段**：`ExpressFollows`、`FollowTime`、`ExpressList`
- **业务用途**：查询物流轨迹，返回 `ExpressFollows` 物流跟踪列表与 `ExpressList` 物流公司信息；每条跟踪记录格式化 `FollowTime` 为「MM-dd HH:mm」展示，取 `ExpressList[0]` 作为物流公司展示对象。

---

## api/smartvend/userBind/getBindInfo
- **调用文件**：`views/lipstickmachine/jdxmf/index.js`、`views/lipstickmachine/ydmf/index.js`、`views/lipstickmachine/pyj/index/index.js`
- **调用方法**：`getBindInfo`
- **所属模块**：合作活动-用户绑定信息
- **触发时机**：进入活动页 `onShow` 时，若存在 `targetMallId` 且已登录则调用
- **请求参数**：
  - `dataSource`(string, 固定值 `'11'`)
  - `mallId`(string, 当前商场ID)
  - `specialId`(string, 特殊活动ID，jdxmf/ydmf 不携带，pyj 来自 `options.specialId`)
  - `targetMallId`(string, 目标商场ID)
- **关键字段**：`data`（用户绑定信息对象）、`msg`
- **业务用途**：跨商场合作活动场景下，查询当前用户在目标商场的绑定信息（含会员卡状态），用于后续 `join` 时判断会员卡状态错误（如 `mallCardStateError`）以限制免费领取活动。返回失败时 toast 提示 `res.d.msg` 并阻止后续参与。

---

## api/smartvend/machine/getByMachineChannelId
- **调用文件**：`views/lipstickmachine/jdxmf/index.js`、`views/lipstickmachine/ydmf/index.js`
- **调用方法**：`getDetails`
- **所属模块**：合作活动-设备详情（按渠道ID）
- **触发时机**：进入活动页 `onShow` 时调用（在 `getBindInfo` 成功或无需绑定时）
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `machineChannelId`(string, 设备渠道ID，来自页面参数)
  - `centralizationRequest`(object, 可选，跨商场场景携带 `isCentralization: true` 与目标商场 `mallId`)
- **关键字段**：`data`（设备详情对象）、`msg`、`lat`/`latitude`、`lon`/`longitude`、`scopeLimit`、`point`、`hasJoined`、`machineId`
- **业务用途**：通过设备渠道ID获取合作活动详情，含设备经纬度、领码范围（`scopeLimit`）、所需积分（`point`）、是否已参与等。失败时 toast 提示并禁用参与按钮。

---

## api/smartvend/machine/getById
- **调用文件**：`views/lipstickmachine/jdxmf/index.js`、`views/lipstickmachine/ydmf/index.js`
- **调用方法**：`getList`
- **所属模块**：合作活动-设备详情（按设备ID）
- **触发时机**：进入活动页 `onShow` 时调用（在 `getDetails` 之外并行调用）
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `machineId`(string, 设备ID，来自页面参数)
  - `centralizationRequest`(object, 可选，跨商场场景携带)
- **关键字段**：`data`（设备详情对象）、`msg`
- **业务用途**：通过设备ID获取合作活动详情，与 `getByMachineChannelId` 返回结构类似，本接口在 jdxmf/ydmf 中与 `getDetails` 同时调用，两者返回数据合并用于参与判断与跳转。

---

## api/smartvend/machine/join
- **调用文件**：`views/lipstickmachine/jdxmf/index.js`、`views/lipstickmachine/ydmf/index.js`、`views/lipstickmachine/lqxmf/index.js`、`views/lipstickmachine/pyj/index/index.js`、`views/lipstickmachine/pyj/detail/index.js`、`views/lipstickmachine/pyj/record/index.js`
- **调用方法**：`joinActivity`
- **所属模块**：合作活动-参与领码
- **触发时机**：用户点击「参与」按钮，通过登录校验、位置授权、距离校验、订阅消息授权等前置条件后调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `activityId`(string, 活动ID，lqxmf/pyj 各页来自 `currentObj.id`，jdxmf/ydmf 不携带)
  - `channelType`(number, 渠道类型，1=领券小魔方/派样机兑换码、2=京东小魔方、3=派样机列表)
  - `machineChannelId`(string, 设备渠道ID，jdxmf/ydmf 携带)
  - `specialId`(string, 特殊活动ID，pyj/index 携带)
  - `userRefId`(string, 用户引用ID，pyj/index 携带，来自 `options.userCode`)
  - `centralizationRequest`(object, 可选，跨商场场景携带 `isCentralization: true` 与目标商场 `mallId`)
- **关键字段**：`bizCode`(1 成功、6000 会员状态异常、403 未开卡)、`data`（京东跳转 state）、`msg`
- **业务用途**：提交合作活动参与请求并扣减积分（若 `point > 0`）。成功（`bizCode == 1`）时 toast「兑换成功」并延迟 1.5 秒跳转对应合作方小程序（京东/云鼎/品牌方）；`bizCode == 6000` 时弹窗引导更新会员资料，`bizCode == 403` 时弹窗引导开卡，其余 `bizCode` 弹窗显示 `msg`。

---

## api/smartvend/activity/getList
- **调用文件**：`views/lipstickmachine/lqxmf/index.js`、`views/lipstickmachine/pyj/index/index.js`
- **调用方法**：`getList`
- **所属模块**：合作活动-活动列表
- **触发时机**：进入活动页 `onShow` 时调用，上拉加载 `onReachBottom`、切换分类时复用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `machineChannelId`(string, 设备渠道ID)
  - `specialId`(string, 特殊活动ID，pyj/index 携带)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，固定 10)
  - `centralizationRequest`(object, 可选，跨商场场景携带)
- **关键字段**：`data`（含 `activityList`、`machineChannel`、`special`、`scopeLimit` 等）、`activityList`、`hasJoined`、`point`、`productType`、`supportExpiration`
- **业务用途**：分页获取派样机/领券小魔方活动列表，单页不足 10 条时标记 `isAll`，每条活动含是否已参与、所需积分、产品类型等字段；pyj/index 中若 `specialId` 存在则将 `data.special` 覆盖 `data.machineChannel` 用于展示。

---

## api/smartvend/machine/userCanJoin
- **调用文件**：`views/lipstickmachine/pyj/index/index.js`
- **调用方法**：`checkJoin`
- **所属模块**：派样机列表-参与资格校验
- **触发时机**：用户点击活动中项时，在调用 `joinEnd` 之前先 await 调用本接口
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `activityId`(string, 活动ID)
  - `centralizationRequest`(object, 可选，跨商场场景携带)
- **关键字段**：`bizCode`(1 可参与)、`data`、`msg`
- **业务用途**：在用户点击参与前校验是否具备参与资格，返回 `bizCode == 1` 时返回 `data` 继续后续流程，否则 toast 提示 `msg` 或「不符合参与条件」并阻止后续跳转。

---

## api/smartvend/code/detail
- **调用文件**：`views/lipstickmachine/pyj/detail/index.js`
- **调用方法**：`getList`（实为获取兑换码详情）
- **所属模块**：派样机兑换码详情
- **触发时机**：进入兑换码详情页 `onShow` 时调用
- **请求参数**：
  - `id`(string, 活动/记录ID，来自页面参数)
  - `type`(string, 类型，来自页面参数，默认 1)
  - `mallId`(string, 商场ID)
  - `ProductType`(string, 产品类型，来自页面参数)
  - `centralizationRequest`(object, 可选，跨商场场景携带)
- **关键字段**：`data`（含 `code`、`codeStatus`、`productType`、`machineChannel`、`brandH5`、`miniAppId`、`miniPath`）、`msg`
- **业务用途**：获取兑换码详情，含码值、码状态（1 未使用）、产品类型（1 为可复制码）、品牌小程序跳转信息等。若码未使用且非可复制类型，则启动 `codeStatus` 轮询实时查询码状态。

---

## api/smartvend/code/codeStatus
- **调用文件**：`views/lipstickmachine/pyj/detail/index.js`
- **调用方法**：`getCodeStatus`
- **所属模块**：派样机兑换码-状态轮询
- **触发时机**：详情页 `getList` 成功且 `codeStatus == 1` 且 `productType != 1` 时启动轮询，每 3 秒一次
- **请求参数**：
  - `code`(string, 兑换码)
- **关键字段**：`data`、`codeStatus`
- **业务用途**：实时查询兑换码使用状态，当 `codeStatus != 1`（已被使用）时关闭弹窗并刷新详情页；否则 3 秒后递归调用继续轮询，页面 `onUnload` 时清除定时器。

---

## api/smartvend/code/getList
- **调用文件**：`views/lipstickmachine/pyj/record/index.js`
- **调用方法**：`getList`
- **所属模块**：派样机领取记录
- **触发时机**：进入领取记录页 `onShow` 时调用，切换状态/产品类型筛选时复用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `machineChannelId`(string, 设备渠道ID，来自页面参数)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，固定 10)
  - `codeStatus`(number, 码状态筛选，来自 `currentStatus`，仅 `productType == 0` 时携带，否则为 null)
  - `ProductType`(number, 产品类型筛选)
  - `centralizationRequest`(object, 可选，跨商场场景携带)
- **关键字段**：`data`（含 `activityList`、`machineChannel`、`machine`）
- **业务用途**：分页获取派样机领取记录列表，按码状态（未使用/已使用等）与产品类型筛选，列表项可与 `pyj/index` 类似的参与流程联动（`joinActivity` 调用 `machine/join`）。

---

## 辅助文件说明
- **`views/lipstickmachine/winningresults/index.js`**：奖品结果页，仅展示静态标题与导航栏，无业务接口调用，所有数据来自页面参数。无后端接口调用。
- **`views/lipstickmachine/webview/index.js`**：游戏 H5 容器页，依据页面参数拼装 H5 URL（`a/game/<gameName>` 或 `a/game/play.html`）并加载 web-view，处理 `onShareAppMessage` 透传 H5 分享信息。无后端接口调用。
- **`views/lipstickmachine/components/lottery-countdown/`**：抽奖倒计时组件，仅做时间计算与展示。无后端接口调用。
- **`views/lipstickmachine/components/mc-game-alert/`**：游戏通用弹窗组件。无后端接口调用。
- **`views/lipstickmachine/components/mc-game-head/`**：游戏通用头部组件。无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/user/user/GetUserAndMallCard | 口红机列表-用户信息 | index/index.js |
| 2 | api/fun/Lottery/V1/Lipstic/GetLSConfig | 口红机列表/中奖记录-配置 | index/index.js、winninglist/index.js |
| 3 | api/fun/Lottery/V1/Lipstic/GetList | 口红机列表 | index/index.js |
| 4 | api/fun/Lottery/V1/Record/GetUserWinRecord | 中奖记录列表 | winninglist/index.js |
| 5 | api/fun/Lottery/V1/Record/User/Confirm | 中奖记录-确认收货 | winninglist/index.js |
| 6 | api/fun/Lottery/V1/Record/User/Receive | 中奖记录-实物领取/虚拟兑换 | winninglist/index.js、winningrecord/index.js |
| 7 | api/fun/Lottery/V1/Express/User/GetExp | 中奖记录-物流查询（已废弃） | winninglist/index.js（注释） |
| 8 | api/shopping/Express/GetExpressList | 物流信息 | logistics/index.js |
| 9 | api/smartvend/userBind/getBindInfo | 合作活动-用户绑定信息 | jdxmf/index.js、ydmf/index.js、pyj/index/index.js |
| 10 | api/smartvend/machine/getByMachineChannelId | 合作活动-设备详情（按渠道） | jdxmf/index.js、ydmf/index.js |
| 11 | api/smartvend/machine/getById | 合作活动-设备详情（按设备） | jdxmf/index.js、ydmf/index.js |
| 12 | api/smartvend/machine/join | 合作活动-参与领码 | jdxmf/index.js、ydmf/index.js、lqxmf/index.js、pyj/index/index.js、pyj/detail/index.js、pyj/record/index.js |
| 13 | api/smartvend/activity/getList | 合作活动-活动列表 | lqxmf/index.js、pyj/index/index.js |
| 14 | api/smartvend/machine/userCanJoin | 派样机列表-参与校验 | pyj/index/index.js |
| 15 | api/smartvend/code/detail | 派样机兑换码详情 | pyj/detail/index.js |
| 16 | api/smartvend/code/codeStatus | 派样机兑换码状态轮询 | pyj/detail/index.js |
| 17 | api/smartvend/code/getList | 派样机领取记录 | pyj/record/index.js |

---

## 关键业务流程串联
### 流程1：口红机抽奖完整链路
1. 用户进入口红机列表页 `index/` → `onShow` 调用 `GetUserAndMallCard` 获取用户积分，`onReady` 调用 `Lipstic/GetLSConfig` 获取规则与分享配置，调用 `Lipstic/GetList` 加载活动列表
2. 用户点击某活动「开始游戏」→ 跳转 `webview/` 容器加载 H5 抽奖页（携带活动 ID 与用户积分）
3. 抽奖结束后用户点击「我的中奖」→ 跳转 `winninglist/` 调用 `Record/GetUserWinRecord` 加载中奖记录
4. 实物奖品：用户点击「兑换」→ 调起 `wx.chooseAddress` → 调用 `Record/User/Receive` 提交收货信息
5. 实物已发货：用户点击「查看物流」→ 跳转 `logistics/` 调用 `Express/GetExpressList` 加载物流轨迹
6. 实物已收货：用户点击「确认收货」→ 弹窗确认后调用 `Record/User/Confirm` 更新收货状态
7. 虚拟奖品：用户点击「兑换」→ 跳转 `winningrecord/` 填写手机号 → 调用 `Record/User/Receive` 提交兑换

### 流程2：派样机/合作活动领码链路
1. 用户进入派样机列表页 `pyj/index/` → 若跨商场则先调用 `userBind/getBindInfo` 校验绑定 → 调用 `activity/getList` 加载活动列表
2. 用户点击活动中项 → 先 await 调用 `machine/userCanJoin` 校验资格
3. 校验通过后判断位置授权与距离 → 调用 `machine/join` 提交参与（扣减积分或免费）
4. 参与成功后跳转 `pyj/detail/` → 调用 `code/detail` 获取兑换码 → 若码未使用则启动 `code/codeStatus` 轮询
5. 用户从 `pyj/record/` 查看历史领取记录 → 调用 `code/getList` 加载记录列表，可再次走 `machine/join` 流程
6. 京东小魔方/云鼎合作页 `jdxmf/`、`ydmf/` 流程类似，但参与成功后跳转对应合作方小程序（京东/云鼎/品牌方）
