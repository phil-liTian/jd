# 用户模块（views/user）接口调用清单

> 本文档沉淀 `views/user` 目录下各业务页面与组件调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。调用统一封装为 `common.invokeAPI(url, postData, { successCallback, errorCallback })`，URL 由 `utils/config/api.js` 中的根路径常量拼接而成，均以 `getApp().globalData.domain` 为域名前缀。

## 模块概览
用户模块共 24 个一级子目录（含 1 个组件总目录、1 个用户二级目录），覆盖账户资料、积分、权益、自助积分、换绑手机、开卡、勋章、签到、消息、反馈全链路：
- `info/` 个人中心：个人资料列表、退出登录、商场简介入口
- `center/` 会员中心首页：会员卡号/二维码、礼包入口、订阅消息
- `nickname/` 昵称修改：保存新昵称
- `password/` 修改密码：旧密码 + 新密码修改
- `passwordrest/` 重置密码：手机验证码重置密码
- `cardinfo/` 会员卡详情：展示卡面信息与权益
- `point/index/` 积分首页：积分总览与快捷入口
- `point/list/` 积分明细列表：积分流水分页
- `point/details/` 积分明细详情：单条积分流水详情展示（无接口调用，参数经 URL 透传）
- `pointobtain/` 扫码积分：二维码核销领积分
- `pointresult/` 扫码积分结果：积分到账结果展示与重试
- `right/raiders/` 会员攻略：等级变化规则与开卡条件
- `right/privilege/index/` 权益首页：等级权益列表
- `right/privilege/detail/` 权益详情：单条权益详情
- `selfintegral/` 自助积分入口：判断扫码/拍照路径并初始化配置
- `selfintegralguide/` 自助积分指南：积分规则展示
- `selfintegralidentify/` 自助积分识别：扫码识别商户并提交
- `selfintegralok/` 自助积分成功：积分到账结果展示
- `userinfosubmit/` 自助积分资料填写：补全资料后提交小票
- `applyrecord/` 拍照积分申请记录：申请列表展示
- `applyrecorddetals/` 拍照积分申请详情：详情与撤销
- `changemobile/` 换手机号：原号校验 + 新号换绑
- `user/bindmobile/` 绑定手机号：未绑用户首次绑号
- `user/changeaccount/` 切换账号：跨账号切换
- `obc/index/` 开卡首页：开卡方式选择
- `obc/index/card.js` 开卡表单：表单填写与提交
- `obc/password/` 开卡密码：设置开卡密码
- `obc/success/` 开卡成功：开卡状态轮询与礼包
- `medal/center/` 勋章中心首页：勋章概览与任务领奖
- `medal/wall/` 勋章墙：勋章分类展示
- `medal/detail/` 勋章详情：单枚勋章详情与领奖
- `medal/blacklist/` 勋章黑名单：黑名单提示页（无接口调用，仅静态展示与返回）
- `checkin/index/` 签到首页：签到日历与提交
- `checkin/list/` 签到奖励列表：奖励列表与领取
- `checkin/rule/` 签到规则：规则说明
- `message/index/` 消息列表：消息分页与已读/删除
- `message/detail/` 消息详情：单条消息详情
- `message/settings/` 消息设置：消息开关切换
- `Feedback/` 意见反馈：反馈列表与提交
- `components/custom-adver/` 广告组件：弹窗广告展示
- `components/mc-avatar/` 头像组件：头像选择与上传
- `components/mc-camera/` 扫码/小票组件：扫码识别与小票识别
- `components/mc-getmobile/` 手机号组件：微信手机号获取与验证码
- `components/mc-ocr/` 拍照积分 OCR（全流程）：识别/确认/提交/审核
- `components/mc-ocr-mini/` 拍照积分 OCR（精简版）：风控校验与识别
- `components/mc-ocr-camera/` OCR 相机组件：拍照与预览（无接口调用，仅 UI 与本地状态）
- `components/mc-ocr-guide/` OCR 引导组件：拍照示例图展示（无接口调用，仅静态图示）
- `components/mc-calendar-show/` 日历展示组件：签到日历视图（无接口调用，仅前端展示）
- `components/mc-countdown/` 倒计时组件：通用倒计时（无接口调用，仅定时器逻辑）
- `components/mc-platekeyboard/` 车牌键盘组件：车牌输入键盘（无接口调用，仅输入 UI）
- `components/image-cropper/` 图片裁剪组件：头像/图片裁剪（无接口调用，仅 Canvas 处理）
- `components/mc-multi-dropdown/` 多级下拉组件：地区/分类选择（无接口调用，仅前端联动）
- `utils/userInfo/lightUser.js` 轻应用用户工具：拉取轻 uid 与 miniOpenId
- `utils/userInfo/global.js` 开卡流程工具：记录开卡步骤 Cookie（无接口调用，仅本地存储）

含后端接口调用的页面/组件 36 个（含 `utils/userInfo/lightUser.js`），无接口调用的纯前端辅助文件 10 个（`point/details/`、`medal/blacklist/`、`mc-ocr-camera/`、`mc-ocr-guide/`、`mc-calendar-show/`、`mc-countdown/`、`mc-platekeyboard/`、`image-cropper/`、`mc-multi-dropdown/`、`utils/userInfo/global.js`）。
- `ApiRootUrl_User` → `{domain}api/user/`：用户、会员卡、积分、签到核心域
- `ApiRootUrl_Home` → `{domain}api/home/`：商场配置、商场基础信息、意见反馈
- `ApiRootUrl_Content` → `{domain}api/content/`：内容推荐位
- `ApiRootUrl_Custom` → `{domain}api/custom/`：自定义业务（积分展示等）
- `ApiRoutUrl_Medal` → `{domain}api/medal/`：勋章、任务、任务组
- `ApiRoutUrl_Msg2` → `{domain}api/msg2/`：消息中心
- `ApiRootUrl_LiteApp` → `{domain}a/liteapp/api/`：轻应用域（切换账号、退出登录、获取 miniOpenId）
- 直拼域名：`{domain}api/photobonus/`（拍照积分）、`{domain}api/memberight/`（会员权益）、`{domain}api/receiptdiscern/`（小票深度识别）、`{domain}a/p/api/`（扫码积分）、`{domain}api/passport/wx/mp/`（轻 uid）

---

## user/GetUserAndMallcardSetting
- **调用文件**：`views/user/info/index.js`
- **调用方法**：`getuserInfo`
- **所属模块**：账户信息
- **触发时机**：onLoad 时初始化个人中心信息页
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`Mobile`、`Avatar`、`NickName`、`IsChangeAccount`、`IsHasPwd`、`IsAllowChangeMobile`
- **业务用途**：渲染个人中心列表（更新资料/修改密码/更换手机号/绑定手机号/商场简介/关于），决定是否展示切换账号按钮与退出登录文案。

---

## user/GetUser
- **调用文件**：`views/user/info/index.js`、`views/user/changemobile/index.js`
- **调用方法**：`getRealMobile`、`fillCheckMobile`
- **所属模块**：账户信息
- **触发时机**：个人中心已展示更换手机号项时取真实手机号；换手机号页初始化时回显当前手机号
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`Mobile`
- **业务用途**：避免国际号前缀干扰，将脱敏后的真实手机号回填到列表项或换号页输入框。

---

## user/UpdateUser
- **调用文件**：`views/user/nickname/index.js`、`views/user/components/mc-avatar/mc-avatar.js`
- **调用方法**：`submitname`、`sendInfo`
- **所属模块**：账户信息
- **触发时机**：用户修改昵称点击保存；用户更换头像后提交
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ID`(string, 用户ID，昵称页传)
  - `NickName`(string, 昵称)
  - `Avatar`(string, 头像路径，仅 mc-avatar 提交)
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：更新用户昵称或头像后立即返回上一页，并在父页面同步展示新值。

---

## user/UpdateUserPwd
- **调用文件**：`views/user/password/index.js`、`views/user/passwordrest/index.js`
- **调用方法**：`btnClicked`、`submitReset`
- **所属模块**：账户信息
- **触发时机**：已登录用户输入旧/新密码后修改；忘记密码通过手机验证码重置
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Pwd`(string, 新密码)
  - `OldPwd`(string, 旧密码，已登录修改场景)
  - `Mobile`(string, 手机号，重置场景)
  - `VCode`(string, 短信验证码，重置场景)
  - `SMSType`(int, 短信类型，重置场景传 4)
  - `Scene`(int, 场景，重置场景传 2)
  - `NotGraphicVCode`(bool, 已登录修改场景跳过图形验证码)
  - 图形验证码相关字段（重置场景，见 `MallConfig/GetByMallID`）
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：修改成功后 toast 提示并返回上一页或个人中心页。

---

## user/PostUser
- **调用文件**：`views/user/cardinfo/index.js`
- **调用方法**：`submitData`
- **所属模块**：账户信息
- **触发时机**：完善会员资料页点击提交
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `MallCardID`(string, 会员卡ID)
  - `mcSetting`(string, 序列化后的资料字段 JSON)
  - `OauthID`(string, 授权ID，默认空)
  - `DataSource`(int, 数据来源，默认 3)
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：保存用户开卡资料后返回上一页，由调用方重新刷新会员卡信息。

---

## User/WxMinLoginOut
- **调用文件**：`views/user/info/index.js`
- **调用方法**：`confirm`
- **所属模块**：账户信息
- **触发时机**：用户在退出登录确认弹窗点击确认
- **请求参数**：
  - `UserID`(string, 用户ID)
  - `OpenID`(string, 微信 OpenID)
  - `MiniOpenID`(string, 小程序 OpenID)
  - `MallID`(string, 商场ID)
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：清除本地 token/uid/mobile 等登录态后 reLaunch 到个人中心首页。

---

