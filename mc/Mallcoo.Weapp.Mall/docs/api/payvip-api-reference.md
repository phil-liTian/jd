# payvip(付费会员) 接口调用清单

> 本文档整理 `views/payvip/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名为 `getApp().globalData.domain`（页面中保存为 `self.domain`），接口前缀为 `a/vip/API/`。模块涵盖付费会员主页、购买下单、兑换码、权益详情、权益领取记录、支付结果等业务。

## 模块概览
- `index/`：付费会员主页（展示会员卡、权益列表、广告位、跑马灯提示）（有接口调用）
- `home/`：付费会员旧版首页（仅页面初始化，无独立业务接口调用，复用通用 `initPageData`）
- `order/`：购买下单页（选择卡级、价格规格、实名认证、兑换码、提交订单）（有接口调用）
- `payresult/`：支付结果页（展示购买/续费/兑换结果、重新支付入口）（有接口调用）
- `privilegedetail/`：权益详情页（权益列表轮播、单条权益详情、领取进度）（有接口调用）
- `privilegerecordlist/`：权益领取记录列表页（分页加载领取记录）（有接口调用）
- `redeemcode/`：兑换码输入页（校验兑换码有效性）（有接口调用）
- `result/`：通用结果页（无后端接口调用，仅静态展示）

## API 根路径约定
- `self.domain + 'a/vip/API/*'` → 付费会员业务接口前缀，所有 payvip 接口均走此前缀
- `self.domain + 'a/vip/<mid>/*'` → H5 页面路由前缀，用于跳转购买/兑换码/权益详情/权益记录/支付结果等页
- `self.domain + 'a/pay/<mid>/pay/payorder?id=<PayOrderId>'` → 跳转通用支付页（复用 payment 模块）
- `self.domain + 'a/user/<mid>/obc?redirectUrl=...'` → 跳转开卡页（未开卡时引导开卡后回到本页）
- `self.domain + 'a/user/<mid>/center'` → 跳转用户中心
- `self.domain + 'a/coupon/<mid>'` → 跳转券列表
- `master.build` → 页面构造器封装，注入 `domain`、`pageUrl`、`popPay` 等通用能力

---

## a/vip/API/MemberPlus/Get
- **调用文件**：`views/payvip/index/index.js`、`views/payvip/redeemcode/index.js`
- **调用方法**：`getdata`（两处同名）
- **所属模块**：付费会员主页、兑换码页-会员标题
- **触发时机**：index 页进入 `onLoad` 时调用；redeemcode 页进入 `onLoad` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`MemberPlusStatus`、`Avatar`、`Title`、`ExpiryTime`、`TotalCost`、`Icon`、`SlideShowList`、`PageMenuList`、`MemberPlusPrivilegeList`、`DetailUrl`、`MallID`
- **业务用途**：获取付费会员首页完整数据。index 页依据 `MemberPlusStatus`（1 从未/2 生效中/3 已过期/4 已冻结）渲染会员卡状态文案与样式，格式化头像与图标为 CDN 完整地址，拼接用户中心、权益记录、购买、兑换码等跳转链接，格式化广告位（`SlideShowList`）与菜单（`PageMenuList`）图片，渲染权益列表（`MemberPlusPrivilegeList` 含跳转权益详情或第三方页 `ThirdPageUrl`），冻结状态启动跑马灯滚动提示；redeemcode 页仅取 `Title` 作为页面标题。失败时 toast 提示 `res.e`。

---

## a/vip/API/order/confirm
- **调用文件**：`views/payvip/order/index.js`
- **调用方法**：`getdata`
- **所属模块**：购买下单-订单确认信息
- **触发时机**：进入下单页 `onLoad` 时调用，参数 `redeemCode`（来自 `options.redeemCode`）与 `paymemberID`（来自 `options.paymemberID`）存入 data 后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `RedeemCode`(string, 兑换码，无则空字符串)
- **关键字段**：`Title`、`PageBuyPhoto`、`CardLevelList`、`RemainMoney`、`IsCheckIdCard`、`CheckIdCardType`、`BindIDNumber`、`BindRealName`、`RedeemSkuID`、`IsRedeemCode`、`AgreementName`、`AgreementSelected`、`AllowCoupon`、`IsExchangeCompensate`、`ExchangeCardList`、`NowExchangeCardBeforeExpired`、`NowExchangeCardUnderPeriod`、`ExchangeDayBeforeExpired`
- **业务用途**：获取下单页确认信息。无数据时展示「超级会员专享」空态；存在卡级列表时格式化封面图，拼接兑换码输入页与协议页跳转链接，依据 `IsCheckIdCard` 判断是否需要实名认证（`CheckIdCardType == 2` 时回填已绑身份证/姓名并禁用输入），调用 `getAuthCode` 获取图形验证码，依据 `paymemberID` 匹配默认卡级索引并调用 `getPriceSpec` 加载价格规格。失败时按错误码分支：`403` 跳开卡页，`9219`/`9220` toast「此兑换码不存在或已被兑换」，`9204` toast 错误并标记不可购买，其他展示空态。

---

## a/vip/API/VCode/GetVCode
- **调用文件**：`views/payvip/order/index.js`
- **调用方法**：`getAuthCode`
- **所属模块**：购买下单-图形验证码
- **触发时机**：下单页 `getdata` 成功且 `IsCheckIdCard` 为真时调用（实名认证场景）
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`Keyword`、`Image`
- **业务用途**：获取图形验证码图片与关键字，渲染于下单页供用户输入，提交订单时携带 `Keyword` 与用户输入的 `VCode` 一并提交以校验实名认证场景的图形验证码。

---

## a/vip/API/order/GetPriceSpecByCardLevel
- **调用文件**：`views/payvip/order/index.js`
- **调用方法**：`getPriceSpec`
- **所属模块**：购买下单-价格规格
- **触发时机**：下单页 `getdata` 成功后调用一次（默认卡级）；用户切换卡级 `choosecardLevel` 时复用调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `RedeemCode`(string, 兑换码)
  - `SpecifiedSkuID`(string, 规格 SKU ID，来自 `confirmdata.RedeemSkuID`，切换卡级时传 0)
  - `CardLevelID`(string, 卡级 ID)
- **关键字段**：`PriceSpecList`、`PriceSpecList[].ID`、`CashPrice`、`OriginalPrice`、`isUnderEvent`、`EnableTime`、`ExpireTime`、`ValidDate`、`CanBuy`、`BuyErrorMessage`、`isFirstTimeLimit`、`isRenewLimit`、`canExchangeCard`、`isValidSku`、`isSaleCountLimit`、`SaleCountLimit`、`PrivilegeList`、`OperateType`
- **业务用途**：依据卡级获取价格规格列表与权益列表。无规格或空列表时标记 `canBuystatus` 不可购买；存在规格时格式化每条价格（`CashPrice`/`OriginalPrice` 保留两位小数并拆分整数小数部分），格式化起止时间，依据 `ValidDate`（Year/Quarter/Month/Day）计算「年卡/季卡/月卡/日卡」与折合月价描述，格式化权益列表图片与权益详情跳转链接（携带 `cardlevelid`）。完成后调用 `verifyBuyValid` 校验购买资格并 `sumInfoData` 计算订单总计。

---

## a/vip/API/order/submit
- **调用文件**：`views/payvip/order/index.js`
- **调用方法**：`submit`
- **所属模块**：购买下单-提交订单
- **触发时机**：用户在下单页点击「提交」按钮，通过协议勾选、防重复提交、订阅消息授权（msgkey 700）后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Keyword`(string, 图形验证码关键字，来自 `vcodedata.keyword`)
  - `SkuID`(string, 规格 ID，来自选中 `priceSpec.ID`)
  - `EnableTime`(string, 规格生效时间，来自 `priceSpec.submitEnableTime`)
  - `ExpireTime`(string, 规格过期时间，来自 `priceSpec.submitExpireTime`)
  - `RealName`(string, 真实姓名，仅 `IsCheckIdCard` 时携带)
  - `IDNumber`(string, 身份证号，仅 `IsCheckIdCard` 时携带)
  - `VCode`(string, 图形验证码，仅 `IsCheckIdCard` 时携带)
  - `RedeemCode`(string, 兑换码，仅 `IsRedeemCode` 时携带，优先用户输入回退 `confirmdata.RedeemCode`)
  - `BusinessSourceID`(number, 固定值 18)
  - `BusinessSourceData`(string, 固定值 `'VIP'`)
  - `RightsList`(array, 优惠权益列表，来自 `discountModal.getRightsModelList().list`)
  - `msgAuthApplyId`(string, 订阅消息授权 ID，来自 `requestSubscribeMessageByMsgkey(700)`)
