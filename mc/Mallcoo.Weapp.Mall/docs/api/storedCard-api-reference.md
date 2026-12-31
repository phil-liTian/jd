# storedCard(储值卡) 接口调用清单

> 本文档整理 `views/storedCard/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名通过 `api.ApiRootUrl_storedCard`、`api.ApiRootUrl_LiteApp` 等常量拼接。模块涵盖储值卡商店主页、购买、我的钱包、我的卡包、订单、支付、支付结果、消费记录、转赠领取、转赠记录、协议页与实名认证组件等业务。

## 模块概览
- `index/`：储值卡商店主页（卡样列表、海报、授权弹框）（有接口调用）
- `buy/`：购买储值卡页（卡样选择、卡模板列表、卡详情、立即购买）（有接口调用）
- `mywallet/`：我的钱包页（基础信息、钱包余额、实体卡绑定、刷新、授权、高级配置）（有接口调用）
- `storedlist/`：我的卡包页（卡列表、解绑、卡码二维码、卡模板详情、充值、转赠、授权）（有接口调用）
- `order/`：我的订单页（订单列表、取消订单、订单检查、倒计时、授权）（有接口调用）
- `payment/`：储值卡支付页（用户储值卡列表、储值卡支付、倒计时）（有接口调用）
- `payresult/`：支付结果页（支付结果展示）（有接口调用）
- `cardTransfer/`：转赠领取页（转赠详情、领取转赠卡、倒计时）（有接口调用）
- `transferRecord/`：转赠记录页（转赠记录列表、取消转赠）（有接口调用）
- `consumeRecord/`：消费记录页（交易记录分页）（有接口调用）
- `agreement/`：协议页（隐私协议内容展示）（有接口调用）
- `components/realNameAuth/`：实名认证组件（检查实名状态、提交实名认证）（有接口调用）

## API 根路径约定
- `api.ApiRootUrl_storedCard` → `getApp().globalData.domain + 'api/prevaluecard/'`，储值卡主接口前缀，所有 `cardStyle/*`、`cardTemplate/*`、`card/*`、`cardGift/*`、`order/*`、`pay/*`、`member/*`、`baseConfig/*`、`grantRecord/*`、`GrantRecord/*`、`AdvanceConfig/*` 接口均走此前缀
- `api.ApiRootUrl_LiteApp` → `getApp().globalData.domain + 'a/liteapp/api/'`，轻应用接口前缀（用于拼接 `WxMiniAppCode/GetWxaShortCodeV2` 生成转赠海报的小程序码）
- `getApp().globalData.domain + 'a/storedCard/<mid>/*'` → H5 页面路由前缀，用于跳转商店、购买、钱包、卡包、订单、协议、消费记录、转赠记录等页
- `getApp().globalData.domain + 'a/prevaluecard/<mid>/order/payresult?orderTradeNo=<orderTradeNo>'` → 零元订单支付结果页（与 `a/storedCard/<mid>/order/payresult` 等价路由，由 `order/submit` 返回 `orderTradeNo` 后拼接）
- `getApp().globalData.domain + 'a/home/<mid>/service/CreateQrCode?code=<code>&w=440&h=440'` → 二维码图片生成接口（`card/getQRCode` 返回 `qrCode` 后拼接）
- `getApp().globalData.domain + 'a/home/<mid>/service/CreateBarCode?code=<code>&w=710&h=140'` → 条形码图片生成接口（同上）
- `master.build` → 页面构造器封装，注入 `domain`、`pageUrl`、`shareUrl`、`popPay` 等通用能力
- `subscribeMessageConfig` → 页面配置订阅消息（msgkey 600 购卡、601 充值、602 转赠等），由 `requestSubscribeMessageByMsgkey` 调起授权后回传 `applyId` 给 `order/submit`

---

## baseConfig/get
- **调用文件**：`views/storedCard/index/index.js`、`views/storedCard/agreement/index.js`、`views/storedCard/mywallet/index.js`、`views/storedCard/order/index.js`、`views/storedCard/storedlist/index.js`
- **调用方法**：`getbaseinfo`（五处同名）
- **所属模块**：储值卡-基础配置
- **触发时机**：各页 `onLoad` 时调用（index/agreement/mywallet/order/storedlist）；用于获取页面海报、协议内容、商场电话、是否需要授权等基础配置
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`name`、`cardStorePostPic`、`myWalletPostPic`、`phone`、`mobile`、`agreement`、`grantNeed`
- **业务用途**：获取储值卡模块基础配置。index 页格式化 `cardStorePostPic` 为 686x320 CDN 完整地址并设置 `czkName`（缺省「储值卡」）作为页面标题；mywallet 页格式化 `myWalletPostPic` 为 686x320，收集 `phone`/`mobile` 为客服电话列表；agreement 页取 `agreement` 隐私协议内容渲染；order/storedlist 页取 `grantNeed` 判断是否需要授权弹框（`grantNeed` 为真且 `grantRecord/getByUser` 返回 `grant == false` 时弹出授权弹框）。各页调用后均触发 `checkauth` 判断是否展示授权弹框。

---

## cardStyle/getStyleList
- **调用文件**：`views/storedCard/index/index.js`、`views/storedCard/buy/index.js`、`views/storedCard/mywallet/index.js`、`views/storedCard/storedlist/index.js`
- **调用方法**：`getcardStyleList`（四处同名）
- **所属模块**：储值卡-卡样列表
- **触发时机**：各页 `onLoad` 时调用；index 页用作商店主页卡样分页展示，buy 页用作卡样横向切换，mywallet 页用作实体卡绑定时选择卡样，storedlist 页用作卡样展示
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`cardStyleList`、`cardStyleList[].id`、`name`、`pic`
- **业务用途**：获取储值卡卡样列表。index 页格式化 `pic` 为 316x190 并拼接购买跳转 `a/storedCard/<mid>/buy?id=<id>&name=<czkName>&cname=<name>`，分页不足 `pageSize` 时标记 `over: true` 展示「以上为全部」；buy 页同时格式化 `pic_s` 316x190（小图）与 `pic_b` 686x412（大图），依据 `cardid` 匹配当前选中卡样并计算 `scrollLeft` 自动滑动定位；mywallet 页格式化 `pic` 316x190 用于卡样选择器；storedlist 页同 mywallet。失败时（仅 index 页）toast 提示 `res.e` 或 `res.errMsg`。

---

## cardTemplate/getList
- **调用文件**：`views/storedCard/buy/index.js`
- **调用方法**：`getList`
- **所属模块**：购买储值卡-卡模板列表
- **触发时机**：购买页 `onLoad` 时调用（与 `getcardStyleList` 并行）
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`cardTempList`、`cardTempList[].id`、`faceValue`、`overStock`、`perUserLimit`
- **业务用途**：获取储值卡模板列表。每项格式化 `faceValue1`（金额千分位），计算 `maxLimit = Math.min(overStock, perUserLimit)`（库存与每人限购取小值，`overStock < 1` 时为 0），设置 `vnum = 1` 默认购买份数，写入 `cardTempList` 渲染购买列表。

---

## cardTemplate/getDetail
- **调用文件**：`views/storedCard/buy/index.js`、`views/storedCard/storedlist/index.js`
- **调用方法**：`getCardDetail`（两处同名）
- **所属模块**：购买储值卡-卡模板详情、我的卡包-卡模板详情
- **触发时机**：buy 页点击卡模板项 `showdetail` 时调用；storedlist 页点击卡列表项 `handleItemTap` 展开底部信息时调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `cardTempId`(string, 卡模板ID)
- **关键字段**：`detail`、`detail.faceValue`、`shopDTOList`、`overStock`、`perUserLimit`、`hasPromotion`、`chargeLadders`、`chargePromotionType`、`promotionLimit`、`chargePromotionValue`、`shopDTOList`
- **业务用途**：获取卡模板详情。buy 页格式化 `faceValue1`、拼接 `shopDTOList` 的 `name` 为分号分隔的 `shopname`、计算 `maxLimit`、设置 `vnum = 1`，写入 `cardDetail` 弹框展示；storedlist 页额外处理充值梯度 `chargeLadders` 与促销信息：依据 `chargePromotionType`（1 满减/2 折扣）与 `promotionLimit` 拼接 `pricePromotionInfo`（如「充值满100立减10」或「充值立享8折优惠」），将 `chargeLadders` 转换为 `priceList` 选项并追加「其他金额」项。

---

## grantRecord/getByUser
- **调用文件**：`views/storedCard/index/index.js`、`views/storedCard/mywallet/index.js`、`views/storedCard/order/index.js`、`views/storedCard/storedlist/index.js`
- **调用方法**：`getAuthState`（四处同名）
- **所属模块**：储值卡-授权状态校验
- **触发时机**：各页 `onLoad` 时调用（在 `getbaseinfo` 之后）；用于一次性授权判断（用户已授权后不再弹框）
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`grant`(boolean, 是否已授权)
- **业务用途**：查询当前用户是否已对储值卡模块授权。返回 `grant == false` 且 `baseConfig/get` 的 `grantNeed` 为真时，`checkauth` 方法弹出授权弹框（`isshowAuth: true`）；`grant == true` 时不弹框，用户可直接进入页面。结果存入 `authdata` 供 `checkauth` 判断。

---

## GrantRecord/Confirm
- **调用文件**：`views/storedCard/index/index.js`、`views/storedCard/mywallet/index.js`、`views/storedCard/order/index.js`、`views/storedCard/storedlist/index.js`
- **调用方法**：`confirmAuth`（四处同名）
- **所属模块**：储值卡-同意授权
- **触发时机**：用户在授权弹框中点击「同意授权」按钮时调用
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`bizCode`(number, 1 成功)、`m`(number, 1 成功)
- **业务用途**：提交储值卡模块授权确认。`res.m == 1 && res.d.bizCode == 1` 时授权成功保留弹框关闭；否则调用 `cancelAuth` 强制返回（`getCurrentPages().length == 1` 时 `reLaunch` 到首页，否则 `navigateBack` 返回上一页）。

---

## AdvanceConfig/get
- **调用文件**：`views/storedCard/mywallet/index.js`、`views/storedCard/storedlist/index.js`
- **调用方法**：`getconfig`（两处同名）
- **所属模块**：储值卡-高级配置
- **触发时机**：mywallet 页与 storedlist 页 `onLoad` 时调用
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`supportdata`（具体字段由后端配置返回）
- **业务用途**：获取储值卡高级配置（如转赠、充值等高级功能开关）。`res.m == 1 && res.d.bizCode == 1` 时将 `res.d.data` 写入 `supportdata` 供页面条件渲染使用。

---

## member/myWallet
- **调用文件**：`views/storedCard/mywallet/index.js`
- **调用方法**：`getmywallet`、`refreshMember`
- **所属模块**：我的钱包-钱包信息
- **触发时机**：mywallet 页 `onLoad` 与 `onShow` 时调用 `getmywallet`；用户点击「刷新」按钮 `refreshMember` 时复用调用（带防抖 `ref` 标记，10 秒内仅允许一次）
- **请求参数**：
  - `MallId`(string, 商场ID，注意 `refreshMember` 中首字母大写)
- **关键字段**：`avatar`、`balance`、`unPayOrderCount`
- **业务用途**：获取用户钱包信息。格式化 `avatar` 180x180，`balance` 通过 `numFormat` 千分位格式化；`unPayOrderCount > 0` 时拼接订单页跳转 `?orderType=3`（待付款）。`refreshMember` 成功时 toast「刷新成功」并仅更新 `balance` 字段。

---

## card/bindEntityCard
- **调用文件**：`views/storedCard/mywallet/index.js`
- **调用方法**：`HandleConfirm`
- **所属模块**：我的钱包-实体卡绑定
- **触发时机**：用户在实体卡绑定弹框中点击「立即绑定」按钮，通过卡号/密码非空校验后调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `cardNo`(string, 卡号)
  - `cardPwd`(string, 密码)
  - `cardStyleId`(string, 卡样ID，缺省取 `cardStyleList[0].id`)
- **关键字段**：`bizCode`(number, 1 成功)、`m`(number, 1 成功)
- **业务用途**：提交实体卡绑定请求。成功时 toast「绑定成功！」并 500ms 后跳转我的卡包页 `a/storedCard/<mid>/storedlist?index=1`；失败时清空 `binddata.cardNo`/`cardPwd` 并展示重新绑卡弹框。调用前后通过 `wx.showLoading`/`hideLoading` 显示「绑定中...」。

---

## card/unBindEntityCard
- **调用文件**：`views/storedCard/storedlist/index.js`
- **调用方法**：`HandleBindCard`
- **所属模块**：我的卡包-解绑实体卡
- **触发时机**：用户在我的卡包页点击「解绑」按钮时调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `cardNo`(string, 卡号，来自当前选中项 `list[currentIndex].cardNo`)
- **关键字段**：`bizCode`(number, 1 成功)、`msg`(string, 错误文案)
- **业务用途**：提交实体卡解绑请求。成功时 toast「解绑成功」并重置 `pageIndex: 1`、`list: []`、`showView: false`，重新调用 `getList` 刷新列表；失败时 toast `res.d.msg` 或「解绑失败，请重试」。

---

## card/getList
- **调用文件**：`views/storedCard/storedlist/index.js`
- **调用方法**：`getList`
- **所属模块**：我的卡包-卡列表
- **触发时机**：storedlist 页 `onLoad` 时调用（`options.index` 为空时）；上拉加载 `handleLoadMore` 时复用；切换 Tab（储值卡/实体卡/已失效）`HandletabsBtn` 时重置列表后复用；解绑成功后复用刷新
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，固定 10)
  - `type`(number, 1 储值卡/2 实体卡/3 已失效，来自当前 Tab)
- **关键字段**：`cardList`、`cardList[].cardNo`、`cardTempName`、`cardStylePic`、`expireTime`、`invalidType`、`cardTempId`、`validityBeginDate`、`validityEndDate`
- **业务用途**：分页获取用户卡列表。每项格式化 `cardStylePic` 686x420、`expireTime` 为 `yyyy-MM-dd HH:mm:ss`、依据 `currentTabsIndex == 1` 且 `cardTempName` 为空时回退「实体卡」；依据 `invalidType` 设置失效状态文案。单页不足 `pageSize` 或返回空时停止上拉并显示空态或「以上为全部」。

---

## card/getQRCode
- **调用文件**：`views/storedCard/storedlist/index.js`
- **调用方法**：`getCardCode`
- **所属模块**：我的卡包-卡二维码
- **触发时机**：用户长按卡项 `handleItemLongTap`（`currentTabsIndex != 2` 即非已失效 Tab）时调用；转赠海报 `HandlePosterShare` 时不调用本接口（直接拼接小程序码）；倒计时结束 `HandleRefreshCardCode` 时复用刷新
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `cardNos`(array, 卡号列表，元素为 `list[currentIndex].cardNo`)
- **关键字段**：`qrCode`、`expires`、`serverTime`
- **业务用途**：获取储值卡付款二维码/条形码。返回 `qrCode` 后拼接二维码图片 URL `a/home/<mid>/service/CreateQrCode?code=<qrCode>&w=440&h=440` 与条形码图片 URL `a/home/<mid>/service/CreateBarCode?code=<qrCode>&w=710&h=140`；格式化 `expires`/`serverTime` 为 `yyyy/MM/dd HH:mm:ss`，计算剩余秒数 `expiresTimes` 启动倒计时 `startCountdown`，倒计时结束后自动调用 `HandleRefreshCardCode` 重新获取二维码。

---

## cardGift/sendAsGift
- **调用文件**：`views/storedCard/storedlist/index.js`
- **调用方法**：`handleTransferClick`
- **所属模块**：我的卡包-转赠
- **触发时机**：用户在转赠弹框中输入祝福语与标题后点击「确认转赠」按钮时调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `cardNo`(string, 卡号，来自 `list[currentIndex].cardNo`)
  - `message`(string, 祝福语，来自 `textValue`)
  - `title`(string, 转赠标题，来自 `inputValue`)
- **关键字段**：`id`(string, 转赠记录ID)
- **业务用途**：提交储值卡转赠请求。成功时返回 `id` 写入 `transferID`，标记 `isShowTranfer: true` 显示转赠成功弹框，并调用 `HandlePosterShare` 生成转赠海报（海报含小程序码 `WxMiniAppCode/GetWxaShortCodeV2` 与转赠页跳转链接 `a/storedCard/<mid>/cardTransfer?id=<id>`）；失败时 toast `res.d.msg`。

---

## cardGift/getDetail
- **调用文件**：`views/storedCard/cardTransfer/index.js`
- **调用方法**：`gettransferinfo`
- **所属模块**：转赠领取-转赠详情
- **触发时机**：转赠领取页 `onShow` 时调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `id`(string, 转赠ID，来自 `options.id`)
- **关键字段**：`userAvatar`、`cardStylePic`、`title`、`giftStatus`、`createTime`
- **业务用途**：获取转赠详情。格式化 `userAvatar` 66x66、`cardStylePic` 626x376；依据 `giftStatus`（2 已领取/3 已超时）展示对应弹框提示「该卡片已被领取」或「卡领取超时」；其他状态启动 24 小时倒计时 `handleInterval`。失败时展示「卡领取失败」弹框。

---

## cardGift/receiveGift
- **调用文件**：`views/storedCard/cardTransfer/index.js`
- **调用方法**：`realNameAuthCallback`
- **所属模块**：转赠领取-领取转赠卡
- **触发时机**：用户在转赠领取页点击「收下储值卡」`acceptCard` 触发实名认证组件，认证完成回调 `realNameAuthCallback` 中调用（需 `needAuth && authed` 即已实名认证）
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `id`(string, 转赠ID)
- **关键字段**：`bizCode`(number, 1 成功)、`m`(number, 1 成功)、`msg`(string, 错误文案)
- **业务用途**：领取转赠的储值卡。`res.d.bizCode == 1 && res.m == 1` 时 toast「恭喜您，卡片领取成功！」并 1 秒后跳转我的卡包页 `a/storedCard/<mid>/storedlist`；失败时 toast `res.d.msg`。未实名认证时（`needAuth && !authed`）toast「请先实名认证」并中断流程。

---

## cardGift/getList
- **调用文件**：`views/storedCard/transferRecord/index.js`
- **调用方法**：`getList`
- **所属模块**：转赠记录-列表
- **触发时机**：进入转赠记录页 `onLoad` 时调用；上拉加载 `handleLoadMore` 时复用；取消转赠成功后 `cancleTransferStatus` 延迟 1 秒复用刷新
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，固定 10)
- **关键字段**：`cardGiftDTOList`、`cardGiftDTOList[].id`、`createTime`、`recUName`、`recMobile`、`cardNo`、`giftStatus`
- **业务用途**：分页获取用户转赠记录。每项格式化 `createTime` 为 `yyyy-MM-dd HH:mm:ss`，依据 `giftStatus`（1 转赠中/2 转赠成功/3 转赠失败/99 取消转赠）设置状态文案与样式类名，组装为五段信息（转赠时间、被转赠人昵称、被转赠人手机号、转赠卡号、状态）渲染。单页不足 `pageSize` 或返回空时停止上拉并显示空态或「以上为全部」。

---

## cardGift/cancel
- **调用文件**：`views/storedCard/transferRecord/index.js`
- **调用方法**：`confirmCanle`
- **所属模块**：转赠记录-取消转赠
- **触发时机**：用户在取消转赠弹框中点击「确认取消」按钮时调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `giftId`(string, 转赠记录ID，来自 `cancleGiftId`）
- **关键字段**：`bizCode`(number, 1 成功)、`msg`(string, 错误文案)
- **业务用途**：取消转赠。`res.d.bizCode == 1` 时 toast「取消成功」；失败时 toast `res.d.msg` 或「取消失败请重试」。无论成功失败均调用 `cancleTransferStatus` 延迟 1 秒重置 `pageIndex: 1`、`list: []`、`showView: false` 并重新调用 `getList` 刷新列表。

---

## member/transList
- **调用文件**：`views/storedCard/consumeRecord/index.js`
- **调用方法**：`getList`
- **所属模块**：消费记录-交易列表
- **触发时机**：进入消费记录页 `onLoad` 时调用；上拉加载 `handleLoadMore` 时复用；下拉刷新 `handleRefresh` 时复用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，固定 10)
- **关键字段**：`transListDTOList`、`transListDTOList[].tranDateTime`、`consumeAmount`、`recordType`
- **业务用途**：分页获取储值卡交易记录。每项格式化 `tranDateTime` 为 `yyyy-MM-dd HH:mm:ss`，依据 `recordType`（1 消费/2 退款）设置样式类名（`ritext_green`/`ritext_red`）与金额文案（`-￥<consumeAmount>`/`+￥<consumeAmount> 用户退款`）。单页不足 `pageSize` 或返回空时停止上拉并显示空态或「以上为全部」。

---

## order/submit
- **调用文件**：`views/storedCard/buy/index.js`、`views/storedCard/storedlist/index.js`
- **调用方法**：`realNameAuthCallback`（buy）、`HandlePayConfirm`/`payconfirm`（storedlist）
- **所属模块**：购买储值卡-提交订单、我的卡包-充值提交订单
- **触发时机**：buy 页用户点击「立刻购买」`buynow` 触发订阅消息授权（msgkey 600）后进入实名认证组件，认证完成回调 `realNameAuthCallback` 中调用；storedlist 页用户在充值弹框点击「立即充值」触发订阅消息授权（msgkey 601）后调用 `HandlePayConfirm` 或 `payconfirm`
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `orderType`(number, 1 购卡/2 充值)
  - `dataSource`(number, 固定值 11，微信小程序)
  - `cardStyleId`(string, 卡样ID，buy 取 `curCard.id`，storedlist 取 `list[currentIndex].cardTempId`)
  - `carTempList`(array, 卡模板集合，元素 `{cardTempId, num}`，仅 buy 携带)
  - `cardNo`(string, 卡号，仅 storedlist 充值时携带)
  - `chargeAmount`(string, 充值金额，仅 storedlist 充值时携带，来自 `priceList[currentPriceIndex].Name`)
  - `msgAuthApplyId`(string, 订阅消息授权 ID，来自 `requestSubscribeMessageByMsgkey(600/601)` 返回的 `applyId`)
- **关键字段**：`PayOrderID`、`payAmount`、`orderTradeNo`
- **业务用途**：提交储值卡购卡或充值订单。`res.d.bizCode == 1 && res.m == 1 && result` 非空时，若 `payAmount > 0` 则展示支付弹框 `isShowPay: true` 并调用 `popPay.accquireOrderInfo(result.PayOrderID)` 调起通用支付组件；否则（零元订单）跳转支付结果页 `a/prevaluecard/<mid>/order/payresult?orderTradeNo=<orderTradeNo>`（`redirectTo`）。失败时 toast `res.d.msg` 或「充值失败」/`res.d.msg`。buy 页调用前先经过实名认证组件（`needAuth && authed` 校验）。

---

## order/getList
- **调用文件**：`views/storedCard/order/index.js`
- **调用方法**：`getList`
- **所属模块**：我的订单-列表
- **触发时机**：进入订单页 `onLoad` 时调用；上拉加载 `handleLoadMore` 时复用；切换 Tab `HandTypeClick`（购卡/充值/待付款）时重置列表后复用；取消订单成功后复用刷新；下拉刷新 `handleRefresh` 时复用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，固定 10)
  - `orderType`(number, 1 购卡/2 充值/3 待付款，来自当前 `btnType`)
- **关键字段**：`orderList`、`orderList[].createTime`、`serverTime`、`orderDetailStatus`、`thirdStatus`、`orderType`、`orderStatus`、`cardNo`
- **业务用途**：分页获取储值卡订单列表。每项格式化 `createTime`/`serverTime` 为 `yyyy/MM/dd HH:mm:ss`，计算 `exprieTime`（创建时间 +15 分钟）与 `serverTime1` 时间戳；依据 `orderDetailStatus`（2 已支付/8 交易成功/9 交易失败/10 已取消/11 系统关闭）与 `thirdStatus`（1 发卡中/充值中）设置状态文案与样式类名；`orderStatus == 1`（待支付）时启动 15 分钟倒计时 `handleInterval` 渲染「请于 XX分XX秒 内完成支付/充值」文案，倒计时结束标记「已取消」。单页不足 `pageSize` 或返回空时停止上拉并显示空态或「以上为全部」。

---

## order/cancelOrder
- **调用文件**：`views/storedCard/order/index.js`
- **调用方法**：`cancleOrder`
- **所属模块**：我的订单-取消订单
- **触发时机**：用户在订单项点击「取消订单」按钮时调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `orderId`(string, 订单ID，来自 `dataset.id`)
- **关键字段**：`bizCode`(number, 1 成功)、`msg`(string, 错误文案)
- **业务用途**：取消储值卡订单。`res.d.bizCode == 1` 时 toast「取消成功」并重置 `pageIndex: 1`、`list: []`、清空倒计时状态后重新调用 `getList` 刷新；失败时 toast `res.d.msg` 或「取消失败请重试」。调用前 `clearInterval(self.data.setTimeInterval)` 停止倒计时，并通过 `wx.showLoading`/`hideLoading` 显示「加载中...」。

---

## order/check
- **调用文件**：`views/storedCard/order/index.js`
- **调用方法**：`checkorder`
- **所属模块**：我的订单-订单检查
- **触发时机**：用户在已支付订单上点击「再次支付」`buyagain` 时调用（实际是「去充值」入口，用于校验是否可发起充值）
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `orderId`(string, 订单ID，来自 `orderid`）
- **关键字段**：`bizCode`(number, 1 可支付)、`m`(number, 1 成功)
- **业务用途**：校验订单是否可发起支付。`res.m == 1 && res.d.bizCode == 1` 时标记 `checkamount: true` 并调用 `popPay.accquireOrderInfo(curid)` 调起支付组件，展示支付弹框 `isShowPay: true`；否则（金额超额）toast「抱歉储值卡总余额不能超过1W元」。

---

## order/payResult
- **调用文件**：`views/storedCard/payresult/result.js`
- **调用方法**：`getData`
- **所属模块**：支付结果
- **触发时机**：进入支付结果页 `onLoad` 时调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `orderTradeNo`(string, 订单交易号，来自 `options.orderTradeNo`)
- **关键字段**：`payOrderState`、`orderType`、`payOrderAmount`
- **业务用途**：查询储值卡订单支付结果。`payOrderState == 3`（成功）时展示成功状态（图标 `handlesuc-v3.png`、文案「支付成功」、按钮「查看订单」、金额 `payOrderAmount`、`orderType`）；其他状态展示失败状态（图标 `handlefail-v3.png`、文案「支付失败」、按钮「重新购买」）。失败时（含 `errorCallback`）同样展示失败状态。用户点击按钮时依据 `status` 跳转：成功跳订单页 `a/storedCard/<mid>/order?orderType=<orderType>`，失败跳卡包页 `a/storedCard/<mid>/storedlist`（`reLaunch`）。

---

## pay/getUserCards
- **调用文件**：`views/storedCard/payment/payment.js`
- **调用方法**：`getData`
- **所属模块**：储值卡支付-用户储值卡
- **触发时机**：进入储值卡支付页 `onLoad` 时调用（页面参数 `options.orderId` 为 `payOid`、`options.accountversion` 为 `accountversion`）
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `payOrderId`(string, 支付中心交易单号，来自 `payOid`)
- **关键字段**：`cardList`、`cardList[].cardNo`、`totalBalance`、`orderAmount`、`expireTime`、`serviceTime`、`notEnough`、`returnUrl`
- **业务用途**：获取用户可用储值卡列表与支付订单信息。`cardList` 非空时计算 `exprieTime`（`expireTime +15 分钟`）与 `dateNow`（`serviceTime +15 分钟`）启动倒计时；`notEnough == true` 时展示「当前储值卡余额不足」弹框；`cardList` 为空时展示「当前无可用储值卡」弹框（`type: 'nocard'`，关闭弹框时 `navigateBack`）；失败时同样展示「当前无可用储值卡」弹框。结果写入 `cardObj` 渲染储值卡选择列表。

---

## pay/orderPay
- **调用文件**：`views/storedCard/payment/payment.js`
- **调用方法**：`handleSurepay`
- **所属模块**：储值卡支付-支付
- **触发时机**：用户在支付页选择储值卡并点击「确定支付」`handlePay`，通过 `wx.showModal` 二次确认后调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `payOrderId`(string, 支付中心交易单号)
  - `cardNoList`(array, 选中的储值卡号列表，来自 `cardObj.cardList.filter(choiced).map(cardNo)`)
  - `version`(string, 账户版本，来自 `options.accountversion`)
- **关键字段**：`bizCode`(number, 1 成功)、`data.success`(boolean, 支付是否成功)、`msg`(string, 错误文案)
- **业务用途**：提交储值卡支付请求。`res.d.bizCode === 1 && res.d.data.success` 时 toast `res.d.msg` 或「支付成功」并 `reLaunch` 跳转 `cardObj.returnUrl`（支付完成后回跳地址）；失败时展示弹框 `dialogObj` 含 `res.d.msg` 错误文案。调用前后通过 `wx.showLoading`/`hideLoading` 显示「加载中」。

---

## member/checkUserAuth
- **调用文件**：`views/storedCard/components/realNameAuth/index.js`
- **调用方法**：`checkNeedAuth`
- **所属模块**：实名认证-检查状态
- **触发时机**：实名认证组件 `isShow` 属性变化为 `true` 时调用（由父页面 `realNameAuthShow` 控制）
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`needAuth`(boolean, 是否需要实名认证)
- **业务用途**：检查当前用户是否需要实名认证。`res.d.data.needAuth == true` 时展示实名认证弹框 `realNameAuthObj.show: true`；否则触发 `closeCallBack` 事件 `{needAuth: false, authed: false}` 通知父页面跳过认证。失败时同样触发 `closeCallBack` 跳过认证。

---

## member/authenticate
- **调用文件**：`views/storedCard/components/realNameAuth/index.js`
- **调用方法**：`HandleRealNameAuthConfirm`
- **所属模块**：实名认证-提交认证
- **触发时机**：用户在实名认证弹框中输入姓名与身份证号后点击「提交」按钮，通过非空校验后调用
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `name`(string, 姓名)
  - `identityNo`(string, 身份证号)
- **关键字段**：`bizCode`(number, 1 成功)、`msg`(string, 错误文案)
- **业务用途**：提交实名认证请求。`res.d.bizCode === 1` 时关闭弹框并触发 `closeCallBack` 事件 `{needAuth: true, authed: true}` 通知父页面认证成功（父页面据此继续后续业务流程如购卡、充值、转赠领取等）；失败时 toast `res.d.msg` 或「实名认证失败，请重试！」。

---

## a/liteapp/api/WxMiniAppCode/GetWxaShortCodeV2
- **调用文件**：`views/storedCard/storedlist/index.js`
- **调用方法**：`HandlePosterShare`
- **所属模块**：我的卡包-转赠海报小程序码
- **触发时机**：用户完成转赠 `handleTransferClick` 成功后调用 `HandlePosterShare` 生成转赠海报时拼接 URL（实际调用由 `shareConmponent` 组件通过图片 URL 加载）
- **请求参数**：
  - `appId`(string, 小程序 AppID)
  - `path`(string, 转赠领取页路径 `a/storedCard/<mid>/cardTransfer?id=<id>&inputTitle=<title>&textValue=<text>`，URL 编码)
  - `mallId`(string, 商场ID)
- **关键字段**：URL 本身作为图片地址返回（组件直接加载）
- **业务用途**：拼接转赠海报上的小程序码图片 URL，扫码后跳转转赠领取页 `cardTransfer`。URL 由 `api.ApiRootUrl_LiteApp + 'WxMiniAppCode/GetWxaShortCodeV2?appId=...&path=...&mallId=...'` 拼接，写入 `posterdata.miniQrcode`，由 `shareConmponent` 组件通过 `getCanvasImgOnly` 绘制到海报上。

---

## 辅助文件说明
- 本模块仅 `components/realNameAuth/` 子目录有后端接口调用（`member/checkUserAuth`、`member/authenticate`），为实名认证通用组件，被 buy、mywallet、storedlist、cardTransfer 等多个页面通过 `realNameAuthShow` 控制展示。
- 其他工具函数（`formatImgUrl`、`numFormat`、`numSeparateFormat`、`dateFormat`、`isNullOrEmpty`、`showToast`、`goRoutePage`、`requestSubscribeMessageByMsgkey`、`throttle`）均来自项目级 `utils/common.js`、`utils/app/master.js` 与 `utils/page/msgTemplate.js`。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | baseConfig/get | 储值卡-基础配置 | index/index.js、agreement/index.js、mywallet/index.js、order/index.js、storedlist/index.js |
| 2 | cardStyle/getStyleList | 储值卡-卡样列表 | index/index.js、buy/index.js、mywallet/index.js、storedlist/index.js |
| 3 | cardTemplate/getList | 购买储值卡-卡模板列表 | buy/index.js |
| 4 | cardTemplate/getDetail | 购买储值卡/我的卡包-卡模板详情 | buy/index.js、storedlist/index.js |
| 5 | grantRecord/getByUser | 储值卡-授权状态校验 | index/index.js、mywallet/index.js、order/index.js、storedlist/index.js |
| 6 | GrantRecord/Confirm | 储值卡-同意授权 | index/index.js、mywallet/index.js、order/index.js、storedlist/index.js |
| 7 | AdvanceConfig/get | 储值卡-高级配置 | mywallet/index.js、storedlist/index.js |
| 8 | member/myWallet | 我的钱包-钱包信息 | mywallet/index.js |
| 9 | card/bindEntityCard | 我的钱包-实体卡绑定 | mywallet/index.js |
| 10 | card/unBindEntityCard | 我的卡包-解绑实体卡 | storedlist/index.js |
| 11 | card/getList | 我的卡包-卡列表 | storedlist/index.js |
| 12 | card/getQRCode | 我的卡包-卡二维码 | storedlist/index.js |
| 13 | cardGift/sendAsGift | 我的卡包-转赠 | storedlist/index.js |
| 14 | cardGift/getDetail | 转赠领取-转赠详情 | cardTransfer/index.js |
| 15 | cardGift/receiveGift | 转赠领取-领取转赠卡 | cardTransfer/index.js |
| 16 | cardGift/getList | 转赠记录-列表 | transferRecord/index.js |
| 17 | cardGift/cancel | 转赠记录-取消转赠 | transferRecord/index.js |
| 18 | member/transList | 消费记录-交易列表 | consumeRecord/index.js |
| 19 | order/submit | 购买储值卡/我的卡包-提交订单 | buy/index.js、storedlist/index.js |
| 20 | order/getList | 我的订单-列表 | order/index.js |
| 21 | order/cancelOrder | 我的订单-取消订单 | order/index.js |
| 22 | order/check | 我的订单-订单检查 | order/index.js |
| 23 | order/payResult | 支付结果 | payresult/result.js |
| 24 | pay/getUserCards | 储值卡支付-用户储值卡 | payment/payment.js |
| 25 | pay/orderPay | 储值卡支付-支付 | payment/payment.js |
| 26 | member/checkUserAuth | 实名认证-检查状态 | components/realNameAuth/index.js |
| 27 | member/authenticate | 实名认证-提交认证 | components/realNameAuth/index.js |
| 28 | a/liteapp/api/WxMiniAppCode/GetWxaShortCodeV2 | 我的卡包-转赠海报小程序码 | storedlist/index.js |

---

## 关键业务流程串联
### 流程1：储值卡购买完整链路
1. 用户进入储值卡商店主页 `index/` → `onLoad` 调用 `baseConfig/get` 加载海报与 `czkName` → 调用 `cardStyle/getStyleList` 加载卡样列表 → 调用 `grantRecord/getByUser` 校验授权状态
2. `grantRecord/getByUser` 返回 `grant == false` 且 `grantNeed` 为真 → 弹出授权弹框 → 用户点击「同意授权」调用 `GrantRecord/Confirm` → 成功后保留页面
3. 用户点击卡样「立即购买」→ 跳转购买页 `buy/` → `onLoad` 调用 `cardStyle/getStyleList` 加载卡样横向列表 → 调用 `cardTemplate/getList` 加载卡模板列表
4. 用户点击卡模板项 `showdetail` → 调用 `cardTemplate/getDetail` 加载卡模板详情弹框 → 用户选择份数 → 点击「立刻购买」`buynow` 触发订阅消息授权（msgkey 600）→ 进入实名认证组件
5. 实名认证组件 `isShow: true` → 调用 `member/checkUserAuth` 检查是否需认证 → `needAuth == true` 时展示认证弹框 → 用户输入姓名/身份证号点击「提交」调用 `member/authenticate` → 认证成功触发 `closeCallBack {needAuth: true, authed: true}`
6. 父页面 `realNameAuthCallback` 收到 `authed: true` → 调用 `order/submit` 提交购卡订单 → `payAmount > 0` 时调起 `popPay` 通用支付组件 → 支付完成跳转支付结果页
7. 用户进入支付结果页 `payresult/` → `onLoad` 调用 `order/payResult` 查询结果 → `payOrderState == 3` 展示成功 → 用户点击「查看订单」跳转订单页

### 流程2：储值卡充值与卡包管理链路
1. 用户进入我的钱包页 `mywallet/` → `onLoad` 调用 `member/myWallet` 加载余额 → 调用 `baseConfig/get` 加载配置 → 调用 `cardStyle/getStyleList` 加载卡样 → 调用 `grantRecord/getByUser` 校验授权 → 调用 `AdvanceConfig/get` 加载高级配置
2. 用户点击「我的卡包」→ 跳转 `storedlist/` → `onLoad` 调用 `card/getList` 加载卡列表（type=1 储值卡）→ 用户点击卡项展开 `handleItemTap` → 调用 `cardTemplate/getDetail` 加载充值梯度与促销信息
3. 用户点击「立即充值」`payconfirm` 触发订阅消息授权（msgkey 601）→ 调用 `order/submit`（`orderType: 2`）→ `payAmount > 0` 时调起 `popPay` → 支付完成跳转支付结果页
4. 用户长按卡项 `handleItemLongTap` → 调用 `card/getQRCode` 获取付款码 → 拼接二维码/条形码图片 URL → 启动倒计时 `startCountdown` → 倒计时结束自动调用 `HandleRefreshCardCode` 刷新
5. 用户点击「解绑」`HandleBindCard` → 调用 `card/unBindEntityCard` → 成功后重置列表并调用 `card/getList` 刷新

### 流程3：转赠与领取链路
1. 用户在我的卡包页点击「转赠」→ 输入祝福语与标题 → 点击「确认转赠」`handleTransferClick` → 调用 `cardGift/sendAsGift` → 返回 `transferID`
2. 调用 `HandlePosterShare` 生成转赠海报 → 拼接 `WxMiniAppCode/GetWxaShortCodeV2` 生成小程序码 → 由 `shareConmponent` 绘制海报
3. 被转赠人扫码进入转赠领取页 `cardTransfer/` → `onShow` 调用 `cardGift/getDetail` 加载转赠详情 → 启动 24 小时倒计时
4. 被转赠人点击「收下储值卡」`acceptCard` → 进入实名认证组件 → 认证完成 `realNameAuthCallback` 调用 `cardGift/receiveGift` → 成功后 toast「卡片领取成功」并跳转我的卡包页
5. 转赠人可进入转赠记录页 `transferRecord/` → `onLoad` 调用 `cardGift/getList` 加载转赠记录 → 用户点击「取消转赠」`confirmCanle` 调用 `cardGift/cancel` → 成功后刷新列表

### 流程4：订单与支付链路
1. 用户进入订单页 `order/` → `onLoad` 调用 `order/getList` 加载订单列表（默认 `orderType=1` 购卡）→ `orderStatus == 1`（待支付）的订单启动 15 分钟倒计时
2. 用户切换 Tab `HandTypeClick`（购卡/充值/待付款）→ 重置列表后复用调用 `order/getList`
3. 用户点击「取消订单」`cancleOrder` → 调用 `order/cancelOrder` → 成功后刷新列表
4. 用户点击「再次支付」`buyagain` → 调用 `order/check` 校验是否可支付 → `bizCode == 1` 时调起 `popPay` 支付组件
5. 支付完成跳转支付结果页 `payresult/` → 调用 `order/payResult` 查询结果 → 依据 `payOrderState` 渲染成功/失败状态

### 流程5：储值卡支付（pay/*）链路
1. 用户从订单页或购买页跳转储值卡支付页 `payment/` → `onLoad` 调用 `pay/getUserCards` 加载用户可用储值卡与支付订单信息
2. `cardList` 为空时展示「当前无可用储值卡」弹框 → 关闭弹框 `navigateBack`
3. `notEnough == true` 时展示「当前储值卡余额不足」弹框
4. 用户选择储值卡（多选）→ 点击「确定支付」`handlePay` → `wx.showModal` 二次确认 → 调用 `pay/orderPay` → 成功跳转 `returnUrl`，失败展示错误弹框
5. 倒计时 15 分钟结束 `countDown` 自动 `navigateBack` 返回上一页