## user/GetMallCard
- **调用文件**：`views/user/point/list/index.js`
- **调用方法**：`checkOBC`
- **所属模块**：会员卡与积分展示
- **触发时机**：积分列表页 onLoad 时校验是否已开卡
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：无具体字段消费，仅以 success/errorCallback 决定走积分流程或跳转开卡页
- **业务用途**：未开卡则跳转到 obc 开卡页，已开卡则继续加载积分提示与历史。

---

## user/GetMallCardInfo
- **调用文件**：`views/user/selfintegral/index.js`
- **调用方法**：`getMallCard`
- **所属模块**：会员卡与积分展示
- **触发时机**：自助积分页 onLoad 后获取会员卡详情
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`CardNo`、`CardPhoto`、`Bonus`、`CardTitle`
- **业务用途**：渲染卡号（每 4 位加空格）、卡面图、积分余额，未开卡（`res.m == 403`）则跳转开卡页。

---

## user/GetUserAndMallCard
- **调用文件**：`views/user/checkin/index/index.js`、`views/user/medal/center/index.js`、`views/user/medal/wall/index.js`、`views/user/right/raiders/index.js`、`views/user/right/privilege/index/index.js`
- **调用方法**：`getUserAndMallCard`、`getUserAndMallCard`、`getUserAndMallCard`、`getUserAndMallCard`、`getUserAndMallCard`
- **所属模块**：会员卡与积分展示（多模块共用）
- **触发时机**：签到页/勋章中心/勋章墙/会员攻略/权益首页初始化时判断是否开卡并取会员信息
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`SyncState`、`Avatar`、`NickName`、`CardTitle`、`MemberCardConfigId`、`MemberCardName`、`NextMemberCardName`
- **业务用途**：`SyncState != 2` 表示未开卡，统一跳转 obc 开卡页；已开卡则取头像/卡名用于头部展示，并在权益页驱动等级进度条计算。

---

## user/MemberBehavior
- **调用文件**：`views/user/point/index/index.js`
- **调用方法**：`getUserMemberBehavior`
- **所属模块**：会员卡与积分展示
- **触发时机**：扫码积分页加载后或未开卡错误回调时
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`Url`
- **业务用途**：返回无卡引导跳转地址，拼接 `redirectUrl` 后赋值给 `noCardGotoUrl`，用于 403 跳转。

---

## Bonus/GetUserExpiredBonus
- **调用文件**：`views/user/point/list/index.js`
- **调用方法**：`getBonusTips`
- **所属模块**：积分历史
- **触发时机**：积分列表页开卡校验通过后
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`ExpiredBounsTips`
- **业务用途**：在积分列表头部展示"即将过期积分"提示文案。

---

## Bonus/GetBonusHistoryList
- **调用文件**：`views/user/point/list/index.js`
- **调用方法**：`getBonusHistoryList`
- **所属模块**：积分历史
- **触发时机**：积分列表首屏及上拉触底加载更多
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PageIndex`(int, 页码，从 1 开始)
  - `PageSize`(int, 每页条数，默认 10)
- **关键字段**：`TelPhone`、`TotalBonusStr`、`GetBonusHistoryList`（含 `Desc`、`BonusType`、`TotalAmount`、`PromotionAmount`）
- **业务用途**：渲染积分历史列表与总积分，分页到达末页时显示"以上为全部"。

---

## User/GetGradeChangeRuleListV2
- **调用文件**：`views/user/right/raiders/index.js`
- **调用方法**：`getGradeChangeRuleList`
- **所属模块**：会员权益攻略
- **触发时机**：攻略页确认已开卡后
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`MCGradeChangeRuleList`（含 `MemberCardPhoto`、`UpgradeListAnd`、`UpgradeListOr`）
- **业务用途**：渲染各会员卡等级的升降级规则文案，区分"完成以下所有条件"与"或者完成以下所有条件"。

---

## User/GetMallCardUpCondition
- **调用文件**：`views/user/right/raiders/index.js`
- **调用方法**：`getMallCardUpCondition`
- **所属模块**：会员权益攻略
- **触发时机**：攻略页取完升降级规则后
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`GradeConditionList`、`GradeConditionListAnd`、`GradingGradeConditionList`、`GradingGradeConditionListAnd`
- **业务用途**：渲染当前等级升级到下一级所需的条件圆环进度条（支持"或/且"两种关系）。

---

## user/user/GetMemberGradeSetting
- **调用文件**：`views/user/right/privilege/index/index.js`
- **调用方法**：`getMemberGradeSetting`
- **所属模块**：会员权益攻略
- **触发时机**：权益首页 onLoad
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`StrategyType`、`StrategyURL`
- **业务用途**：根据策略类型决定"会员攻略"按钮的跳转地址（内置 URL 或后端返回 URL）。

---

## memberight/user/getMemberCardConfigsAndPrivilegeStyle2
- **调用文件**：`views/user/right/privilege/index/index.js`
- **调用方法**：`getMemberRaidersCard`
- **所属模块**：会员权益攻略
- **触发时机**：权益首页 onLoad
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`MemberCardConfigs`、`MemberCardConfigId`、`MemberCardName`、`NextMemberCardName`、`GradeConditionList`、`GradeConditionType`
- **业务用途**：渲染风格 2 会员卡 swiper、当前等级、升级进度条与升级条件文案，并据此调用权益列表接口。

---

## memberight/user/getAvailablePrivileges
- **调用文件**：`views/user/right/privilege/index/index.js`、`views/user/right/privilege/detail/detail.js`
- **调用方法**：`getUserPrivilege`、`getUserPrivilege`
- **所属模块**：会员权益攻略
- **触发时机**：权益首页确定当前会员卡配置后；权益详情页 onLoad 后
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `MemberCardConfigID`(string, 会员卡配置ID，非会员传 0)
- **关键字段**：`bizCode`、`data`（含 `IconUrl`、`SubTitle`、`Content`、`PrivilegeType`、`ThirdPrivilegeUrl`）
- **业务用途**：渲染权益图标网格与权益详情 swiper，未开卡且无权益时不展示标题。

---

## User/GetSelfIntegralGuide
- **调用文件**：`views/user/selfintegral/index.js`、`views/user/selfintegralguide/index.js`
- **调用方法**：`getdata`、`getdata`
- **所属模块**：自助积分
- **触发时机**：自助积分页 onLoad 取扫码/拍照积分类型；积分指南页 onLoad（非 ocr 模式）
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`IsScanBonus`、`IsPhotoBonus`、`IsOpenInvoiceDiscern`、`BonusGuide`
- **业务用途**：决定页面展示扫码/拍照按钮，并渲染积分指南富文本内容。

---

## user/GetConsumeConfig
- **调用文件**：`views/user/selfintegral/index.js`
- **调用方法**：`getConsumeConfig`
- **所属模块**：自助积分
- **触发时机**：自助积分页 onLoad 取扫码积分配置
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`ConsumeDesc`、`ConsumeCenterDesc`、`ConsumeCenterDescURL`
- **业务用途**：解析描述文案中的 `{...}` 占位符，渲染"自助积分指南"跳转链接与文案。

---

## user/GetMallBonusConfig
- **调用文件**：`views/user/selfintegral/index.js`、`views/user/userinfosubmit/index.js`
- **调用方法**：`initBonusData`、`initBonusData`
- **所属模块**：自助积分
- **触发时机**：自助积分页 onLoad；资料提交页 onLoad
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`IsManyPhoto`、`ManyPhotoType`、`ManyPhotoMaxNumber`、`PhotoNumber`、`PosTicketBonusDataList`、`PosTicketBonusBottomDesc`
- **业务用途**：决定多图上传上限、消费金额/时间/商户等动态字段的展示与必填校验。

---

## user/IsUploadUserInfo
- **调用文件**：`views/user/selfintegral/index.js`
- **调用方法**：`isUploadUserInfo`
- **所属模块**：自助积分
- **触发时机**：用户选择小票图片上传完成后
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`res.d`(bool, 是否需要跳转资料页)
- **业务用途**：返回 true 则跳转 UserInfoSubmit 页填写资料；返回 false 则直接调用 `RegisterPosTicket`。

---

## user/RegisterPosTicket
- **调用文件**：`views/user/selfintegral/index.js`、`views/user/userinfosubmit/index.js`、`views/user/components/mc-camera/mc-camera.js`
- **调用方法**：`isUploadUserInfo` 内嵌调用、`submitData`、`submit`
- **所属模块**：自助积分
- **触发时机**：用户上传小票并（如有）填写完资料后提交
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PosTicketPhotoList`(string[], 小票图片路径数组)
  - `ShopID`(string, 商户ID，资料页/相机组件传)
  - `ShopName`(string, 商户名称)
  - `Amount`(string, 消费金额)
  - `TradeTimeStr`(string, 消费时间)
  - `DeviceID`(string, POS 机号)
  - `SerialNo`(string, 交易单号)
  - `Additional1`/`Additional2`(string, 附加字段)
  - `PayType`(string, 支付方式)
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：登记成功跳转 SelfIntegralOK 页，`res.m == 403` 跳转开卡页。

---

## user/GetShopList
- **调用文件**：`views/user/userinfosubmit/index.js`
- **调用方法**：`suggestJS`
- **所属模块**：自助积分
- **触发时机**：用户在商户输入框输入文字时联想搜索
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ShopName`(string, 搜索关键字)
- **关键字段**：`ID`、`Name`、`BlockName`、`FloorName`、`DoorNo`、`SubCommercialTypeName`
- **业务用途**：渲染商户下拉联想列表，用户选中后填入 `selectShopdata` 并参与 `RegisterPosTicket` 提交。

---

## user/GetReceiptShopList
- **调用文件**：`views/user/components/mc-camera/mc-camera.js`
- **调用方法**：`getShopList`
- **所属模块**：自助积分
- **触发时机**：拍照积分识别完成后用户手动选择商户时
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ShopName`(string, 搜索关键字)
- **关键字段**：`ReceiptShopBonusType`、`ID`、`Name`
- **业务用途**：根据 `ReceiptShopBonusType`（1 自动审核、2/3 人工审核、4 服务台、5 扫码、6 不参与）控制商户可选项与提示文案。