- **关键字段**：`OrderNo`、`PayOrderId`
- **业务用途**：提交付费会员订单。成功后分支：兑换码订单或无 `PayOrderId` 或应付金额 `<= 0` 时跳转支付结果页 `a/vip/<mid>/order/payresult?orderNo=<OrderNo>`；否则跳转通用支付页 `a/pay/<mid>/pay/payorder?id=<PayOrderId>`。失败时按错误码分支：`403` 跳开卡页，`9202` 跳通用支付页重新支付，其他 toast 提示 `err.e`。提交期间禁用按钮（`processing`）防重复点击。

---

## a/vip/API/order/CheckRedeemCode
- **调用文件**：`views/payvip/redeemcode/index.js`
- **调用方法**：`submit`
- **所属模块**：兑换码-校验
- **触发时机**：用户在兑换码页输入兑换码后点击「提交」按钮，通过非空校验与防重复提交后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `RedeemCode`(string, 兑换码，来自用户输入 `inputtext`)
- **关键字段**：无（成功即跳转，失败依据 `err.e` 提示）
- **业务用途**：校验兑换码有效性。成功时跳转下单页 `a/vip/<mid>/order/confirm?redeemCode=<inputtext>` 携带兑换码进入购买流程；失败时无 `err` 显示「此兑换码不存在或已被兑换」弹窗，有 `err.e` 显示对应错误文案弹窗，处理期间禁用按钮防重复点击。

