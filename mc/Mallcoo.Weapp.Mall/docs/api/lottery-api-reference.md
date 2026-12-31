# lottery(抽奖) 接口调用清单

> 本文档整理 `views/lottery/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名为 `getApp().globalData.domain`。模块主要涵盖福气抽奖活动的列表、详情、参与、我的抽奖记录、奖品领取、虚拟奖品充值信息查询等业务。

## 模块概览
- `list/`：抽奖活动列表页（有接口调用）
- `detail/`：抽奖活动详情页（含参与、奖品信息、中奖人/参与人列表、企微参与限制）（有接口调用）
- `mylottery/`：我的抽奖记录页（抽奖记录、中奖记录、领取/确认收货）（有接口调用）
- `prize/`：奖品详情与领取页（实物奖品填写收货地址并领取）（有接口调用）
- `rechargeInfo/`：虚拟奖品充值信息页（有接口调用）
- `prizedetail/`：奖品详情展示页（无后端接口调用）
- `logistics/`：物流信息页（无后端接口调用，本文件为空壳页面，实际物流跳转 `lipstickmachine/logistics`）
- `components/lottery-countdown/`：倒计时组件（无后端接口调用）

## API 根路径约定
- `getApp().globalData.domain` → 主接口域名
- `api/fun/Lottery/V1/Fortune/*` → 抽奖活动接口（列表/详情/参与/我的记录），各页通过 `APIDomain = domain + 'api/fun'` 或 `'api/fun/'` 拼接
- `api/fun/Lottery/V1/Prize/*` → 奖品信息接口
- `api/fun/Lottery/V1/Record/*` → 中奖记录、参与人、领取、确认收货、充值信息接口
- `api/fun/Lottery/V1/Common/*` → 抽奖通用接口（企微参与限制）
- `api/shopping/UserInfo/*` → 用户地址信息接口（通过 `api.ApiRootUrl_Shopping` 拼接）
- `a/fun/<mid>/lottery/*` → H5 页面路由前缀，用于跳转列表/详情/我的抽奖/奖品/充值信息页

---

## api/fun/Lottery/V1/Fortune/GetList
- **调用文件**：`views/lottery/list/index.js`
- **调用方法**：`getList`
- **所属模块**：抽奖活动列表
- **触发时机**：进入列表页 `onShow` 时调用，上拉加载 `loadMore`、切换 Tab 时复用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `DataType`(number, 数据类型，1 进行中、2 已结束)
  - `PageSize`(number, 每页条数，固定 3)
  - `PageIndex`(number, 页码)
- **关键字段**：`DataList`、`Photo`、`ID`
- **业务用途**：分页获取抽奖活动列表，每条记录格式化封面图（750x750），无数据时区分首屏/非首屏显示「暂无数据」或「以上为全部」并标记 `over` 停止上拉。

---

## api/fun/Lottery/V1/Fortune/GetDetail
- **调用文件**：`views/lottery/detail/index.js`
- **调用方法**：`getDetail`
- **所属模块**：抽奖活动详情
- **触发时机**：进入详情页 `onLoad` 时调用，参与成功后刷新也会复用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `UserID`(string, 用户ID，来自 `common.getUid()`)
  - `FortuneID`(string, 抽奖活动ID，来自页面参数 options.ID)
- **关键字段**：`Bonus`、`Photo`、`PrizeID`、`IsJoin`、`IsOpenJoinThreshold`、`WeixinRelay`
- **业务用途**：获取抽奖活动详情，含用户积分、奖品 ID、是否已参与、是否开启参与门槛、分享配置等，格式化封面图后渲染并联动加载奖品详情、中奖人、参与人列表。

---

## api/fun/Lottery/V1/Fortune/Join
- **调用文件**：`views/lottery/detail/index.js`
- **调用方法**：`joinMethod`（由 `join` → `btnConfirm` 触发）
- **所属模块**：抽奖活动-参与
- **触发时机**：用户点击「参与」按钮并通过企微参与限制校验、确认弹窗后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `UserID`(string, 用户ID)
  - `FortuneID`(string, 抽奖活动ID)
- **关键字段**：`m`（1 成功、320 未登录）
- **业务用途**：提交抽奖参与请求，成功时 toast「参与成功」并刷新详情页；`m == 320` 时跳转登录页；失败时 toast 错误信息并关闭确认弹窗。

---

## api/fun/Lottery/V1/Fortune/User/GetDrawList
- **调用文件**：`views/lottery/mylottery/index.js`
- **调用方法**：`getDrawList`
- **所属模块**：我的抽奖-抽奖记录列表
- **触发时机**：进入我的抽奖页 `onLoad` 时调用，切换 Tab（进行中/已结束）、上拉加载时复用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `DataType`(number, 数据类型，1 进行中、2 已结束)
  - `UserID`(string, 用户ID)
  - `PageSize`(number, 每页条数，固定 5)
  - `PageIndex`(number, 页码)
- **关键字段**：`DataList`、`Photo`、`ID`、`WinRecordId`、`PrizeID`、`PrizeType`、`ExpNo`、`ExpComany`、`CompanyCode`、`RemarkBack`
- **业务用途**：分页获取用户抽奖记录（未中奖或进行中记录），格式化封面图，记录项依据 `PrizeType` 区分实物（跳转 `prize` 页领取）、虚拟（跳转 `winningrecord` 或 `rechargeInfo`）、券（跳转券列表），含物流字段时支持跳转物流页。

---

## api/fun/Lottery/V1/Fortune/User/GetWinList
- **调用文件**：`views/lottery/mylottery/index.js`
- **调用方法**：`getWinList`
- **所属模块**：我的抽奖-中奖记录列表
- **触发时机**：切换至「已中奖」Tab 时调用，上拉加载时复用；从 `prize` 页返回后也会刷新
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `UserID`(string, 用户ID)
  - `PageSize`(number, 每页条数，固定 5)
  - `PageIndex`(number, 页码)
- **关键字段**：`DataList`、`Photo`、`ID`、`WinRecordId`、`PrizeID`、`PrizeType`、`ReceiveStatus`、`ExpNo`、`ExpComany`、`CompanyCode`
- **业务用途**：分页获取用户中奖记录列表，格式化封面图，每条记录依据 `PrizeType` 与 `ReceiveStatus` 分流到领取、确认收货、查看物流等操作。

---

## api/fun/Lottery/V1/Prize/GetPrizeDetail
- **调用文件**：`views/lottery/detail/index.js`、`views/lottery/prize/index.js`
- **调用方法**：`getPrizeDetail`
- **所属模块**：抽奖详情-奖品信息、奖品详情与领取
- **触发时机**：详情页 `getDetail` 成功后调用；奖品页 `onLoad` 时调用
- **请求参数**：
  - `PrizeID`(string, 奖品ID，详情页来自 `activityDetail.PrizeID`，奖品页来自页面参数 options.PrizeID)
- **关键字段**：`Photos`（数组或字符串）、其他奖品字段
- **业务用途**：获取奖品详情，含多张图片（`Photos` 数组或单图字符串，统一格式化为 750x750 或 160x160 原图）。详情页用于展示奖品信息，奖品页用于展示并触发领取流程。

---

## api/fun/Lottery/V1/Record/GetWinUser
- **调用文件**：`views/lottery/detail/index.js`
- **调用方法**：`getWinUser`
- **所属模块**：抽奖详情-中奖人列表
- **触发时机**：详情页 `getDetail` 成功后调用
- **请求参数**：
  - `LotteryID`(string, 抽奖活动ID)
  - `PageSize`(number, 固定 100)
  - `PageIndex`(number, 固定 1)
- **关键字段**：`DataList`、`UserPhoto`
- **业务用途**：获取抽奖活动中奖人列表（最多 100 条），每条记录格式化头像（80x80 原图）后渲染于详情页「中奖人」Tab。

---

## api/fun/Lottery/V1/Record/GetJoinUser
- **调用文件**：`views/lottery/detail/index.js`
- **调用方法**：`getJoinUser`
- **所属模块**：抽奖详情-参与人列表
- **触发时机**：详情页 `getDetail` 成功后调用
- **请求参数**：
  - `LotteryID`(string, 抽奖活动ID)
  - `PageSize`(number, 固定 100)
  - `PageIndex`(number, 固定 1)
- **关键字段**：`DataList`、`UserPhoto`
- **业务用途**：获取抽奖活动参与人列表（最多 100 条），每条记录格式化头像后渲染于详情页「参与人」Tab。

---

## api/fun/Lottery/V1/Common/GetWeComJoinLimit
- **调用文件**：`views/lottery/detail/index.js`
- **调用方法**：`checkJoinLimit`
- **所属模块**：抽奖详情-企微参与限制
- **触发时机**：用户点击「参与」按钮时，在弹确认弹窗之前先 await 调用本接口（仅当 `IsOpenJoinThreshold` 为真时）
- **请求参数**：
  - `mallID`(string, 商场ID)
  - `lotteryID`(string, 抽奖活动ID)
  - `lotteryType`(number, 固定值 1，表示福气抽奖)
- **关键字段**：`IsTriggerPrompt`、`TriggerType`（1/2 弹窗引导添加企微、其他 toast 提示）、`TriggerQrCode`、`Tips`
- **业务用途**：校验用户是否满足企微参与限制（如需先添加企业微信客服才能参与），触发提示时按 `TriggerType` 分支处理：1/2 弹窗确认后唤起企业微信二维码组件（`mcQyCode`），其他类型直接 toast 提示，校验通过才允许进入参与确认弹窗。

---

## api/fun/Lottery/V1/Record/User/Receive
- **调用文件**：`views/lottery/mylottery/index.js`、`views/lottery/prize/index.js`
- **调用方法**：`receive`
- **所属模块**：我的抽奖-领取奖品、奖品页-提交收货信息
- **触发时机**：mylottery 页用户点击非实物奖品「领取」时调用；prize 页用户选择地址后点击「领取」时调用
- **请求参数**：
  - `WinRecordID`(string, 中奖记录ID)
  - `UserID`(string, 用户ID)
  - `Receiver`(string, 收货人，仅 prize 页携带，来自 `userAddressBox.UserName`)
  - `Phone`(string, 联系电话，仅 prize 页携带，来自 `userAddressBox.Mobile`)
  - `Address`(string, 收货地址，仅 prize 页携带，省市区+详细地址拼接)
  - `AddressRemark`(string, 地址备注，仅 prize 页携带，固定空字符串)
- **关键字段**：`m`（1 成功）
- **业务用途**：提交奖品领取请求。mylottery 页对非实物奖品（如券、积分）直接领取，成功后 toast「领取成功」并刷新中奖列表；prize 页对实物奖品提交收货地址，成功后 toast「领取成功」并 `navigateBack` 回上一页（同时通知上一页切到「已中奖」Tab）。

---

## api/fun/Lottery/V1/Record/User/Confirm
- **调用文件**：`views/lottery/mylottery/index.js`
- **调用方法**：`confirmGoods`（由 `confirm` → `btnConfirm` 触发）
- **所属模块**：我的抽奖-确认收货
- **触发时机**：用户在中奖列表点击「确认收货」并在弹窗中确认后调用
- **请求参数**：
  - `WinRecordID`(string, 中奖记录ID，来自 `itemInfo.currentTarget.dataset.item.WinRecordId`)
  - `UserID`(string, 用户ID)
- **关键字段**：`m`（1 成功）
- **业务用途**：对已收货的实物奖品进行确认收货，成功时 toast「收货成功」并刷新中奖列表。

---

## api/fun/Lottery/V1/Record/GetRechargeInfo
- **调用文件**：`views/lottery/rechargeInfo/index.js`
- **调用方法**：`getRechargeInfo`
- **所属模块**：虚拟奖品充值信息
- **触发时机**：进入充值信息页 `onLoad` 时调用
- **请求参数**：
  - `WinRecordID`(string, 中奖记录ID，来自页面参数 options.WinRecordID)
- **关键字段**：返回的 `res.d` 充值信息对象（含充值状态、充值金额、手机号等）
- **业务用途**：查询虚拟奖品（如话费、流量包）的充值信息与进度，渲染于充值信息页供用户查看。

---

## api/shopping/UserInfo/GetByUidAndId
- **调用文件**：`views/lottery/prize/index.js`
- **调用方法**：`getdata`
- **所属模块**：奖品领取-用户地址信息
- **触发时机**：奖品页用户从地址列表 H5 选择地址返回后调用（通过 `addrId` 查询具体地址）
- **请求参数**：
  - `_mid`(string, 商场ID，作为 URL query 参数)
  - `addrId`(string, 地址ID，作为 URL query 参数)
  - 请求 body 为空对象 `{}`
- **关键字段**：`addr`（含 `UserName`、`Mobile`、`Province`、`City`、`District`、`Address`）
- **业务用途**：根据用户在 H5 地址列表选择的 `addrId` 查询对应收货地址详情，回填到 `userAddressBox` 后用于 `Record/User/Receive` 提交。

> 注：本接口通过 `api.ApiRootUrl_Shopping`（即 `domain + 'api/shopping/'`）拼接，参数以 URL query 形式传递，与其他接口的 body 传参方式不同。

---

## api/fun/Lottery/V1/Express/User/GetExp
- **调用文件**：`views/lottery/mylottery/index.js`（已注释）
- **调用方法**：`getExp`
- **所属模块**：我的抽奖-物流查询（已废弃）
- **触发时机**：用户点击「查看物流」时调用（当前代码已注释，改为直接跳转 `lipstickmachine/logistics` 页携参数）
- **请求参数**：
  - `WinRecordID`(string, 中奖记录ID)
  - `UserID`(string, 用户ID)
- **关键字段**：`ExpCompany`、`ExpNo`
- **业务用途**：原本用于在 mylottery 页内联展示物流信息，当前已改为跳转独立物流页（`lipstickmachine/logistics`）通过 `api/shopping/Express/GetExpressList` 查询，本接口保留代码注释作为历史记录。

---

## 辅助文件说明
- **`views/lottery/prizedetail/index.js`**：奖品详情展示页，仅获取系统信息计算窗口高度，无任何业务接口调用。无后端接口调用。
- **`views/lottery/logistics/index.js`**：物流信息页空壳，`data` 中预留 `list`/`orderId`/`returnOrderId` 等字段但 `onLoad`/`onShow` 均无逻辑，实际物流查询由 `lipstickmachine/logistics` 承担。无后端接口调用。
- **`views/lottery/components/lottery-countdown/`**：抽奖倒计时组件，仅做时间计算与展示。无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/fun/Lottery/V1/Fortune/GetList | 抽奖活动列表 | list/index.js |
| 2 | api/fun/Lottery/V1/Fortune/GetDetail | 抽奖活动详情 | detail/index.js |
| 3 | api/fun/Lottery/V1/Fortune/Join | 抽奖活动-参与 | detail/index.js |
| 4 | api/fun/Lottery/V1/Fortune/User/GetDrawList | 我的抽奖-抽奖记录 | mylottery/index.js |
| 5 | api/fun/Lottery/V1/Fortune/User/GetWinList | 我的抽奖-中奖记录 | mylottery/index.js |
| 6 | api/fun/Lottery/V1/Prize/GetPrizeDetail | 抽奖详情/奖品页-奖品信息 | detail/index.js、prize/index.js |
| 7 | api/fun/Lottery/V1/Record/GetWinUser | 抽奖详情-中奖人 | detail/index.js |
| 8 | api/fun/Lottery/V1/Record/GetJoinUser | 抽奖详情-参与人 | detail/index.js |
| 9 | api/fun/Lottery/V1/Common/GetWeComJoinLimit | 抽奖详情-企微参与限制 | detail/index.js |
| 10 | api/fun/Lottery/V1/Record/User/Receive | 我的抽奖/奖品页-领取奖品 | mylottery/index.js、prize/index.js |
| 11 | api/fun/Lottery/V1/Record/User/Confirm | 我的抽奖-确认收货 | mylottery/index.js |
| 12 | api/fun/Lottery/V1/Record/GetRechargeInfo | 虚拟奖品充值信息 | rechargeInfo/index.js |
| 13 | api/shopping/UserInfo/GetByUidAndId | 奖品领取-用户地址 | prize/index.js |
| 14 | api/fun/Lottery/V1/Express/User/GetExp | 我的抽奖-物流查询（已废弃） | mylottery/index.js（注释） |

---

## 关键业务流程串联
### 流程1：抽奖参与完整链路
1. 用户进入抽奖列表页 `list/` → 调用 `Fortune/GetList` 加载活动列表（进行中/已结束 Tab）
2. 用户点击活动进入详情页 `detail/` → 调用 `Fortune/GetDetail` 加载详情
3. 详情页加载成功后联动调用 `Prize/GetPrizeDetail`（奖品信息）、`Record/GetWinUser`（中奖人）、`Record/GetJoinUser`（参与人）
4. 用户点击「参与」→ 若 `IsOpenJoinThreshold` 为真则先 await 调用 `Common/GetWeComJoinLimit` 校验企微限制
5. 校验通过后弹确认弹窗 → 用户确认后调用 `Fortune/Join` 提交参与 → 成功后刷新详情页

### 流程2：中奖奖品领取链路
1. 用户进入我的抽奖页 `mylottery/` → 调用 `Fortune/User/GetDrawList`（抽奖记录 Tab）或 `Fortune/User/GetWinList`（中奖记录 Tab）
2. 非实物奖品（券/积分）：用户点击「领取」→ 调用 `Record/User/Receive` 直接领取 → 成功后刷新中奖列表
3. 实物奖品：用户点击「兑换」→ 跳转 `prize/` 页 → 调用 `Prize/GetPrizeDetail` 加载奖品详情
4. 用户在 `prize/` 页点击「选择地址」→ 跳转 H5 地址列表 → 返回后调用 `api/shopping/UserInfo/GetByUidAndId` 查询选中地址
5. 用户确认领取 → 调用 `Record/User/Receive` 提交收货信息 → 成功后 `navigateBack` 回 mylottery 页并切到中奖 Tab
6. 实物已发货：用户点击「查看物流」→ 跳转 `lipstickmachine/logistics` 调用 `api/shopping/Express/GetExpressList` 查询物流
7. 实物已收货：用户点击「确认收货」→ 弹窗确认后调用 `Record/User/Confirm` 更新收货状态
8. 虚拟奖品充值：用户点击「查看充值状态」→ 跳转 `rechargeInfo/` 调用 `Record/GetRechargeInfo` 查询充值进度