---

## user/GetRVShopRuleConfig
- **调用文件**：`views/user/components/mc-camera/mc-camera.js`
- **调用方法**：`getShopRule`
- **所属模块**：自助积分
- **触发时机**：用户点击商户查看积分规则
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ShopID`(string, 商户ID)
- **关键字段**：`BonusRuleGuideDefinition`、`ShopTicketGuideList`
- **业务用途**：弹窗展示该商户的积分规则说明与图片指引列表。

---

## user/GetRVMallRuleConfig
- **调用文件**：`views/user/components/mc-camera/mc-camera.js`
- **调用方法**：`getMallRule`
- **所属模块**：自助积分
- **触发时机**：相机组件初始化时
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`IsPrevSelectShop`、`IsSupplementVoucherPic`、`SupplementVoucherGuide`、`IsSkipConfirmPage`
- **业务用途**：决定是否需要预先选择商户、是否补充凭证图、是否跳过确认页直接提交。

---

## user/RegisterPosTicketAutoV2
- **调用文件**：`views/user/components/mc-camera/mc-camera.js`
- **调用方法**：`submitAIresult`、`submitAIresult`（自动与人工两条路径）
- **所属模块**：自助积分
- **触发时机**：拍照识别成功且无需用户确认时自动提交；用户确认后提交
- **请求参数**：
  - `MallID`(string, 商场ID，可能是识别出的 OcrMallID)
  - `CheckCode`(string, 小票校验码)
  - `IsInvoiceAutomaticPass`(bool, 是否自动审核通过)
  - `PosTicketPhotoList`(string[], 小票图片路径数组)
  - `PosTicketPhoto`(string, 补充凭证图，可选)
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：自动审核通过则提示"系统将自动为您完成积分"，否则展示后端返回的错误文案与状态码。

---

## Mall/Get
- **调用文件**：`views/user/selfintegral/index.js`、`views/user/components/mc-ocr/mc-ocr.js`、`views/user/checkin/index/index.js`
- **调用方法**：`getMallRule`、`getMallRule`、`getMallSetting`
- **所属模块**：自助积分/签到（多模块共用）
- **触发时机**：自助积分页/OCR 组件初始化；签到页获取商场坐标用于位置校验
- **请求参数**：
  - `ID`(string, 商场ID)
- **关键字段**：`Name`、`Logo`、`Location`
- **业务用途**：渲染商场名称与 Logo 头部，签到页用 `Location` 判断用户是否在可签到范围内。

---

## user/GetPosTicketBonusListAll
- **调用文件**：`views/user/applyrecord/index.js`
- **调用方法**：`handleData`
- **所属模块**：积分申请记录
- **触发时机**：申请记录页 V1 流程下首屏与加载更多
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PageIndex`(int, 页码)
  - `PageSize`(int, 每页条数)
- **关键字段**：列表项含小票图片、商户、金额、状态等
- **业务用途**：V1 版本渲染申请记录列表，到达末页时显示"以上为全部"。

---

## user/ApplyRecordDetals
- **调用文件**：`views/user/applyrecorddetals/index.js`
- **调用方法**：`getdata`
- **所属模块**：积分申请记录
- **触发时机**：申请记录详情页 onLoad（V1 流程）
- **请求参数**：
  - `id`(string, 申请记录ID)
- **关键字段**：`CreateTime`、`PosTicketPhotoList`
- **业务用途**：渲染申请记录详情与小票图片预览，无数据时返回列表页。

---

## user/ApplyRecordRevoke
- **调用文件**：`views/user/applyrecorddetals/index.js`
- **调用方法**：`revoke`
- **所属模块**：积分申请记录
- **触发时机**：用户在详情页点击撤销上传并确认
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `id`(string, 申请记录ID)
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：撤销成功后 toast 提示并返回上一页。

---

## photobonus/Ticket/GetBonusVersion
- **调用文件**：`views/user/applyrecord/index.js`、`views/user/selfintegral/index.js`
- **调用方法**：`getVersion`、`getVersion`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：申请记录页 onLoad；自助积分页 onLoad
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`bizCode`、`data`（值为 `V1` 或 `V2`）
- **业务用途**：判定走 V1（GetPosTicketBonusListAll）还是 V2（Ticket/GetList）流程，并决定规则页与详情页的接口分支。

---

## photobonus/Ticket/GetList
- **调用文件**：`views/user/applyrecord/index.js`
- **调用方法**：`getdata`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：V2 流程下申请记录页首屏与加载更多
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `pageIndex`(int, 页码)
  - `pageSize`(int, 每页条数)
  - `lastId`(string, 上一页最后一条记录ID)
- **关键字段**：`receiptInfo`、`shopInfo`、`shopLogo`、`orderNo`、`submitTime`、`identifyStatus`、`consumeStatus`
- **业务用途**：V2 版本渲染申请记录列表，包含识别与积分两阶段状态。

---

## photobonus/Ticket/GetDetail
- **调用文件**：`views/user/applyrecorddetals/index.js`
- **调用方法**：`getOcrData`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：申请记录详情页 onLoad（V2 流程）
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `orderNo`(string, 订单号)
- **关键字段**：`billPhotoInfoList`、`identifyStatus`、`consumeStatus`、`consumeMessage`、`receiptInfo`、`riskSiftInfoDto`、`reviseInfoDto`
- **业务用途**：渲染小票图片旋转预览、识别状态、积分状态、风控与修正信息。

---

## photobonus/Ticket/GetBonusRuleContent
- **调用文件**：`views/user/selfintegralguide/index.js`
- **调用方法**：`getBonusRules`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：积分指南页 ocr=2 模式 onLoad
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`data`(string, 富文本规则内容)
- **业务用途**：渲染 V2 拍照积分规则富文本。

---

## photobonus/Ticket/GetCashPoolMoney
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`、`views/user/components/mc-ocr-mini/mc-ocr.js`
- **调用方法**：`checkAct`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：OCR 组件打开前校验活动是否有效
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`bizCode`、`data`(bool, 是否有活动)
- **业务用途**：`bizCode === 6000` 提示系统异常；`data` 为 false 提示活动已结束并 2 秒后返回上一页。

---

## photobonus/ticket/risk/check
- **调用文件**：`views/user/components/mc-ocr-mini/mc-ocr.js`
- **调用方法**：`checkRisk`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：mini OCR 组件 `openEric` 时与 `checkAct` 并发调用
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`bizCode`、`data`(bool, 是否通过风控)、`msg`
- **业务用途**：风控未通过则 toast 提示失败原因 3 秒，阻止后续拍照流程。

---

## photobonus/Ticket/getPhotoRotateAngle
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`
- **调用方法**：`modelCheck`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：用户拍照完成后进入识别前
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `receiptImgUrl`(string, 小票图片地址)
- **关键字段**：`rotationAngle`、`rotationWithExif`
- **业务用途**：根据 EXIF 与算法旋转角度展示"请旋转小票"确认页，用户确认后再调用 `v2/Ticket/Recognize`。

---

## photobonus/v2/Ticket/Recognize
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`
- **调用方法**：`identify`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：用户确认旋转角度后或自动识别路径触发
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `receiptImgUrl`(string, 小票图片地址)
  - `rotateAngle`(int, 算法旋转角度)
  - `manualRotateAngle`(int, 用户手动旋转角度)
  - `batchNo`(string, 批次号)
  - `serialNo`(int, 序号)
- **关键字段**：`orderNo`、`batchNo`、`shopList`、`allShopList`、`amount`、`consumptionTime`
- **业务用途**：发起 V2 识别，成功后进入商户选择/确认页或直接调用 `getRecognizeResult` 拉取识别结果。

---

## photobonus/Ticket/getRecognizeResult
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`
- **调用方法**：`getRecognizeResult`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：识别接口返回 orderNo 后轮询
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `orderNo`(string, 订单号)
- **关键字段**：`shopInfo`、`shopReceiptImgUrl`
- **业务用途**：取识别后的商户小票图，用于用户在确认页查看匹配结果。

---

## photobonus/v2/ticket/confirm
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`
- **调用方法**：`handleSubmitShop`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：用户在多商户列表中选中后点击确认
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `batchNo`(string, 批次号)
  - `serialNo`(int, 序号)
  - `orderNo`(string, 订单号)
  - `shopId`(string, 商户ID)
- **关键字段**：`orderNo`、`batchNo`
- **业务用途**：确认商户后再次拉取识别结果，进入提交环节。

---

## photobonus/v2/Ticket/Submit
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`
- **调用方法**：`handleSubmit`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：用户在确认页点击提交
- **请求参数**：
  - `amount`(string, 金额)
  - `consumptionTime`(string, 消费时间)
  - `orderNo`(string, 订单号)
  - `ticketImageUrl`(string, 小票图片地址)
  - `shopID`(string, 商户ID)
  - `mallId`(string, 商场ID)
- **关键字段**：`bizCode`、`data.manualIdentify`、`data.failureReason`
- **业务用途**：`manualIdentify` 为 true 转人工审核；否则跳转 SelfIntegralOK 页并附带 orderNo。

---