---

## a/vip/API/MemberPlus/GetAll
- **调用文件**：`views/payvip/privilegedetail/index.js`
- **调用方法**：`getdata`
- **所属模块**：权益详情-权益列表（全部）
- **触发时机**：进入权益详情页 `onLoad` 时调用（页面参数 `cardlevelid` 为空时走本接口，获取所有权益列表）
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`Title`、`PrivilegeList`、`PrivilegeList[].ID`、`Rank`、`Photo`
- **业务用途**：获取付费会员所有权益列表。返回的 `PrivilegeList` 按 `Rank` 倒序排列，依据页面参数 `id` 或默认取首项作为当前选中权益，格式化每条权益图片为 CDN 完整地址，存入 `privilegeList` 与 `privilegeID` 后调用 `getPrivilegeDetail` 加载单条权益详情。

---

## a/vip/API/MemberPlus/GetByCardLevelID
- **调用文件**：`views/payvip/privilegedetail/index.js`
- **调用方法**：`getdata`
- **所属模块**：权益详情-权益列表（按卡级）
- **触发时机**：进入权益详情页 `onLoad` 时调用（页面参数 `cardlevelid` 非空时走本接口，依据卡级获取对应权益列表）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `CardLevelID`(string, 卡级 ID，来自页面参数 `options.cardlevelid`)
- **关键字段**：`Title`、`PrivilegeList`、`PrivilegeList[].ID`、`Rank`、`Photo`
- **业务用途**：依据卡级获取付费会员权益列表，与 `MemberPlus/GetAll` 字段与渲染逻辑完全一致，仅多传 `CardLevelID` 参数。返回后按 `Rank` 倒序、选中默认权益、格式化图片、调用 `getPrivilegeDetail`。

---

