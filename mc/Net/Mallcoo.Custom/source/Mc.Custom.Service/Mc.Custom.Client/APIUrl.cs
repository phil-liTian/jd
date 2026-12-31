namespace Mc.Custom.Client
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class APIUrl
    {
        #region 团购订单
        /// <summary>
        /// 团购订单
        /// </summary>
        internal const string GrouponOrderUrl = "GrouponOrder/GrouponOrderSync";
        #endregion
        /// <summary>
        /// 根据扫码字符串组装url
        /// </summary>
        internal const string GetScanUrl = "Custom/GetScanUrl";

        /// <summary>
        /// 根据指定的key查询配置项
        /// </summary>
        internal const string GetMallExtentionConfig = "MallExtentionConfig/GetMallExtentionConfig";

        /// <summary>
        /// 根据指定的key查询配置项
        /// </summary>
        internal const string GetMallExtentionConfigByKey = "MallExtentionConfig/GetMallExtentionConfigByKey";

        /// <summary>
        /// 根据商场批量查询配置项
        /// </summary>
        internal const string GetMallExtentionConfigList = "MallExtentionConfig/GetMallExtentionConfigList";

        /// <summary>
        /// 查询微信开卡组件url
        /// </summary>
        internal const string GetWeiXinMemberCardActivateUrl = "WeiXin/GetActivateUrl";

        /// <summary>
        /// 微信更新用户会员卡信息
        /// </summary>
        internal const string UpdateWeiXinUserMemberCardInfo = "WeiXin/UpdateWeiXinMemberCardInfo";

        /// <summary>
        /// 微信小程序开通商场会员卡
        /// </summary>
        internal const string MiniProgramOpenUserMallCard = "MiniProgram/OpenUserMallCard";

        /// <summary>
        /// 港汇恒隆卡等级提升申请
        /// </summary>
        internal const string GHHLMemberCardTypeUpCreate = "GHHL/CreateMemberTypeUp";
        /// <summary>
        /// 港汇恒隆卡等级提升申请查询
        /// </summary>
        internal const string GHHLMemberCardTypeUpGet = "GHHL/GetMemberTypeUp";

        /// <summary>
        /// 港汇恒隆卡等级提升审核
        /// </summary>
        internal const string GHHLMemberCardTypeUpApproved = "GHHL/ApprovedMemberTypeUp";

        /// <summary>
        /// 查询优惠
        /// </summary>
        internal const string GetOrAddThirdPartyDiscount = "Internal/GetOrAddThirdPartyDiscount";


        /// <summary>
        /// 使用优惠
        /// </summary>
        internal const string VerifyThirdPartyOfflineDiscount = "Internal/VerifyThirdPartyOfflineDiscount";

        /// <summary>
        /// 添加会员魔镜身体数据
        /// </summary>
        internal const string AddBodyData = "YDYun/AddBodyData";

        /// <summary>
        /// 添加会员闸机数据
        /// </summary>
        internal const string AddGateData = "YDYun/AddGateData";

        /// <summary>
        /// 添加会员跑步仓数据
        /// </summary>
        internal const string AddRunningStoreData = "YDYun/AddRunningStoreData";

        /// <summary>
        /// 邀请成功发放奖励
        /// </summary>
        internal const string InviteSuccess = "XTD/InviteSuccess";

        /// <summary>
        /// 开绑卡奖励积分
        /// </summary>
        internal const string BJJRJOpenMallCard = "BJJRJ/OpenOrBindingMallCard";

        /// <summary>
        /// 付费会员状态变更
        /// </summary>
        internal const string MemberPlusChangeStatus = "MemberPlus/MemberPlusChangeStatus";


        #region 银联
        /// <summary>
        /// 获取银联支付即会员配置
        /// </summary>
        internal const string UnionPayGetPayMemberConfig = "UnionPay/GetPayMemberConfig";
        /// <summary>
        /// 新增银联支付即会员的会员信息
        /// </summary>
        internal const string UnionPayAddPayMemberInfo = "UnionPay/AddPayMemberInfo";
        #endregion

        /// <summary>
        /// 查询商场卡等级对应折扣列表
        /// </summary>
        internal const string GYYSFZGetDiscountConfigByMallID = "GYYSFZ/GetDiscountConfigByMallID";

        /// <summary>
        /// 查询指定会员卡等级及折扣率
        /// </summary>
        internal const string GYYSFZGetDiscountConfigByMemberInfo = "GYYSFZ/GetDiscountConfigByMemberInfo";

        /// <summary>
        /// 查询指定商户等级及折扣率
        /// </summary>
        internal const string NXYXCGetDiscountConfigByShopID = "GYYSFZ/GetDiscountConfigByShopID";

        /// <summary>
        /// 招行联名奖励积分
        /// </summary>
        internal const string CMBCSignRewardBonus = "CMBC/SignRewardBonus";

        /// <summary>
        /// 设置缓存
        /// </summary>
        internal const string SetRedisData = "Redis/SetRedisData";

        /// <summary>
        /// 获取缓存
        /// </summary>
        internal const string GetRedisData = "Redis/GetRedisData";

        /// <summary>
        /// 清除缓存
        /// </summary>
        internal const string RemoveRedisData = "Redis/RemoveRedisData";

        /// <summary>
        /// 车位预约-车辆出入场通知接口
        /// </summary>
        internal const string ParkingReservationEnterExitNotify = "Parking/ParkingReservationEnterExitNotify";

        /// <summary>
        /// 车位预约-车辆逾期未入场通知接口
        /// </summary>
        internal const string ParkingReservationNotEnterOrderNotify = "Parking/ParkingReservationNotEnterOrderNotify";

        /// <summary>
        /// 车位预约 - 订单通知接口
        /// </summary>
        internal const string ParkingReservationOrderNotify = "Parking/ParkingReservationOrderNotify";

        /// <summary>
        /// 车位预约 - 推送订单信息到BI
        /// </summary>
        internal const string ParkingReservationSendOrderToBIAsync = "Parking/ParkingReservationSendOrderToBIAsync";


        /// <summary>
        /// 开放平台-获取商户列表接口
        /// </summary>
        internal const string OpenPlatformGetShopList = "Shop/GetShopList";

        /// <summary>
        /// 开放平台-复星定制BI接口
        /// </summary>
        internal const string OpenPlatformFXBI = "OpenAPI/FXBI";

        /// <summary>
        /// 查询定制储值卡会员信息
        /// </summary>
        internal const string GetDepositMemberInfo = "Deposit/GetMemberInfo";

        /// <summary>
        /// 查询定制储值卡配置信息
        /// </summary>
        internal const string GetDepositCofigInfo = "Deposit/GetDepositConfig";

        /// <summary>
        /// 拍卖下单支付接口
        /// </summary>
        internal const string CommonAuctionPayment = "Common/AuctionPayment";

        /// <summary>
        /// 拍卖下单支付状态查询
        /// </summary>
        internal const string CommonGetAuctionPaymentOrder = "Common/GetAuctionPaymentOrder";

        #region 开放平台

        /// <summary>
        /// 开放平台 - 定制BI接口
        /// </summary>
        internal const string OpenPlatformBI = "OpenAPI/BI";

        /// <summary>
        /// 开放平台 - 定制通过手机号码查询可用券接口
        /// </summary>
        internal const string CouponGetCanUseByMobile = "Coupon/GetCanUseByMobile";

        /// <summary>
        /// 开放平台 - 定制通过手机号码查询可用折扣券接口
        /// </summary>
        internal const string CouponGetDiscountCouponListByMobile = "Coupon/GetDiscountCouponListByMobile";

        /// <summary>
        /// 开放平台-定制券核销
        /// </summary>
        internal const string CouponBatchUseByVCodes = "Coupon/BatchUseByVCodes";

        /// <summary>
        /// 开放平台 - 定制折扣券核销
        /// </summary>
        internal const string DiscountCouponBatchUseByVCodes = "Coupon/DiscountCouponBatchUseByVCodes";

        /// <summary>
        /// 开放平台 - 消费订单同步接口
        /// </summary>
        internal const string CouponConsumerOrderSubmitOrderID = "Coupon/ConsumerOrderSubmitOrderID";

        /// <summary>
        /// 开放平台 - 券撤销核销接口
        /// </summary>
        internal const string CouponCancelUseBySerialNumber = "Coupon/CouponCancelUseBySerialNumber";
        /// <summary>
        /// 开放平台 - IMS营销计划触发
        /// </summary>
        internal const string OpenAPIMarketingTaskCheck = "OpenAPI/MarketingTaskCheck";

        /// <summary>
        /// 开放平台 - 云泰积分商城销售数据
        /// </summary>
        internal const string OpenAPIYTShoppingMallSaleData = "OpenAPI/YTShoppingMallSaleData";

        /// <summary>
        /// 开放平台 - 新天地大屏-登录信息查询接口
        /// </summary>
        internal const string OpenAPIXTDBigScreenInfo = "OpenAPI/XTDBigScreenInfo";
        /// <summary>
        /// 开放平台 - 根据消费信息查询券
        /// </summary>
        internal const string OpenAPIGetConsumeSendCoupon = "OpenAPI/GetConsumeSendCoupon";
        /// <summary>
        /// 开放平台 - 获取商户折扣信息-按会员等级
        /// </summary>
        internal const string OpenAPIGetShopDiscountByMallCardTypeID = "OpenAPI/GetShopDiscountByMallCardTypeID";
        /// <summary>
        /// 开放平台 - 获取商户折扣信息
        /// </summary>
        internal const string OpenAPIGetShopDiscounts = "OpenAPI/GetShopDiscounts";
        /// <summary>
        /// 开放平台 - 消费积分数据录入 - 保存进BI的数据
        /// </summary>
        internal const string OpenAPIUserScoreBIImportSave = "OpenAPI/UserScoreBIImportSave";
        /// <summary>
        /// 开放平台 - 消费积分数据录入 - 查询保存的记录
        /// </summary>
        internal const string OpenAPIUserScoreGetBIImportData = "OpenAPI/UserScoreGetBIImportData";
        /// <summary>
        /// 开放平台 - 消费积分数据录入 - 退货退积分
        /// </summary>
        internal const string OpenAPIUserScoreReturnByBIImportData = "OpenAPI/UserScoreReturnByBIImportData";
        /// <summary>
        /// 开放平台 - 太古里 - 券同步失败记录查询
        /// </summary>
        internal const string OpenAPITGLGetCouponNotifySyncErrorRecord = "OpenAPI/TGLGetCouponNotifySyncErrorRecord";
        /// <summary>
        /// 开放平台 - 太古里 - 券同步失败 - 重试完成同步
        /// </summary>
        internal const string OpenAPITGLCouponNotifySyncCompleteMany = "OpenAPI/TGLCouponNotifySyncCompleteMany";
        /// <summary>
        /// 开放平台 - 积分抵现 - 检查
        /// </summary>
        internal const string OpenAPIPointDeductionCheck = "OpenAPI/PointDeductionCheck";
        /// <summary>
        /// 开放平台 - 积分抵现
        /// </summary>
        internal const string OpenAPIPointDeductionUse = "OpenAPI/PointDeductionUse";
        /// <summary>
        /// 开放平台 - 积分抵现 - 退回
        /// </summary>
        internal const string OpenAPIPointDeductionReturn = "OpenAPI/PointDeductionReturn";

        /// <summary>
        /// 开放平台 - 券组合核销 - 检查
        /// </summary>
        internal const string OpenAPICouponComboineUseCheck = "CouponComboine/UseCheck";
        /// <summary>
        /// 开放平台 - 券组合核销 - 核销
        /// </summary>
        internal const string OpenAPICouponComboineUse = "CouponComboine/Use";
        /// <summary>
        /// 开放平台 - 券组合核销 - 退回
        /// </summary>
        internal const string OpenAPICouponComboineReturnExecute = "CouponComboine/ReturnExecute";


        #region 宜家荟聚定制车场优惠
        /// <summary>
        /// 开放平台 - 宜家荟聚定制车场优惠
        /// </summary>
        internal const string OpenAPIYJHJPlatePromotionRecord = "YJHJ/GetPromotionByPlateNoForOpen";
        #endregion

        #region park1903 红包过期 退款 通知
        /// <summary>
        /// 开放平台 -  park1903 红包过期 退款 通知
        /// </summary>
        internal const string OpenAPIRedEnvelopeRefund = "Deposit/RedEnvelopeRechargeRefundForOpen";
        #endregion
        /// <summary>
        /// 合景报表
        /// </summary>
        internal const string KWGReportShopAndCoupon = "Report/KWGShopAndCoupon";

        #endregion

        /// <summary>
        /// 定制券记录导入
        /// </summary>
        internal const string CustomCouponRecordImport = "Coupon/CustomCouponRecordImport";

        #region MQ消息订阅

        /// <summary>
        /// 开绑卡消息订阅接口
        /// </summary>
        internal const string MQOpenOrBindingMallCard = "MallCard/MQOpenOrBindingMallCard";
        /// <summary>
        /// 会员升降级消息订阅接口
        /// </summary>
        internal const string MQGradeChange = "MallCard/MQGradeChange";
        /// <summary>
        /// 会员积分变动消息订阅接口
        /// </summary>
        internal const string MQBonusChange = "MallCard/MQBonusChange";
        /// <summary>
        /// 会员状态变更消息订阅接口
        /// </summary>
        internal const string MQUserChangeStatusUrl = "MallCard/MQUserChangeStatus";
        /// <summary>
        /// 用户状态变更消息订阅接口
        /// </summary>
        internal const string MQMallCardChangeStatusUrl = "MallCard/MQMallCardChangeStatus";
        /// <summary>
        /// 会员退货退积分消息订阅接口
        /// </summary>
        internal const string MQReturnConsumeBonusUrl = "MallCard/MQReturnConsumeBonus";
        /// <summary>
        /// 用户注销变更消息订阅接口
        /// </summary>
        internal const string MQUserLoginOffUrl = "MallCard/MQUserLoginOff";
        /// <summary>
        /// 消息订阅-绑定人脸与用户关系事件
        /// </summary>
        internal const string MQFaceBinduserFace = "Face/MQFaceBinduserFace";

        #region 券
        /// <summary>
        /// 消息订阅-券发放通知
        /// </summary>
        internal const string MQCouponSendNotify = "Coupon/MQCouponSendNotify";
        /// <summary>
        /// 消息订阅-券核销通知
        /// </summary>
        internal const string MQCouponUseNotify = "Coupon/MQCouponUseNotify";
        /// <summary>
        /// 消息订阅-券撤销核销通知
        /// </summary>
        internal const string MQCouponCancelUseNotify = "Coupon/MQCouponCancelUseNotify";
        /// <summary>
        /// 消息订阅-券过期通知
        /// </summary>
        internal const string MQCouponExpireNotify = "Coupon/MQCouponExpireNotify";
        /// <summary>
        /// 消息订阅-券作废通知
        /// </summary>
        internal const string MQCouponInvalidNotify = "Coupon/MQCouponInvalidNotify";

        /// <summary>
        /// 消息订阅-券同步错误重试
        /// </summary>
        internal const string MQCustomCouponSyncNotify = "Coupon/MQCustomCouponSyncNotify";
        #endregion
        /// <summary>
        /// 消息订阅-用户消费
        /// </summary>
        internal const string MQUserConsume = "Consume/MQUserConsume";
        /// <summary>
        /// 消息订阅-用户消费
        /// </summary>
        internal const string ConsumeCardUpgrade = "Consume/ConsumeCardUpgrade";

        /// <summary>
        /// 消息订阅-消费积分
        /// </summary>
        internal const string ConsumeBonus = "Consume/ConsumeBonus";


        /// <summary>
        /// 消息订阅-更新用户信息
        /// </summary>
        internal const string MQPerfectUserInfo = "MallCard/MQPerfectUserInfo";

        /// <summary>
        /// 开卡消息订阅-送奖励
        /// </summary>
        internal const string MQOpenMallCardReward = "HGY/SendReward";

        /// <summary>
        /// 会员完成任务
        /// </summary>
        internal const string MQMarketingTask = "IMS/MQMarketingTask";
        /// <summary>
        /// IMS自动化规则引擎触达通知
        /// </summary>
        internal const string MQMarketingRuleActive = "IMS/MQMarketingRuleActive";
        /// <summary>
        /// 人到场消息订阅-给客户经理发通知
        /// </summary>
        internal const string MQHumanPresenceSendMessage = "HGY/SendMessageForVIPcustomerService";
        /// <summary>
        /// ITC会员绑卡
        /// </summary>
        internal const string MQItcOpenCard = "MallCard/MQItcBingMallCard";

        internal const string ItcMQBonusChange = "MallCard/ItcMQBonusChange";

        internal const string ClearItcBonus = "MallCard/MQClearItcBonus";

        internal const string JMJTMemberCheck = "JMJT/MQJMJTMemberCheck";

        internal const string XMJZFreezeMembers = "XMJZFreezeMembers/MQFreezeMembers";

        /// <summary>
        /// 消息订阅 - 车场缴费
        /// </summary>
        internal const string MQPayParkFee = "MQ/MQPayParkFee";
        /// <summary>
        /// 消息订阅 - 车场出入场
        /// </summary>
        internal const string MQParkingEnterOrExitNotify = "MQ/MQParkingEnterOrExitNotify";
        /// <summary>
        /// 消息订阅 - 变更手机号
        /// </summary>
        internal const string MQUserMobileChange = "MallCard/MQUserMobileChange";
        /// <summary>
        /// 消息订阅 - 会员保级成功事件
        /// </summary>
        internal const string MQGradeRetainNotify = "MQ/MQGradeRetainNotify";

        #region BIEvent
        /// <summary>
        /// 消息订阅 - 商家销售V1
        /// </summary>
        internal const string MQBIEvent401001 = "MQ/MQBIEvent401001";
        /// <summary>
        /// 消息订阅 - CRM消费积分
        /// </summary>
        internal const string MQBIEvent504002 = "MQ/MQBIEvent504002";
        #endregion

        #endregion

        #region OpenAPI

        #endregion

        #region BI
        /// <summary>
        /// 获取BI请求接口配置
        /// </summary>
        internal const string BIRequestConfig = "BI/GetBIRequestConfig";
        #endregion

        #region OuterAPI
        /// <summary>
        /// 云泰POS查询会员信息接口
        /// </summary>
        internal const string OuterAPIYTGetMallcard = "OuterAPI/YTGetMallcard";
        /// <summary>
        /// 朝阳大悦城-发送定制积分变动模板消息
        /// </summary>
        internal const string OuterAPICYDYCSendBonusChangeWeChatTemplateMessage = "OuterAPI/CYDYCSendBonusChangeWeChatTemplateMessage";

        /// <summary>
        /// 恒隆 HandsFree 消息回执
        /// </summary>
        internal const string OuterAPIHLHandsFreeSecretReport = "OuterAPI/HLHandsFreeSecretReport";

        /// <summary>
        /// 科传停车券核销-订单查询
        /// </summary>
        internal const string OuterAPITechTransParkCouponUseOrderQuery = "OuterAPI/TechTransParkCouponUseOrderQuery";
        /// <summary>
        /// 科传停车券核销-订单保存
        /// </summary>
        internal const string OuterAPITechTransParkCouponUseOrderSave = "OuterAPI/TechTransParkCouponUseOrderSave";
        /// <summary>
        /// 科传停车券核销-订单删除
        /// </summary>
        internal const string OuterAPITechTransParkCouponUseOrderRemove = "OuterAPI/TechTransParkCouponUseOrderRemove";

        /// <summary>
        /// 港汇恒隆 地锁状态通知
        /// </summary>
        internal const string OuterAPIGHHLFloorLockStatusNotification = "OuterAPI/FloorLockStatusNotification";

        /// <summary>
        /// 聚龙湾 车辆预出场通知
        /// </summary>
        internal const string OuterAPIJuLongWanPlateCaptureNotification = "OuterAPI/JuLongWanPlateCaptureNotification";

        #endregion

        #region SSO授权登陆
        /// <summary>
        /// 查询第三方平台账户信息
        /// </summary>
        internal const string QueryMPUser = "InnerAuth/QueryMPUser";

        /// <summary>
        /// mp账户解绑
        /// </summary>
        internal const string UnBindMPUser = "InnerAuth/UnBindMPUser";

        #endregion

        #region 太古汇
        /// <summary>
        /// 代客泊车会员权益
        /// </summary>
        internal const string ParkingRights = "xytgh/ParkingRights";
        #endregion
        /// <summary>
        /// 获取商户的团活惠的信息
        /// </summary>
        internal const string ShopActList = "Shop/GetActList";

        /// <summary>
        /// 套餐大礼包，重新发券
        /// </summary>
        internal const string ReSendCoupon = "CouponPackage/ReSendCoupon";

        #region 新城

        /// <summary>
        /// 新城集团联名登录-生成ticket
        /// </summary>
        internal const string XCGetMPSinglePointTicket = "XCWY/GetMPSinglePointTicket";
        /// <summary>
        /// 新城集团联名登录-ticket验证
        /// </summary>
        internal const string XCMPSinglePointTicketAuth = "XCWY/MPSinglePointTicketAuth";

        #endregion


        /// <summary>
        /// 商户端查询当前商户的会员列表
        /// </summary>
        internal const string WDQueryUserByShop = "WD/QueryUserByShop";
        /// <summary>
        /// 根据会员卡号，绑定该用户成功本店会员
        /// </summary>
        internal const string WDBindShopMenber = "WD/BindShopMenber";

        /// <summary>
        /// 微众用户激活发布消息
        /// </summary>
        internal const string WeBankRegisterNotifyPublish = "WeBank/RegisterNotifyPublish";

        /// <summary>
        /// 文件上传成功通知
        /// </summary>
        internal const string WeBankUploadNotify = "WeBank/UploadNotify";

        /// <summary>
        /// 异常日志记录
        /// </summary>
        internal const string AddExLog = "Common/AddExLog";

        #region  新天地
        /// <summary>
        /// 商户审核通过
        /// </summary>
        internal const string XTDShopAuditPass = "XTD/ShopAuditPass";
        /// <summary>
        /// 手动处理预约订单
        /// </summary>

        internal const string ManualEndParkingReservationOrder = "XTD/ManualEndParkingReservationOrder";
        /// <summary>
        /// 岭南天地智能客服推送
        /// </summary>

        internal const string XTDCustomerServicePush = "XTD/CustomerServicePush";
        #endregion

        #region 小桔充电桩 开放平台
        /// <summary>
        /// 小桔充电桩
        /// </summary>
        internal const string AddXiaoJuRight = "XYTGH/AddXiaoJuRight";
        #endregion

        #region  港汇恒隆 绿宝地锁 猫管家
        /// <summary>
        ///管理员获取车位列表
        /// </summary>
        internal const string AdminGetFloorLockList = "CustomOA/AdminGetFloorLockList";
        /// <summary>
        ///管理员确认降锁
        /// </summary>
        internal const string AdminConfirmFloorLockUpdownState = "CustomOA/AdminConfirmFloorLockUpdownState";
        /// <summary>
        ///管理员降锁记录
        /// </summary>
        internal const string AdminGetFloorLockLiftRecord = "CustomOA/AdminGetFloorLockLiftRecord";
        #endregion


        #region 联名登录
        /// <summary>
        /// 营销产品对应的券模板的券核销记录
        /// </summary>
        internal const string QueryMallRelations = "XCWY/QueryMallRelations";
        #endregion

        #region 吾悦营销产品
        /// <summary>
        /// 营销产品对应的券模板的券核销记录
        /// </summary>
        internal const string GetCouponListByMarketingProductID = "XCWY/GetCouponListByMarketingProductID";

        /// <summary>
        /// 营销产品对应的券模板详细记录
        /// </summary>
        internal const string GetCouponTemplateListByMarketingProductID = "XCWY/GetCouponTemplateListByMarketingProductID";

        /// <summary>
        /// 营销产品对应的核销券重新绑定
        /// </summary>
        internal const string RefreshMarketingProductBindCoupon = "XCWY/RefreshMarketingProductBindCoupon";

        /// <summary>
        /// 营销活动绑定的券模板
        /// </summary>
        internal const string GetMarketingProductBindListByMainPrjID = "XCWY/GetMarketingProductBindListByMainPrjID";

        /// <summary>
        /// 活动终止事件通知
        /// </summary>
        internal const string MarketingProductEventEndNotice = "XCWY/MarketingProductEventEndNotice";
        
        #endregion

        #region 电商订单数据同步
        /// <summary>
        /// 
        /// </summary>
        internal const string ECommerceAddressChangeDataSync = "SalesOrder/ECommerceAddressChange";

        /// <summary>
        /// 电商订单数据同步
        /// </summary>
        internal const string ECSalesDataSync = "SalesOrder/SalesOrderPaySuccessNotify";

        /// <summary>
        /// 电商订单退款数据同步
        /// </summary>
        internal const string ECSalesReturnDataSync = "SalesOrder/SalesOrderRefundSuccessNotify";

        #endregion
        /// <summary>
        /// 新增更新报表任务-日
        /// </summary>
        internal const string ReportNewDayJob = "Report/NewDayJob";


        #region 恒隆机械车场
        internal const string OAAdminGetParkingSpaceOrderList = "HL/OAAdminGetParkingSpaceOrderList";
        internal const string OAAdminGetParkingSpaceOrderDetail = "HL/OAAdminGetParkingSpaceOrderDetail";
        internal const string OAAdminAssignOrder = "HL/OAAdminAssignOrder";
        internal const string OAAdminGetOperatorList = "HL/OAAdminGetOperatorList";
        internal const string OAOperatorChangeOrderStatus = "HL/OAOperatorChangeOrderStatus";

        //会话
        internal const string OAMechanicalPakingGetQAList = "MechanicalParking/GetQAList";
        internal const string OAMechanicalPakingGetMessageList = "MechanicalParking/GetMessageList";
        internal const string OAMechanicalPakingSendMessage = "MechanicalParking/SendMessage";

        #endregion

        #region 电子烟 发送定制消息
        internal const string ECShopSendNews = "ElectronicCigarette/SendCustomNews";
        #endregion


        #region 娃娃机扣除积分
        internal const string DeductionPointsURL = "TGL/DeductionPoints";
        internal const string ZhuoYueExchangecode = "ZhuoYue/exchangecode";
        #endregion

        #region 前滩太古里
        /// <summary>
        /// 查询小时AQI
        /// </summary>
        internal const string TaikooLiAQIHourURL = "TaikooLi/GetTaikooLiAQIHour";
        /// <summary>
        /// 分组查询小时AQI
        /// </summary>
        internal const string TaikooLiAQIHourGroupURL = "TaikooLi/GetTaikooLiAQIHourGroup";
        /// <summary>
        /// 查询阿里AQI
        /// </summary>
        internal const string TaikooLiAirQualityIndexURL = "TaikooLi/GetTaikooLiAirQualityIndex";

        /// <summary>
        /// 更新智能跑道运动数据
        /// </summary>
        internal const string TaikooLiUpdateTaikooLiSportDataURL = "TaikooLi/UpdateTaikooLiSportData";

        /// <summary>
        /// 太古里 运通卡 打标签
        /// </summary>
        internal const string TaikooLiAddMemberTagURL = "TaikooLi/AddMemberTag";

        #endregion
        #region 宜家荟聚双会员
        internal const string yjhjBindMallCard = "yjhj/BindMallCard";
        internal const string yjhjUnBindMallCard = "yjhj/UnBindMallCard";
        internal const string BingYJMemberCardOpen = "yjhj/BingYJMemberCardOpen";
        internal const string UnBingYJMemberCardOpen = "yjhj/UnBingYJMemberCardOpen";

        #endregion

        internal const string QueryConsumeList = "XHJ/QueryConsumeList";

        #region 荟聚
        /// <summary>
        /// 武汉荟聚查询商户商品信息
        /// </summary>
        internal const string GetGatherShop = "WHHJ/GetGatherShop";
        /// <summary>
        /// 武汉荟聚添加or修改商户商品信息
        /// </summary>
        internal const string InsertGatherShop = "WHHJ/InsertGatherShop";

        #endregion

        #region 支付相关
        /// <summary>
        /// 商圈积分通知
        /// </summary>
        internal const string MQOfflineConsumeNotify = "PayCenter/MQOfflineConsumeNotify";
        #endregion

        #region common
        internal const string ShopDataSyncJob = "Common/ShopDataSyncJob";
        #endregion
    }
}