## photobonus/Ticket/CheckOpenAutoBonusPoint
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`
- **调用方法**：`getAutoPoints`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：识别数据中包含商户列表时
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `platformType`(int, 平台类型，传 2)
  - `shopId`(string, 商户ID)
- **关键字段**：`status`(int, 1 表示开启自动积分)
- **业务用途**：决定提交后是否走自动通过流程，赋值给 `isOpenAutoPoint`。

---

## photobonus/Ticket/SubmitReview
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`
- **调用方法**：`handleHumanSubmit`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：用户在商户错误修正弹窗中提交人工审核
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `amountMark`(string, 用户标记的金额)
  - `consumptionTimeMark`(string, 用户标记的消费时间)
  - `merchantMark`(string, 用户标记的商户ID)
  - `mallTicket`(bool, 是否商场小票)
  - `orderNo`(string, 订单号)
- **关键字段**：`bizCode`、`msg`
- **业务用途**：提交人工审核结果并展示后端返回的状态文案。

---

## photobonus/electronicBill/recognize
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`
- **调用方法**：`identifyEric`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：用户选择电子小票识别流程
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `receiptImgUrl`(string, 电子小票图片地址)
- **关键字段**：电子小票识别结果数据
- **业务用途**：识别电子小票后进入提交环节。

---

## photobonus/electronicBill/submit
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`
- **调用方法**：`handleEricSubmit`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：电子小票识别成功后用户点击提交
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `orderNo`(string, 电子小票订单号)
- **关键字段**：`bizCode`、`msg`
- **业务用途**：提交电子小票积分申请并展示后端返回的状态文案。

---

## photobonus/Ticket/ReviewSuccess
- **调用文件**：`views/user/components/mc-ocr/mc-ocr.js`、`views/user/selfintegralok/index.js`
- **调用方法**：`handleBonus`、`handleBonus`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：半屏弹窗中展示积分结果；SelfIntegralOK 页带 orderNo 进入
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `orderNo`(string, 订单号)
- **关键字段**：`avatar`、`consumptionTime`、积分结果信息
- **业务用途**：在成功页/半屏弹窗展示积分到账详情，含头像与消费时间。

---

## photobonus/config/mall
- **调用文件**：`views/user/selfintegral/index.js`、`views/user/selfintegralidentify/index.js`
- **调用方法**：`getdata` 内嵌调用、`getdata`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：自助积分页/拍照积分识别页 onLoad
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`whiteBillTypeList`、`enableDoubleConfirm`、`enableBonusRule`、`customerServicePhoneCheck`、`customerServiceType`、`customerServicePhone`、`onlineCustomerService`、`enableElectronicBill`、`enableElectronicBillIntercept`、`electronicBillInterceptSubmitContent`、`electronicBillInterceptOnlyRemindContent`、`electronicBillRule`
- **业务用途**：渲染白名单票据类型、客服联系方式、电子小票拦截规则与文案，驱动 OCR 组件行为。

---

## receiptdiscernV2/receiptdiscernV2
- **调用文件**：`views/user/components/mc-camera/mc-camera.js`
- **调用方法**：`isUploadUserInfo`
- **所属模块**：拍照积分（OCR 全流程）
- **触发时机**：用户拍照后进入识别流程
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ImageUrl`(string, 小票图片地址)
- **关键字段**：`OcrMallID`、`OcrDataList`（含 shop/money/date 三类条目）、`CheckCode`
- **业务用途**：返回 `status4/5/6/7` 等状态码决定后续路径（识别失败、金额过大、超时、商户不参与等）。

---

## a/p/api/Consume/Verify
- **调用文件**：`views/user/pointobtain/index.js`
- **调用方法**：`consumeVerify`
- **所属模块**：扫码积分
- **触发时机**：扫码积分页 onLoad 后立即校验二维码
- **请求参数**：
  - 透传扫码结果的所有 options（除 pageUrl）
- **关键字段**：`State`、`JumpUrl`、`ID`
- **业务用途**：State 为 3/4/7/8/9/10 直接跳转 pointresult 页；其他状态停留在 pointobtain 页等待用户点击领取。

---

## a/p/api/Consume/GetBonus
- **调用文件**：`views/user/pointobtain/index.js`、`views/user/pointresult/index.js`
- **调用方法**：`getBonus`、`getBonus`
- **所属模块**：扫码积分
- **触发时机**：用户在 pointobtain 点击领取；pointresult 重试按钮
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PprID`(string, 积分申请ID)
- **关键字段**：`State`、`ID`
- **业务用途**：根据 State 跳转 pointresult 显示对应成功/失败文案，失败时携带 errMsg。

---

## user/GetCodeForChangeMobile
- **调用文件**：`views/user/changemobile/index.js`
- **调用方法**：`sendOldMobileCode`
- **所属模块**：换手机号
- **触发时机**：用户在原手机号步骤点击获取验证码
- **请求参数**：
  - `Mobile`(string, 原手机号，带国际区号)
  - `MallID`(string, 商场ID)
  - `SMSType`(int, 短信类型，传 7)
  - `Scene`(int, 场景，传 3)
  - 图形验证码参数（GraphicVCodeType/GraphicType/Keyword/GraphicVCode 或 VerifySlideTokenCRequest）
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：触发 60 秒倒计时，失败时 toast 错误文案。

---

## user/CheckCodeForChangeMobile
- **调用文件**：`views/user/changemobile/index.js`
- **调用方法**：`checkCode`
- **所属模块**：换手机号
- **触发时机**：用户输入原手机号验证码后点击下一步
- **请求参数**：
  - `Mobile`(string, 原手机号)
  - `MallID`(string, 商场ID)
  - `SMSType`(int, 传 7)
  - `VCode`(string, 短信验证码)
  - `Scene`(int, 传 3)
  - 图形验证码参数
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：校验通过后进入新手机号输入步骤，清空倒计时。

---

## user/CheckChangeMobileForSendCode
- **调用文件**：`views/user/changemobile/index.js`
- **调用方法**：`sendNewMobileCode`
- **所属模块**：换手机号
- **触发时机**：用户输入新手机号后点击获取验证码
- **请求参数**：
  - `Mobile`(string, 新手机号，带国际区号)
  - `MallID`(string, 商场ID)
  - `SMSType`(int, 传 7)
  - `Scene`(int, 传 3)
  - 图形验证码参数
- **关键字段**：`IsMobileHas`、`IsSendCode`
- **业务用途**：手机号已存在则提示更换，否则启动 60 秒倒计时。

---

## user/CheckChangeMobileForCheckCode
- **调用文件**：`views/user/changemobile/index.js`
- **调用方法**：`submitTel`
- **所属模块**：换手机号
- **触发时机**：用户输入新手机号验证码后点击确认修改
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Mobile`(string, 新手机号)
  - `VCode`(string, 短信验证码)
  - `SMSType`(int, 传 7)
  - `Scene`(int, 传 3)
  - 图形验证码参数
- **关键字段**：`IsMobileHas`、`IsCodeSuccess`
- **业务用途**：校验通过则更新本地手机号 cookie 并跳转回调页，否则提示验证码错误。

---

## User/GetCode
- **调用文件**：`views/user/passwordrest/index.js`、`views/user/components/mc-getmobile/mc-getmobile.js`
- **调用方法**：`sendMessage`、`sendMessage`
- **所属模块**：换手机号与绑定（多模块共用）
- **触发时机**：重置密码页点击获取验证码；绑定手机号组件点击获取验证码
- **请求参数**：
  - `Mobile`(string, 手机号)
  - `MallID`(string, 商场ID)
  - `SMSType`(int, 短信类型，重置密码传 4、绑定传 5)
  - `Scene`(int, 场景，重置传 2、绑定传 1)
  - 图形验证码参数
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：发送验证码后启动 60 秒倒计时，错误码 332 提示图形验证码失效。

---

## MallConfig/GetByMallID
- **调用文件**：`views/user/passwordrest/index.js`、`views/user/changemobile/index.js`、`views/user/components/mc-getmobile/mc-getmobile.js`
- **调用方法**：`fillPasswordRest`、`getInternationalMobileCode`、`getMallConfig`
- **所属模块**：换手机号与绑定（多模块共用）
- **触发时机**：重置密码页 onLoad；换手机号页 onLoad；获取手机号组件初始化
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`IsRegVerifiCode`、`IsInternationalMobileNumber`、`InternationalMobileCodeList`
- **业务用途**：决定是否启用图形验证码、是否展示国际区号选择器。

---

## user/user/BindMobileV2
- **调用文件**：`views/user/user/bindmobile/bindmobile.js`
- **调用方法**：`bindMobile`（type === 'outh' 路径）
- **所属模块**：换手机号与绑定
- **触发时机**：用户在小程序授权获取手机号后绑定
- **请求参数**：
  - `AuthCode`(string, 授权码)
  - `SNSType`(int, 传 3)
  - `MallID`(string, 商场ID)
  - `MiniAppID`(string, 小程序 AppID)
  - `Code`(string, 微信 code)
  - `EncryptedData`(string, 加密数据)
  - `Iv`(string, 加密向量)
- **关键字段**：`IsBindSucess`、`Mobile`
- **业务用途**：绑定成功写入手机号 cookie，按 `type`（identity/obc/默认）跳转不同回调页。

---

## user/user/CheckAndBindMobileV2
- **调用文件**：`views/user/user/bindmobile/bindmobile.js`
- **调用方法**：`bindMobile`（非 outh 路径）
- **所属模块**：换手机号与绑定
- **触发时机**：用户手动输入手机号与验证码后绑定
- **请求参数**：
  - `Mobile`(string, 手机号)
  - `MallID`(string, 商场ID)
  - `SNSType`(int, 传 3)
  - `SMSType`(int, 传 5)
  - `VCode`(string, 短信验证码)
  - `Scene`(int, 传 1)
  - `AuthCode`(string, 授权码)
  - `InternationalMobileCode`(string, 国际区号)
  - 图形验证码参数
- **关键字段**：`IsBindSucess`、`Mobile`
- **业务用途**：与 `BindMobileV2` 一致，区别在于走手动输入路径。

---

## LiteAppChangeAccount (identitys/ChangeAccount)
- **调用文件**：`views/user/user/changeaccount/changeaccount.js`
- **调用方法**：`submit`
- **所属模块**：换手机号与绑定
- **触发时机**：用户在切换账号页输入新手机号与验证码后提交
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `CurMobile`(string, 当前手机号)
  - `Mobile`(string, 新手机号)
  - `WeChatMiniProgramOpenID`(string, 小程序 OpenID)
  - `WeChatOpenID`(string, 微信 OpenID)
  - `SMSType`(int, 传 8)
  - `VCode`(string, 短信验证码)
  - `AppID`(string, 小程序 AppID)
  - `Code`(string, 微信 code)
  - `InternationalMobileCode`(string, 国际区号)
  - `EncryptedData`(string, 加密数据)
  - `Iv`(string, 加密向量)
- **关键字段**：`Token`、`ProjectType`、`UID`、`Mobile`
- **业务用途**：切换账号后更新本地 token/uid/mobile/openid，reLaunch 到回调页。错误码 314/327 分别提示"是当前账号手机号"/"未注册账号"。

---

## mallcardsetting/GetMallCardSettingAndMallConfig
- **调用文件**：`views/user/changemobile/index.js`
- **调用方法**：`getMallCardSetting`
- **所属模块**：换手机号
- **触发时机**：换手机号页 onLoad
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`IsAllowChangeMobile`、`IsRegVerifiCode`
- **业务用途**：不支持更换手机号则 toast 提示并返回；否则继续拉取当前手机号与图形验证码开关。

---

## MallCardSetting/GetForOpenCard
- **调用文件**：`views/user/obc/index/index.js`、`views/user/components/mc-getmobile/mc-getmobile.js`、`views/user/obc/success/success.js`
- **调用方法**：`getMallCardSetting`、`getMallCardSetting`、`getForOpenCard`
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：开卡页 onLoad；获取手机号组件初始化；开卡成功页 onShow
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `SNSType`(int, 应用平台类型，cardinfo 传 0)
- **关键字段**：`HaveAppPassword`、`IsThirdCRM`、`IsOpenCard`、`IsBindCard`、`RequiredFieldsList`、`BindCardFieldsList`、`IsRegVerifiCode`、`IsRegisterOpenCard`、`OpenSuccsessTip`、`RegisterSuccessTip`
- **业务用途**：驱动开卡表单字段渲染、是否需要密码、是否第三方 CRM；成功页据此展示开通提示文案。

---

## UserGetMallMemberCardSetting (mallcardsetting/GetForMemberCard)
- **调用文件**：`views/user/cardinfo/index.js`
- **调用方法**：`bindCardFieldsList`
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：完善会员资料页 onLoad 后取开卡字段配置
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `SNSType`(int, 应用平台类型)
- **关键字段**：`MallCardID`、`RequiredFieldsList`（含单选/多选/下拉/日期/复选框字段）
- **业务用途**：渲染资料页动态表单字段并校验必填，提交时通过 `user/PostUser` 保存。

---

## MallCard/GetThirdList
- **调用文件**：`views/user/obc/index/card.js`
- **调用方法**：`getCardList`
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：开卡页确认流程进入"是否已有线下卡"查询
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Mobile`(string, 用户手机号)
  - `BindSearchType`(int, 传 1)
  - `UserInfo`(object, 用户资料)