## a/vip/API/MemberPlus/GetPrivilegeDetail
- **调用文件**：`views/payvip/privilegedetail/index.js`
- **调用方法**：`getPrivilegeDetail`
- **所属模块**：权益详情-单条权益详情
- **触发时机**：权益详情页 `getdata` 成功后调用；用户切换 swiper 项 `swiperChange` 或点击权益列表项 `swiperitembtn` 时复用调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PrivilegeID`(string, 权益 ID，来自当前选中项 `privilegeID`)
- **关键字段**：`PrivilegeType`、`MemberPlusStatus`、`Title`、`SubName`、`Content`、`SupportCardList`、`ProgressBarVisible`、`ReceiveCount`、`ProgressBarCount`、`EnableTime`、`BottomMenuVisible`、`BottomMenuUrl`、`BottomMenuName`、`AutoMarketingRules`、`confirmurl`
- **业务用途**：获取单条权益详情。`SupportCardList` 字符串拆分为数组，依据 `MemberPlusStatus`（1 从未/2 生效中/3 已过期/5 其他）与 `PrivilegeType`（5 自动营销类）计算是否显示底部按钮与按钮文案/链接，`ProgressBarVisible` 且状态生效时计算领取进度百分比，`Content` 富文本通过 `formatRichText` 格式化，`EnableTime` 格式化为 `yyyy-MM-dd`，依据状态拼接 `confirmurl`（未生效/已过期跳转下单页，生效中按权益类型跳转营销 URL 或隐藏按钮）。

---

## a/vip/API/MemberPlus/GetPrivilegeRecordList
- **调用文件**：`views/payvip/privilegerecordlist/index.js`
- **调用方法**：`getdata`
- **所属模块**：权益领取记录列表
- **触发时机**：进入领取记录页 `onLoad` 时调用（`first=true` 首次加载），上拉加载 `onReachBottom` 时复用（`first=false`）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PageIndex`(number, 页码，从 1 开始，每次加载成功后自增)
  - `PageSize`(number, 每页条数，固定 15)
- **关键字段**：`m`（1 成功）、`d`（记录数组）
- **业务用途**：分页获取用户权益领取记录。返回 `res.d` 数组按 `PageIndex` 拼接已有列表，单页不足 `PageSize` 或返回空时标记 `loadEnd=false` 停止上拉，首次加载无数据显示空态，非首次显示「以上为全部」底部提示。加载期间防重复（`loading` 标记）。

---