- **关键字段**：`ThirdCardList`（含 `CardPhoto`、`CardNo`、`RefID`）、`OVList`
- **业务用途**：返回线下卡列表时进入"选卡"流程，否则按新用户走普通开卡/绑卡。

---

## Agreement/UserAgreementConfirm
- **调用文件**：`views/user/obc/index/card.js`
- **调用方法**：`acceptCurrentAgreement`
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：用户确认协议后（agreementShowType 为 2 或 3）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `UserID`(string, 用户ID)
  - `IsConfirmationCustomAgreement`(bool, 是否自定义协议)
  - `CustomAgreementIDList`(int[], 自定义协议ID列表)
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：记录用户协议确认状态，开卡成功后回调触发。

---

## user/OpenOrBindCard
- **调用文件**：`views/user/obc/index/card.js`、`views/user/obc/password/password.js`
- **调用方法**：`classic.openOrBindCard`、`btnClicked`（密码页提交）
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：经典开卡/绑卡提交；需密码时密码页提交
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Mobile`(string, 手机号)
  - `mcSetting`(string, 资料字段 JSON)
  - `SNSType`(int, 传 3)
  - `RefID`(string, 第三方卡 RefID)
  - `DataSource`(int, 传 11)
  - `InvitedUID`(string, 邀请人ID)
  - `UnionID`(string, 微信 UnionID)
  - `BusinessSourceID`/`BusinessSourceData`(string, 业务来源)
  - `MiniOpenID`(string, 小程序 OpenID)
  - `IsHavePwd`(bool, 是否含密码)
  - `Pwd`(string, 密码，密码页传)
- **关键字段**：`Token`、`ProjectType`、`UID`
- **业务用途**：开卡/绑卡成功后写入登录态 cookie，跳转 success 页或回调页；`res.m == 307` 提示已是会员。

---

## user/CheckMallCard
- **调用文件**：`views/user/obc/index/card.js`
- **调用方法**：`checkMallCard`
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：开卡/绑卡提交前的前置校验
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Mobile`(string, 手机号)
  - `mcSetting`(string, 资料字段 JSON)
- **关键字段**：无业务返回字段，仅以 success/errorCallback 决定是否继续走 `openOrBindCard`
- **业务用途**：避免下一环节提交显示资料不完整，校验失败则阻止后续开卡。

---

## user/ChangeCard
- **调用文件**：`views/user/obc/index/card.js`
- **调用方法**：`classic.chooseCard`
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：用户在线下卡列表中选择某张卡后
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `SNSType`(int, 传 3)
  - `mcSetting`(string, 资料字段 JSON)
  - `RefID`(string, 第三方卡 RefID)
  - `DataSource`(int, 传 11)
  - `InvitedUID`(string, 邀请人ID)
- **关键字段**：`Token`、`ProjectType`、`UID`
- **业务用途**：选卡成功后写入登录态 cookie，reLaunch 到回调页或个人中心。

---

## WeixinMember/OpenOrBindCardV2
- **调用文件**：`views/user/obc/index/card.js`
- **调用方法**：`wxcard.openCard`
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：用户选择微信会员卡路径开卡
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `MiniAuthCode`(string, 小程序授权码)
  - `MiniAppID`(string, 小程序 AppID)
  - `userInfo`(object, 用户资料)
  - `SNSType`(int, 传 3)
  - `InvitedUID`(string, 邀请人ID)
  - `DataSource`(int, 传 11)
  - `BusinessSourceID`/`BusinessSourceData`(string, 业务来源)
  - `LightUID`(string, 轻应用 uid)
- **关键字段**：`Token`、`ProjectType`、`UID`
- **业务用途**：微信会员卡开卡成功后写入登录态 cookie，确认协议并跳转 success 页。

---

## WeixinMember/GetOpenCardStatus
- **调用文件**：`views/user/obc/success/success.js`
- **调用方法**：`getOpenCardStatus`
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：开卡成功页（支付宝/微信卡路径）onShow 后轮询
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `OpenID`(string, 小程序 OpenID)
  - `UID`(string, 用户ID)
- **关键字段**：`IsMember`、`SyncState`（0 不存在、1 处理中、2 成功、3 失败）
- **业务用途**：异步开卡状态轮询，成功跳转个人中心，超时或失败展示失败状态。

---

## user/GetUserGiftPackage
- **调用文件**：`views/user/obc/success/success.js`
- **调用方法**：`getUserGiftPackage`
- **所属模块**：开卡/绑卡（OBC）
- **触发时机**：开卡成功页 onShow 后每 2 秒轮询新人礼包
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `GiftPackageType`(int, 传 1)
- **关键字段**：`IsGet`、`GiftPackageRefID`
- **业务用途**：检测到未领取的新人礼包时弹窗，点击跳转礼包详情页。

---

## medal/isInBlackList
- **调用文件**：`views/user/medal/center/index.js`、`views/user/medal/wall/index.js`、`views/user/medal/detail/index.js`
- **调用方法**：`getIsInBlackList`、`getIsInBlackList`、`getIsInBlackList`
- **所属模块**：勋章中心
- **触发时机**：勋章中心/勋章墙/勋章详情页 onLoad
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`res.d`(bool, 是否在黑名单)
- **业务用途**：在黑名单则展示空状态，否则继续拉取基础配置与勋章列表。

---

## medal/getBasicConfig
- **调用文件**：`views/user/medal/center/index.js`、`views/user/medal/wall/index.js`、`views/user/medal/detail/index.js`
- **调用方法**：`getBasicConfig`、`getBasicConfig`、`getBasicConfig`
- **所属模块**：勋章中心
- **触发时机**：通过黑名单校验后
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`skinType`、`background`、`missionDisplayForm`、`scrollPhotos`
- **业务用途**：渲染勋章页皮肤风格、背景图、任务展示形式。

---

## medal/getMedalDetail
- **调用文件**：`views/user/medal/detail/index.js`
- **调用方法**：`getDetail`
- **所属模块**：勋章中心
- **触发时机**：勋章详情页进入指定勋章ID时
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `medalId`(string, 勋章ID)
- **关键字段**：`medalDescImg`、`shareBanner`、`missionList`、`meadalLevels`
- **业务用途**：渲染勋章详情头图、任务列表与等级 swiper。

---

## medal/getWinCountByUserID
- **调用文件**：`views/user/medal/center/index.js`、`views/user/medal/wall/index.js`
- **调用方法**：`getWinCount`、`getWinCount`
- **所属模块**：勋章中心
- **触发时机**：通过黑名单校验后
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`winCount`(int, 累计获得勋章数)
- **业务用途**：展示"已获得 X 个勋章"统计。

---

## medal/getEffectiveMedalCount
- **调用文件**：`views/user/medal/center/index.js`
- **调用方法**：`getMedalList`（实为获取有效勋章总数）
- **所属模块**：勋章中心
- **触发时机**：通过黑名单校验后
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`count`(int, 有效勋章数)
- **业务用途**：展示当前有效勋章数。

---

## medal/getWinListByUserID
- **调用文件**：`views/user/medal/center/index.js`
- **调用方法**：`getWinList`
- **所属模块**：勋章中心
- **触发时机**：通过黑名单校验后
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：勋章列表项含 `photo`、`name`、`level`
- **业务用途**：渲染勋章中心头部已获得勋章横向列表。

---

## medalClassify/getListByUserID
- **调用文件**：`views/user/medal/wall/index.js`
- **调用方法**：`getList`
- **所属模块**：勋章中心
- **触发时机**：通过黑名单校验后
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`medalClassifyId`、`logo`、`background`、`backgroundColor`、`userWinCount`
- **业务用途**：渲染勋章墙分类 tab 与各分类下勋章列表。

---

## medalClassify/getListByClassifyId
- **调用文件**：`views/user/medal/detail/index.js`
- **调用方法**：`getDetailList`
- **所属模块**：勋章中心
- **触发时机**：勋章详情页指定了分类ID时
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `classifyId`(string, 分类ID)
- **关键字段**：勋章列表项含 `medalDescImg`、`shareBanner`、`missionList`
- **业务用途**：渲染同分类下勋章 swiper，便于左右切换查看详情。

---

## mission/getFinishCountByUserID
- **调用文件**：`views/user/medal/center/index.js`
- **调用方法**：`getFinishCount`
- **所属模块**：勋章中心
- **触发时机**：通过黑名单校验后
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`finishCount`(int, 已完成任务数)
- **业务用途**：展示"累计完成 X 个任务"统计。

---

## missionGroup/getListByUserID
- **调用文件**：`views/user/medal/center/index.js`
- **调用方法**：`getList`
- **所属模块**：勋章中心
- **触发时机**：通过黑名单校验后
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`missionGroupID`、`missionGroupIcon`、`missionList`（含 `missionStatus`、`targetCount`、`progressCount`、`photo`）
- **业务用途**：渲染任务组列表与任务进度，区分分组/未分组两种模式。

---

## mission/receivePrize
- **调用文件**：`views/user/medal/center/index.js`、`views/user/medal/detail/index.js`
- **调用方法**：`receivePrize`、`receivePrize`
- **所属模块**：勋章中心
- **触发时机**：用户点击"领取奖励"按钮
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `missionId`(string, 任务ID)
- **关键字段**：`res.d`(bool, 是否领取成功)
- **业务用途**：成功则弹窗"奖励领取成功"，失败则提示"奖励已发放完"。

---

## Checkin/FollowStatusForWecom
- **调用文件**：`views/user/checkin/index/index.js`
- **调用方法**：`getIsFollowWecom`
- **所属模块**：签到
- **触发时机**：签到页初始化时检查企微关注状态
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `IsCheckMemberCard`(bool, 是否校验会员卡)
- **关键字段**：`IsFollowedUserForWecom`
- **业务用途**：决定是否展示企微引导弹窗。

---

## user/CheckinBefore
- **调用文件**：`views/user/checkin/index/index.js`
- **调用方法**：`getIsOpencheckin`
- **所属模块**：签到
- **触发时机**：签到页 onShow 后立即检查签到开关
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `IsCheckMemberCard`(bool, 是否校验会员卡)
- **关键字段**：错误码 2054 走 groupCheck、2058 触发会员卡弹窗、2000 关闭签到
- **业务用途**：判断是否开启签到与会员卡校验，未开卡则跳转 obc 页。

---

## User/GetCheckinRuleSummary
- **调用文件**：`views/user/checkin/index/index.js`
- **调用方法**：`getcheckRewards`
- **所属模块**：签到
- **触发时机**：签到初始化时取签到奖励预览
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`RuleList`（含 `CheckinDay`、`RewardType`、`Content`）
- **业务用途**：渲染签到日历奖励预览。

---

## User/GetUserCheckInList
- **调用文件**：`views/user/checkin/index/index.js`
- **调用方法**：`getcheckdata`
- **所属模块**：签到
- **触发时机**：签到页开卡校验通过后
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `UserID`(int, 用户ID)
- **关键字段**：列表项含 `CheckInTime`
- **业务用途**：将历史签到日期格式化后传给日历组件高亮显示。

---

## User/CheckinV2
- **调用文件**：`views/user/checkin/index/index.js`
- **调用方法**：`checkin`
- **所属模块**：签到
- **触发时机**：用户点击签到按钮
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Longitude`(string, 经度)
  - `Latitude`(string, 纬度)
  - `InMall`(int, 是否在商场内，2 表示在，0 不校验)
- **关键字段**：`RewardType`、`TranID`、`PutInID`、`Content`、`LotteryCount`、`LotteryID`、`Desc`、`IsGiveSucess`、`GetCouponResponse`
- **业务用途**：根据 RewardType 弹出积分/券/抽奖奖励弹窗，无论成功失败都刷新签到详情与奖励列表。

---

## User/GetCheckinDetail
- **调用文件**：`views/user/checkin/index/index.js`
- **调用方法**：`getCheckinDetail`
- **所属模块**：签到
- **触发时机**：签到完成后、onShow 初始化时
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`CheckinBonusSum`、`ContinueDay`
- **业务用途**：展示连续签到天数与签到总积分。

---

## User/GetRewardList
- **调用文件**：`views/user/checkin/index/index.js`、`views/user/checkin/list/index.js`
- **调用方法**：`couponList`、`getcounponlist`
- **所属模块**：签到
- **触发时机**：签到完成后；签到奖励列表页首屏与加载更多
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `pageIndex`(int, 页码)
  - `pageSize`(int, 每页条数)
  - `RewardType`(int, 奖励类型，list 页支持筛选)
  - `LotteryVersion`(int, 传 0)
  - `LotteryUrl`(string, 可为 null)
- **关键字段**：`CheckinDateString`、`RewardType`、`TranID`、`PutOnID`、`Name`、`SubTitle`、`IconTypeName`、`LotteryID`、`LotteryUrl`
- **业务用途**：渲染签到奖励列表，根据 RewardType 区分积分/券/抽奖，并提供跳转券或抽奖的入口。

---

## User/GetCoupon
- **调用文件**：`views/user/checkin/index/index.js`、`views/user/checkin/list/index.js`
- **调用方法**：`getcoupon`、`getcoupon`
- **所属模块**：签到
- **触发时机**：用户点击领取签到奖励中的券
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `TranID`(string, 签到交易ID)
  - `PutOnID`(string, 投放ID)
  - `IsFromWX`(bool, 是否来自微信，传 false)
- **关键字段**：`res.m == 1` 表示领券成功
- **业务用途**：领券成功后重新触发签到或刷新列表，失败时 toast 错误码。

---

## Checkin/GetCheckinRuleBasicInfo
- **调用文件**：`views/user/checkin/index/index.js`
- **调用方法**：`getCheckinType`
- **所属模块**：签到
- **触发时机**：签到页初始化时
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`CheckinRewardRuleType`、`IsOpenCheckinForPosition`、`PositionAreaLimit`、`IsOpenCheckinForWecom`、`WecomConfigInfo`
- **业务用途**：决定签到类型文案（连续/累计）、是否启用位置校验、是否启用企微，并生成企微二维码配置。

---

## User/GetCheckinRuleList
- **调用文件**：`views/user/checkin/rule/index.js`
- **调用方法**：`getrulerlist`
- **所属模块**：签到
- **触发时机**：签到规则页 onLoad
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`CheckinRuleDescribe`、`CheckinRewardRuleList`（含 `Num`）
- **业务用途**：优先渲染富文本规则描述，否则渲染默认奖励规则表格。

---

## notifyMessage/getMessageList
- **调用文件**：`views/user/message/index/index.js`
- **调用方法**：`getList`
- **所属模块**：消息中心
- **触发时机**：消息列表页首屏与上拉触底
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `lastId`(string, 上一页最后一条消息ID)
  - `pageSize`(int, 每页条数)
- **关键字段**：`messageId`、`title`、`summary`、`content`、`sendTime`、`isUnRead`、`msgType`、`url`
- **业务用途**：渲染消息列表并维护已读状态，进入详情页前根据 msgType 决定路由方式。

---

## notifyMessage/getMessage
- **调用文件**：`views/user/message/detail/index.js`
- **调用方法**：`getDetail`
- **所属模块**：消息中心
- **触发时机**：消息详情页 onLoad
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `messageId`(string, 消息ID)
- **关键字段**：`title`、`summary`、`content`、`coverImg`、`messageType`、`url`
- **业务用途**：渲染消息详情富文本与跳转入口。

---

## notifyMessage/removeMessage
- **调用文件**：`views/user/message/index/index.js`
- **调用方法**：`removeMsg`
- **所属模块**：消息中心
- **触发时机**：用户左滑删除消息
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `messageId`(string, 消息ID)
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：从本地列表移除并重新计算日期分组。

---

## notifyMessage/readMessages
- **调用文件**：`views/user/message/index/index.js`
- **调用方法**：`readMsgs`
- **所属模块**：消息中心
- **触发时机**：用户在列表中标记消息已读时防抖触发
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `messageIdList`(string[], 消息ID列表)
- **关键字段**：无业务返回字段
- **业务用途**：批量上报已读状态，避免重复调用。

---

## notifyMessage/userMessageSetting
- **调用文件**：`views/user/message/settings/index.js`
- **调用方法**：`getSettings`
- **所属模块**：消息中心
- **触发时机**：消息设置页 onLoad
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `channel`(int, 通道，传 8)
  - `userId`(string, 用户ID)
- **关键字段**：`res.d`(bool, 是否已开启，取反得到 `isInnerNotice`)
- **业务用途**：渲染"站内消息"开关初始状态。

---

## notifyMessage/toggleMessage
- **调用文件**：`views/user/message/settings/index.js`
- **调用方法**：`setSettings`
- **所属模块**：消息中心
- **触发时机**：用户切换开关并确认
- **请求参数**：
  - `mallId`(string, 商场ID)
  - `channel`(int, 传 8)
  - `userId`(string, 用户ID)
  - `disabled`(bool, 是否关闭)
- **关键字段**：无业务返回字段
- **业务用途**：保存开关状态，失败时回滚本地状态。

---

## Feedback/GetList
- **调用文件**：`views/user/Feedback/List.js`
- **调用方法**：`getList`
- **所属模块**：意见反馈
- **触发时机**：反馈页 onLoad 与提交反馈成功后
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`List`（含 `IsReply`、`Content`、`PhotoList`、`RePhotoList`、`ReplyContent`）
- **业务用途**：渲染对话式反馈记录列表，区分用户与客服消息位置。

---

## Feedback/PostFeedback
- **调用文件**：`views/user/Feedback/List.js`
- **调用方法**：`send`
- **所属模块**：意见反馈
- **触发时机**：用户填写反馈内容并上传图片后点击发送
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Content`(string, 反馈内容)
  - `Photo`(string, 逗号分隔的图片路径)