## a/vip/API/order/getpayresult
- **调用文件**：`views/payvip/payresult/result.js`
- **调用方法**：`getdata`
- **所属模块**：支付结果
- **触发时机**：进入支付结果页 `onShow` 时调用（页面参数 `orderNo` 存入 data 后调用）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderNo`(string, 订单号，来自页面参数 `options.orderNo`)
- **关键字段**：`PayOrderID`、`RedirectURL`、`Title`、`PayOrderState`、`BuyCategory`
- **业务用途**：查询付费会员订单支付结果。依据 `PayOrderState`（1 待支付/2 支付中/3 成功/其他失败）与 `BuyCategory`（1 购买/2 续费/3 兑换）渲染结果页状态图标、状态文案、描述文案与按钮文案（去支付/支付中请稍等/查看权益/重新购买）。失败时 `m == 320` 跳登录页，其他 toast 提示 `res.e` 或「网络异常,请重试」。

---

## 辅助文件说明
- **`views/payvip/home/index.js`**：付费会员旧版首页，仅页面初始化（`initPageData.setPage`）与通用 `loadPageData` 调用，无付费会员专属接口调用。无后端接口调用。
- **`views/payvip/result/index.js`**：通用结果页，仅展示静态标题与导航栏，无业务接口调用，所有数据来自页面参数。无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | a/vip/API/MemberPlus/Get | 付费会员主页/兑换码页-会员信息 | index/index.js、redeemcode/index.js |
| 2 | a/vip/API/order/confirm | 购买下单-订单确认 | order/index.js |
| 3 | a/vip/API/VCode/GetVCode | 购买下单-图形验证码 | order/index.js |
| 4 | a/vip/API/order/GetPriceSpecByCardLevel | 购买下单-价格规格 | order/index.js |
| 5 | a/vip/API/order/submit | 购买下单-提交订单 | order/index.js |
| 6 | a/vip/API/order/CheckRedeemCode | 兑换码-校验 | redeemcode/index.js |
| 7 | a/vip/API/MemberPlus/GetAll | 权益详情-权益列表（全部） | privilegedetail/index.js |
| 8 | a/vip/API/MemberPlus/GetByCardLevelID | 权益详情-权益列表（按卡级） | privilegedetail/index.js |
| 9 | a/vip/API/MemberPlus/GetPrivilegeDetail | 权益详情-单条权益详情 | privilegedetail/index.js |
| 10 | a/vip/API/MemberPlus/GetPrivilegeRecordList | 权益领取记录列表 | privilegerecordlist/index.js |
| 11 | a/vip/API/order/getpayresult | 支付结果 | payresult/result.js |

---

## 关键业务流程串联
### 流程1：付费会员购买完整链路
1. 用户进入付费会员主页 `index/` → 调用 `MemberPlus/Get` 加载会员卡状态、广告位、菜单、权益列表
2. 用户点击「立即开通」→ 跳转下单页 `order/` → 调用 `order/confirm` 加载确认信息（含卡级列表、是否需实名、是否兑换码订单）
3. 若需实名认证 → 调用 `VCode/GetVCode` 获取图形验证码；若 `paymemberID` 指定默认卡级 → 调用 `order/GetPriceSpecByCardLevel` 加载价格规格
4. 用户切换卡级 → 复用调用 `order/GetPriceSpecByCardLevel` 重新加载价格规格与权益列表
5. 用户勾选协议并点击「提交」→ 调用订阅消息授权（msgkey 700）→ 调用 `order/submit` 提交订单
6. 提交成功 → 兑换码订单或零元订单跳转 `payresult` 页；否则跳转通用支付页 `a/pay/<mid>/pay/payorder?id=<PayOrderId>`
7. 支付完成跳转 `payresult/` → 调用 `order/getpayresult` 查询支付结果 → 依据 `PayOrderState` 渲染结果页（成功/失败/待支付/支付中）
8. 失败或待支付时用户点击「重新支付」→ 调起 `popPay` 组件重新发起支付

### 流程2：兑换码购买链路
1. 用户从主页点击「兑换码」入口 → 跳转兑换码页 `redeemcode/` → 调用 `MemberPlus/Get` 获取页面标题
2. 用户输入兑换码并提交 → 调用 `order/CheckRedeemCode` 校验有效性
3. 校验成功 → 跳转下单页 `order/confirm?redeemCode=<input>` 携带兑换码进入购买流程
4. 下单页 `order/confirm` 接口检测到 `IsRedeemCode` 为真 → 提交时携带 `RedeemCode` 字段调用 `order/submit`
5. 兑换码订单提交成功后直接跳转 `payresult` 页（无需走通用支付）

### 流程3：权益查看与领取记录链路
1. 用户在主页点击某项权益 → 跳转权益详情页 `privilegedetail/` → 依据是否携带 `cardlevelid` 调用 `MemberPlus/GetAll` 或 `MemberPlus/GetByCardLevelID` 加载权益列表
2. 权益列表加载后默认选中第一项 → 调用 `MemberPlus/GetPrivilegeDetail` 加载单条权益详情
3. 用户切换 swiper 项或点击其他权益 → 复用调用 `MemberPlus/GetPrivilegeDetail` 加载新权益详情
4. 用户从主页点击「权益记录」入口 → 跳转领取记录页 `privilegerecordlist/` → 调用 `MemberPlus/GetPrivilegeRecordList` 分页加载领取记录
5. 上拉触底 `onReachBottom` → 复用调用 `MemberPlus/GetPrivilegeRecordList` 加载下一页