- **关键字段**：无业务返回字段，仅看 `res.m == 1` 判定成功
- **业务用途**：提交成功后清空输入与图片并重新拉取列表。

---

## Recommend/GetRecommend
- **调用文件**：`views/user/point/index/index.js`、`views/user/pointresult/index.js`、`views/user/selfintegralok/index.js`、`views/user/checkin/index/index.js`、`views/user/components/mc-camera/mc-camera.js`、`views/user/components/custom-adver/index.js`
- **调用方法**：`getrecommend`、`getrecommend`、`getrecommend`、`getRecommend`、`getrecommend`、`_getRecommend`
- **所属模块**：内容推荐（多模块共用）
- **触发时机**：积分页/积分结果页/积分成功页/签到页/相机组件/广告组件 onLoad
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ModuleID`(int, 推荐位模块ID)
  - `SubModuleID`(int, 推荐位子模块ID)
  - `RefID`(string, 关联ID，默认空)
  - `AppId`(string, 小程序 AppID)
- **关键字段**：`Photo`、`ResUrl`、`ResUrlModelList`
- **业务用途**：渲染底部推荐位图片与跳转链接，不同页面对应不同 ModuleID/SubModuleID 组合。

---

## point/GetBonus
- **调用文件**：`views/user/point/index/index.js`
- **调用方法**：`getBonus`
- **所属模块**：会员卡与积分展示
- **触发时机**：扫码积分页 onLoad 后立即调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `FN`(string, 加密参数)
  - `CustomType`(string, 自定义类型)
  - `Other`(string, 其他参数)
- **关键字段**：`CallBack`、`Bonus`
- **业务用途**：有 CallBack 则直接跳转；否则展示积分到账数量，403 跳转无卡引导页。

---

## api/passport/wx/mp/getLightUid
- **调用文件**：`utils/userInfo/lightUser.js`
- **调用方法**：`getLigthUIDSync`、`getLigthUID`
- **所属模块**：工具方法
- **触发时机**：park/mallcoopay/user 路径下且本地无 LightUID 时
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `mpAppId`(string, 小程序 AppID)
  - `mpAuthCode`(string, 微信授权码)
- **关键字段**：`LightUID`
- **业务用途**：获取并缓存轻应用 uid，用于后续第三方业务调用。

---

## LiteApp/identitys/GetWxMiniOpenID
- **调用文件**：`utils/userInfo/lightUser.js`
- **调用方法**：`getMiniOpenId`
- **所属模块**：工具方法
- **触发时机**：本地无小程序 OpenID 时
- **请求参数**：
  - `AppId`(string, 小程序 AppID)
  - `MallId`(string, 商场ID)
  - `AuthCode`(string, 微信授权码)
- **关键字段**：`WxMiniOpenId`、`WxMiniUnionId`
- **业务用途**：获取并缓存小程序 OpenID 与 UnionID，作为后续接口的入参。

---

## 辅助文件说明
- **`views/user/point/details/index.js`**：积分明细详情页，参数经 URL 透传后纯展示，无后端接口调用。
- **`views/user/medal/blacklist/index.js`**：勋章黑名单提示页，仅静态文案与返回按钮，无后端接口调用。
- **`views/user/components/mc-ocr-camera/mc-ocr-camera.js`**：OCR 拍照相机组件，负责拍照与预览态切换，无后端接口调用。
- **`views/user/components/mc-ocr-guide/mc-ocr-guide.js`**：OCR 拍照引导组件，展示示例图与错误图示，无后端接口调用。
- **`views/user/components/mc-calendar-show/mc-calendar-show.js`**：日历展示组件，渲染签到日历视图与可选日期，无后端接口调用。
- **`views/user/components/mc-countdown/mc-countdown.js`**：通用倒计时组件，仅定时器逻辑，无后端接口调用。
- **`views/user/components/mc-platekeyboard/mc-platekeyboard.js`**：车牌输入键盘组件，仅输入 UI 与省市切换，无后端接口调用。
- **`views/user/components/image-cropper/image-cropper.js`**：图片裁剪组件，基于 Canvas 处理裁剪，无后端接口调用。
- **`views/user/components/mc-multi-dropdown/mc-multi-dropdown.js`**：多级下拉选择组件，注释掉了省市区接口调用，当前为纯前端联动，无后端接口调用。
- **`utils/userInfo/global.js`**：开卡流程工具，记录开卡步骤 Cookie（`setStepList`、`getStepCount`），无后端接口调用。
- **`views/user/components/mc-getmobile/mc-getmobile.js`**：手机号获取组件，封装图形验证码触发、短信发送、按钮状态管理，被 bindmobile、obc、changemobile 等页面复用（接口调用归属调用方页面）。

---

## 接口汇总表

| 序号 | 接口路径 | 模块 | 主要调用文件 |
| --- | --- | --- | --- |
| 1 | user/GetUserAndMallcardSetting | 账户信息 | info |
| 2 | user/GetUser | 账户信息 | info、changemobile |
| 3 | user/UpdateUser | 账户信息 | nickname、mc-avatar |
| 4 | user/UpdateUserPwd | 账户信息 | password、passwordrest |
| 5 | user/PostUser | 账户信息 | cardinfo |
| 6 | User/WxMinLoginOut | 账户信息 | info |
| 7 | user/GetMallCard | 会员卡展示 | point/list |
| 8 | user/GetMallCardInfo | 会员卡展示 | selfintegral |
| 9 | user/GetUserAndMallCard | 会员卡展示（共用） | checkin、medal、right |
| 10 | user/MemberBehavior | 会员卡展示 | point/index |
| 11 | Bonus/GetUserExpiredBonus | 积分历史 | point/list |
| 12 | Bonus/GetBonusHistoryList | 积分历史 | point/list |
| 13 | User/GetGradeChangeRuleListV2 | 会员权益 | right/raiders |
| 14 | User/GetMallCardUpCondition | 会员权益 | right/raiders |
| 15 | user/user/GetMemberGradeSetting | 会员权益 | right/privilege/index |
| 16 | memberight/user/getMemberCardConfigsAndPrivilegeStyle2 | 会员权益 | right/privilege/index |
| 17 | memberight/user/getAvailablePrivileges | 会员权益 | right/privilege/index、detail |
| 18 | User/GetSelfIntegralGuide | 自助积分 | selfintegral、selfintegralguide |
| 19 | user/GetConsumeConfig | 自助积分 | selfintegral |
| 20 | user/GetMallBonusConfig | 自助积分 | selfintegral、userinfosubmit |
| 21 | user/IsUploadUserInfo | 自助积分 | selfintegral |
| 22 | user/RegisterPosTicket | 自助积分 | selfintegral、userinfosubmit、mc-camera |
| 23 | user/GetShopList | 自助积分 | userinfosubmit |
| 24 | user/GetReceiptShopList | 自助积分 | mc-camera |
| 25 | user/GetRVShopRuleConfig | 自助积分 | mc-camera |
| 26 | user/GetRVMallRuleConfig | 自助积分 | mc-camera |
| 27 | user/RegisterPosTicketAutoV2 | 自助积分 | mc-camera |
| 28 | Mall/Get | 商场信息（共用） | selfintegral、mc-ocr、checkin |
| 29 | user/GetPosTicketBonusListAll | 申请记录 | applyrecord |
| 30 | user/ApplyRecordDetals | 申请记录 | applyrecorddetals |
| 31 | user/ApplyRecordRevoke | 申请记录 | applyrecorddetals |
| 32 | photobonus/Ticket/GetBonusVersion | 拍照积分 | applyrecord、selfintegral |
| 33 | photobonus/Ticket/GetList | 拍照积分 | applyrecord |
| 34 | photobonus/Ticket/GetDetail | 拍照积分 | applyrecorddetals |
| 35 | photobonus/Ticket/GetBonusRuleContent | 拍照积分 | selfintegralguide |
| 36 | photobonus/Ticket/GetCashPoolMoney | 拍照积分 | mc-ocr、mc-ocr-mini |
| 37 | photobonus/ticket/risk/check | 拍照积分 | mc-ocr-mini |
| 38 | photobonus/Ticket/getPhotoRotateAngle | 拍照积分 | mc-ocr |
| 39 | photobonus/v2/Ticket/Recognize | 拍照积分 | mc-ocr |
| 40 | photobonus/Ticket/getRecognizeResult | 拍照积分 | mc-ocr |
| 41 | photobonus/v2/ticket/confirm | 拍照积分 | mc-ocr |
| 42 | photobonus/v2/Ticket/Submit | 拍照积分 | mc-ocr |
| 43 | photobonus/Ticket/CheckOpenAutoBonusPoint | 拍照积分 | mc-ocr |
| 44 | photobonus/Ticket/SubmitReview | 拍照积分 | mc-ocr |
| 45 | photobonus/electronicBill/recognize | 拍照积分 | mc-ocr |
| 46 | photobonus/electronicBill/submit | 拍照积分 | mc-ocr |
| 47 | photobonus/Ticket/ReviewSuccess | 拍照积分 | mc-ocr、selfintegralok |
| 48 | photobonus/config/mall | 拍照积分 | selfintegral、selfintegralidentify |
| 49 | receiptdiscernV2/receiptdiscernV2 | 拍照积分 | mc-camera |
| 50 | a/p/api/Consume/Verify | 扫码积分 | pointobtain |
| 51 | a/p/api/Consume/GetBonus | 扫码积分 | pointobtain、pointresult |
| 52 | user/GetCodeForChangeMobile | 换手机号 | changemobile |
| 53 | user/CheckCodeForChangeMobile | 换手机号 | changemobile |
| 54 | user/CheckChangeMobileForSendCode | 换手机号 | changemobile |
| 55 | user/CheckChangeMobileForCheckCode | 换手机号 | changemobile |
| 56 | User/GetCode | 换手机号/绑定 | passwordrest、mc-getmobile |
| 57 | MallConfig/GetByMallID | 商场配置（共用） | passwordrest、changemobile、mc-getmobile |
| 58 | user/user/BindMobileV2 | 绑定手机号 | bindmobile |
| 59 | user/user/CheckAndBindMobileV2 | 绑定手机号 | bindmobile |
| 60 | LiteAppChangeAccount | 切换账号 | changeaccount |
| 61 | mallcardsetting/GetMallCardSettingAndMallConfig | 换手机号 | changemobile |
| 62 | MallCardSetting/GetForOpenCard | 开卡/绑卡 | obc/index、mc-getmobile、obc/success |
| 63 | mallcardsetting/GetForMemberCard | 开卡/绑卡 | cardinfo |
| 64 | MallCard/GetThirdList | 开卡/绑卡 | obc/index/card |
| 65 | Agreement/UserAgreementConfirm | 开卡/绑卡 | obc/index/card |
| 66 | user/OpenOrBindCard | 开卡/绑卡 | obc/index/card、obc/password |
| 67 | user/CheckMallCard | 开卡/绑卡 | obc/index/card |
| 68 | user/ChangeCard | 开卡/绑卡 | obc/index/card |
| 69 | WeixinMember/OpenOrBindCardV2 | 开卡/绑卡 | obc/index/card |
| 70 | WeixinMember/GetOpenCardStatus | 开卡/绑卡 | obc/success |
| 71 | user/GetUserGiftPackage | 开卡/绑卡 | obc/success |
| 72 | medal/isInBlackList | 勋章中心 | medal/center、wall、detail |
| 73 | medal/getBasicConfig | 勋章中心 | medal/center、wall、detail |
| 74 | medal/getMedalDetail | 勋章中心 | medal/detail |
| 75 | medal/getWinCountByUserID | 勋章中心 | medal/center、wall |
| 76 | medal/getEffectiveMedalCount | 勋章中心 | medal/center |
| 77 | medal/getWinListByUserID | 勋章中心 | medal/center |
| 78 | medalClassify/getListByUserID | 勋章中心 | medal/wall |
| 79 | medalClassify/getListByClassifyId | 勋章中心 | medal/detail |
| 80 | mission/getFinishCountByUserID | 勋章中心 | medal/center |
| 81 | missionGroup/getListByUserID | 勋章中心 | medal/center |
| 82 | mission/receivePrize | 勋章中心 | medal/center、medal/detail |
| 83 | Checkin/FollowStatusForWecom | 签到 | checkin/index |
| 84 | user/CheckinBefore | 签到 | checkin/index |
| 85 | User/GetCheckinRuleSummary | 签到 | checkin/index |
| 86 | User/GetUserCheckInList | 签到 | checkin/index |
| 87 | User/CheckinV2 | 签到 | checkin/index |
| 88 | User/GetCheckinDetail | 签到 | checkin/index |
| 89 | User/GetRewardList | 签到 | checkin/index、checkin/list |
| 90 | User/GetCoupon | 签到 | checkin/index、checkin/list |
| 91 | Checkin/GetCheckinRuleBasicInfo | 签到 | checkin/index |
| 92 | User/GetCheckinRuleList | 签到 | checkin/rule |
| 93 | notifyMessage/getMessageList | 消息中心 | message/index |
| 94 | notifyMessage/getMessage | 消息中心 | message/detail |
| 95 | notifyMessage/removeMessage | 消息中心 | message/index |
| 96 | notifyMessage/readMessages | 消息中心 | message/index |
| 97 | notifyMessage/userMessageSetting | 消息中心 | message/settings |
| 98 | notifyMessage/toggleMessage | 消息中心 | message/settings |
| 99 | Feedback/GetList | 意见反馈 | Feedback/List |
| 100 | Feedback/PostFeedback | 意见反馈 | Feedback/List |
| 101 | Recommend/GetRecommend | 内容推荐（共用） | point、pointresult、selfintegralok、checkin、mc-camera、custom-adver |
| 102 | point/GetBonus | 积分展示 | point/index |
| 103 | api/passport/wx/mp/getLightUid | 工具方法 | utils/userInfo/lightUser |
| 104 | LiteApp/identitys/GetWxMiniOpenID | 工具方法 | utils/userInfo/lightUser |

---

## 关键业务流程串联

### 开卡/绑卡流程
1. `MallCardSetting/GetForOpenCard` 取开卡表单字段与配置，决定是否需要密码、是否第三方 CRM。
2. 若 `IsThirdCRM` 且需要查询线下卡：`MallCard/GetThirdList` 查询，存在则进入选卡流程 `user/ChangeCard`。
3. `user/CheckMallCard` 前置校验资料完整性。
4. 经典路径：`user/OpenOrBindCard`（含密码时先跳密码页）；微信路径：`WeixinMember/OpenOrBindCardV2`。
5. 开卡成功后 `Agreement/UserAgreementConfirm` 确认协议，跳转 success 页。
6. success 页轮询 `WeixinMember/GetOpenCardStatus` 直到 `IsMember` 为 true，并行轮询 `user/GetUserGiftPackage` 检测新人礼包。
7. `mallcardsetting/GetForOpenCard` 取 `OpenSuccsessTip`/`RegisterSuccessTip` 文案。

### 拍照积分流程（V2）
1. `photobonus/Ticket/GetBonusVersion` 判定版本（V1/V2），V2 走 `Ticket/GetList` 列表与 `Ticket/GetDetail` 详情。
2. `photobonus/config/mall` 取商场配置（白名单票据、客服、电子小票拦截规则）。
3. `Ticket/GetCashPoolMoney` 校验活动，`ticket/risk/check` 风控校验（mc-ocr-mini）。
4. `Ticket/getPhotoRotateAngle` 取旋转角度，用户确认后 `v2/Ticket/Recognize` 发起识别。
5. `Ticket/getRecognizeResult` 拉取识别结果，多商户时 `v2/ticket/confirm` 确认商户。
6. `Ticket/CheckOpenAutoBonusPoint` 判断是否自动积分，`v2/Ticket/Submit` 提交。
7. 未自动通过则 `Ticket/SubmitReview` 转人工审核，或 `electronicBill/recognize` + `electronicBill/submit` 走电子小票路径。
8. `Ticket/ReviewSuccess` 展示积分到账详情。

### 换手机号流程
1. `mallcardsetting/GetMallCardSettingAndMallConfig` 校验是否允许换号与图形验证码开关。
2. `user/GetUser` 取当前手机号脱敏回显。
3. `user/GetCodeForChangeMobile` 发原号验证码（带图形验证码参数）→ `user/CheckCodeForChangeMobile` 校验。
4. `user/CheckChangeMobileForSendCode` 发新号验证码 → `user/CheckChangeMobileForCheckCode` 校验并完成换绑。
5. 验证码环节均经 `common.formatSlideRequestUrl` 包装京东滑块/自研图形验证码参数。

### 扫码积分流程
1. `point/GetBonus` 立即调用，`CallBack` 非空则直接跳转。
2. 403 跳转无卡引导页（`user/MemberBehavior` 提供 Url）。
3. 二维码路径：`a/p/api/Consume/Verify` 校验二维码 → `a/p/api/Consume/GetBonus` 领取 → 跳转 pointresult。
4. pointresult 页根据 State 展示成功/失败/重试按钮，重试再次调用 `Consume/GetBonus`。

### 签到流程
1. `Checkin/GetCheckinRuleBasicInfo` 取签到类型、位置校验、企微配置。
2. `Checkin/FollowStatusForWecom` 检查企微关注状态。
3. `user/CheckinBefore` 校验签到开关与会员卡，未开卡跳 obc。
4. `user/GetUserAndMallCard` 二次确认开卡状态。
5. `User/GetCheckinRuleSummary` 取奖励预览，`User/GetUserCheckInList` 取历史签到日历。
6. `User/CheckinV2` 提交签到，根据 RewardType 弹积分/券/抽奖弹窗。
7. `User/GetCheckinDetail` 刷新连续签到天数与总积分，`User/GetRewardList` 刷新奖励列表。
8. 领券通过 `User/GetCoupon`，签到规则页用 `User/GetCheckinRuleList`。
