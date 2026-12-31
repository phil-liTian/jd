using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.Client
{
    internal class APIUrl
    {
        #region 积分接口
        /// <summary>
        /// 修改积分接口
        /// </summary>
        internal const string ModifyVipBonus = "Bonus/ModifyVipBonus";
        /// <summary>
        /// 批量修改积分接口
        /// </summary>
        internal const string ModifyVipBonusBatch = "Bonus/ModifyVipBonusBatch";
        /// <summary>
        /// 查询积分
        /// </summary>
        internal const string GetBonus = "Bonus/GetBonus";
        /// <summary>
        /// 根据积分动作查询积分活动赢获取的积分值
        /// </summary>
        internal const string GetGainByBonusAction = "Bonus/GetGainByBonusAction";

        /// <summary>
        /// 拍照申请记录列表接口
        /// </summary>
        internal const string GetPosTicketBonus = "Bonus/GetPosTicketBonus";
        /// <summary>
        /// 第三方消费积分上传接口
        /// </summary>
        internal const string UpdateCRMConsumeBonus = "Bonus/UpdateCRMConsumeBonus";
        /// <summary>
        /// 第三方消费积分上传接口
        /// </summary>
        internal const string UpdateCRMConsumeBonusV2 = "Bonus/UpdateCRMConsumeBonusV2";

        /// <summary>
        /// 车场积分回滚接口
        /// </summary>
        internal const string BonusRollback = "Bonus/BonusRollback";
        /// <summary>
        /// 积分回滚接口
        /// </summary>
        internal const string ModifyVipBonusRevoke = "Bonus/ModifyVipBonusRevoke";
        
        #endregion

        #region 用户接口
        /// <summary>
        /// Get用户
        /// </summary>
        internal const string GetUser = "User/GetUser";
        /// <summary>
        /// 获取用户信息For 开放接口
        /// </summary>
        internal const string GetUserForOpen = "User/GetUserForOpen";
        /// <summary>
        /// Post用户
        /// </summary>
        internal const string PostUser = "User/PostUser";
        /// <summary>
        /// PostUserForOpen用户
        /// </summary>
        internal const string PostUserForOpen = "User/PostUserForOpen";
        /// <summary>
        /// Login
        /// </summary>
        internal const string Login = "User/Login";
        /// <summary>
        /// LoginWX
        /// </summary>
        internal const string LoginWX = "User/LoginWX";
        /// <summary>
        /// LoginForThird
        /// </summary>
        internal const string LoginForThird = "User/LoginForThird";
        /// <summary>
        /// LoginOut
        /// </summary>
        internal const string LoginOut = "User/LoginOut";
        /// <summary>
        /// LoginOff
        /// </summary>
        internal const string LoginOff = "User/LoginOff";

        /// <summary>
        /// LoginWxMini
        /// </summary>
        internal const string LoginWxMini = "User/LoginWxMini";
        /// <summary>
        /// 手机号检查for register
        /// </summary>
        internal const string CheckUserByMobileForRegister = "User/CheckUserByMobileForRegister";
        /// <summary>
        /// 修改用户密码
        /// </summary>
        internal const string UpdateUserPwd = "User/UpdateUserPwd";
        /// <summary>
        /// 是否验证过手机
        /// </summary>
        internal const string GetAuthStatusByOauthID = "User/GetAuthStatusByOauthID";
        /// <summary>
        /// 会员卡状态
        /// </summary>
        internal const string GetMallCardStatus = "User/GetMallCardStatus";
        /// <summary>
        /// 会员卡状态V2
        /// </summary>
        internal const string GetMallCardStatusV2 = "User/GetMallCardStatusV2";


        /// <summary>
        /// Merge用户
        /// </summary>
        internal const string UserMerge = "User/UserMerge";

        /// <summary>
        /// 用户绑定手机
        /// </summary>
        internal const string UserBindMobile = "User/UserBindMobile";
        /// <summary>
        /// 用户批量查询接口
        /// </summary>
        internal const string GetUserBatch = "User/GetUserBatch";

        /// <summary>
        /// 用户查询拓展方法
        /// </summary>
        internal const string GetUserExpand = "User/GetUserExpand";
        /// <summary>
        /// 修改用户手机号
        /// </summary>
        internal const string ChangeUserMobile = "User/ChangeUserMobile";
        /// <summary>
        /// 更换手机号检查
        /// </summary>
        internal const string ChangeUserMobileCheck = "User/ChangeUserMobileCheck";
        /// <summary>
        /// 通过手机号开卡
        /// </summary>
        internal const string CreateMallCardForOpen = "User/CreateMallCardForOpen";

        /// <summary>
        /// 修改用户手机（带国际区号）
        /// </summary>
        internal const string ChangeMobileWithCountryCode = "User/ChangeMobileWithCountryCode";

        /// <summary>
        /// 查询用户V2
        /// </summary>
        internal const string GetUserV2 = "User/GetUserV2";

        /// <summary>
        /// 查询冻结用户信息
        /// </summary>
        internal const string GetFreezedUser = "User/GetFreezedUser";
        #endregion

        #region 会员接口
        /// <summary>
        /// Get会员
        /// </summary>
        internal const string GetMallCard = "MallCard/GetMallCard";
        /// <summary>
        /// Post会员
        /// </summary>
        internal const string PostMallCard = "MallCard/PostMallCard";
        /// <summary>
        /// 更新会员卡数据
        /// </summary>
        internal const string UpdateMallCard = "MallCard/UpdateMallCard";

        /// <summary>
        /// 会员第三方CRM开卡列表
        /// </summary>
        internal const string GetUserCardThirdList = "MallCard/GetUserCardThirdList";
        /// <summary>
        /// 获取会员权益
        /// </summary>
        internal const string GetMemberPrivilege = "MallCard/GetMemberPrivilege";
        /// <summary>
        /// 获取用户积分列表
        /// </summary>
        internal const string GetBonusHistoryList = "MallCard/GetBonusHistoryList";
        /// <summary>
        /// 获取用户积分列表V2
        /// </summary>
        internal const string GetBonusHistoryListV2 = "MallCard/GetBonusHistoryListV2";
        /// <summary>
        /// 获取积分详细
        /// </summary>
        internal const string GetBonusHistoryDetails = "MallCard/GetBonusHistoryDetalls";

        /// <summary>
        /// 解除绑定会员卡
        /// </summary>
        internal const string UnBindMallCard = "MallCard/UnBindMallCard";

        /// <summary>
        /// 修改会员卡状态
        /// </summary>
        internal const string ChangeMallCardStatus = "MallCard/ChangeMallCardStatus";

        /// <summary>
        /// 根据会员手机号获取会员所在的商场的用户ID
        /// </summary>
        internal const string GetMallCardUserID = "MallCard/GetUserID";

        #endregion

        #region SMS
        /// <summary>
        /// 验证短信验证码正确性
        /// </summary>
        internal const string VerSMSCode = "SMS/VerSMSCode";
        /// <summary>
        /// 发送短信验证码
        /// </summary>
        internal const string SendSMSCode = "SMS/SendSMSCode";
        #endregion

        #region Mall
        /// <summary>
        /// Get商场
        /// </summary>
        internal const string GetMall = "Mall/GetMall";

        /// <summary>
        /// 获取升降级规则列表
        /// </summary>
        internal const string GetGradeChangeRuleList = "Mall/GetGradeChangeRuleList";

        /// <summary>
        /// 获取升降级规则列表V2
        /// </summary>
        internal const string GetGradeChangeRuleV2List = "MallCardUpDe/GetGradeChangeRuleV2List";

        /// <summary>
        /// 获取会员卡升级相差条件
        /// </summary>
        internal const string GetMallCardUpCondition = "MallCardUpDe/GetMallCardUpCondition";

        #endregion

        #region MallCardUpDe

        /// <summary>
        /// 会员升降级按现有升降级规则重新计算
        /// </summary>
        internal const string MallCardUpDeGradeRecalculate = "MallCardUpDe/MallCardUpDeGradeRecalculate";
        #endregion

        #region MallCardSetting
        /// <summary>
        /// Get会员卡设置
        /// </summary>
        internal const string GetMallCardSetting = "MallCardSetting/GetMallCardSetting";

        /// <summary>
        /// 开卡配置设置
        /// </summary>
        internal const string InitMallCardSetting = "MallCardSetting/InitMallCardSetting";

        /// <summary>
        /// 开卡字段初始化数据
        /// </summary>
        internal const string GetMallCardFieldsSetting = "MallCardSetting/GetMallCardFieldsSetting";

        /// <summary>
        /// Post会员卡设置
        /// </summary>
        internal const string PostMallCardSetting = "MallCardSetting/PostMallCardSetting";
        #endregion

        #region MemberCardConfig
        /// <summary>
        /// 初始化会员等级
        /// </summary>
        internal const string InitMemberCardConfig = "MemberCardConfig/InitMemberCardConfig";
        /// <summary>
        /// 查询商场会员卡集合
        /// </summary>
        internal const string GetMemberCardConfig = "MemberCardConfig/GetMemberCardConfig";
        /// <summary>
        /// 会员卡样变化通知
        /// </summary>
        internal const string MemberCardConfigNotify = "MemberCardConfig/MemberCardConfigNotify";
        /// <summary>
        /// 会员卡变化通知
        /// </summary>
        internal const string MallCardNotify = "MemberCardConfig/MallCardNotify";
        #endregion

        #region GetMemberState
        /// <summary>
        /// 查询会员创建状态（第三方CRM异步开卡提示）
        /// </summary>
        internal const string GetMemberState = "CRMSync/GetMemberState";
        #endregion
        #region ReCreateMallcard
        /// <summary>
        /// 重新开卡
        /// </summary>
        internal const string ReCreateMallcard = "CRMSync/ReCreateMallcard";
        #endregion

        #region GetNoticeFavoriteAndCheckinCount
        /// <summary>
        /// 获取未读消息数、关注品牌数、签到次数
        /// </summary>
        internal const string GetNoticeFavoriteAndCheckinCount = "User/GetNoticeFavoriteAndCheckinCount";
        #endregion


        #region CheckIn
        /// <summary>
        /// 签到前验证
        /// </summary>
        internal const string CheckInBefore = "Checkin/CheckInBefore";
        /// <summary>
        /// 签到
        /// </summary>
        internal const string CheckIn = "Checkin/CheckIn";
        /// <summary>
        /// 获取签到基础信息
        /// </summary>
        internal const string GetCheckinRuleBasicInfo = "Checkin/GetCheckinRuleBasicInfo";
        /// <summary>
        /// 关注企微
        /// </summary>
        internal const string CheckinFollowWecom = "Checkin/FollowWecom";
        #endregion

        #region ReCheckInReward
        /// <summary>
        /// 签到奖励重试
        /// </summary>
        internal const string ReCheckInReward = "Checkin/ReCheckInReward";
        #endregion


        #region UserCheckinDetail

        /// <summary>
        /// 用户签到详情
        /// </summary>
        internal const string UserCheckinDetail = "Checkin/UserCheckinDetail";
        #endregion



        #region GetUserCouponList

        /// <summary>
        /// 用户签到券奖励列表
        /// </summary>
        internal const string GetUserCouponList = "Checkin/GetUserCouponList";
        #endregion

        #region
        /// <summary>
        /// 用户签到奖励列表
        /// </summary>
        internal const string GetCheckinRewardList = "Checkin/GetCheckinRewardList";
        #endregion

        #region GetCoupon
        /// <summary>
        /// 券领取
        /// </summary>
        internal const string GetCoupon = "Checkin/GetCoupon";
        #endregion

        #region CheckinRecordList
        /// <summary>
        /// 签到列表
        /// </summary>
        internal const string CheckinRecordList = "Checkin/CheckinRecordList";
        #endregion

        #region GetCheckinType
        /// <summary>
        /// 查询当前匹配的签到类型
        /// </summary>
        internal const string GetCheckinType = "Checkin/GetCheckinType";
        #endregion

        #region GetCheckinRewardRuleList
        /// <summary>
        /// 获取签到奖励规则
        /// </summary>
        internal const string GetCheckinRewardRuleList = "Checkin/GetCheckinRewardRuleList";
        #endregion

        /// <summary>
        /// 获取签到奖励规则概要
        /// </summary>
        internal const string GetCheckinRewardRuleSummary = "Checkin/GetCheckinRewardRuleSummary";

        #region GetIsOpenCheckIn
        /// <summary>
        /// 验证签到开关是否开启
        /// </summary>
        internal const string GetIsOpenCheckIn = "Checkin/GetIsOpenCheckIn";
        #endregion

        #region Consume
        /// <summary>
        /// 消费积分预计算
        /// </summary>
        internal const string ConsumeBonusCheck = "Consume/ConsumeBonusCheck";

        /// <summary>
        /// 消费判重检查
        /// </summary>
        internal const string GetConsumeHistoryCheck = "Consume/GetConsumeHistoryCheck";

        /// <summary>
        /// 消费积分
        /// </summary>
        internal const string GetConsumeBonus = "Consume/GetConsumeBonus";

        /// <summary>
        /// 消费退
        /// </summary>
        internal const string ReturnConsume = "Consume/ReturnConsume";

        #endregion

        #region UserSNS
        /// <summary>
        /// 微信关注
        /// </summary>
        internal const string WxSubscribe = "UserSNSInfo/WxSubscribe";

        /// <summary>
        /// 微信取消关注
        /// </summary>
        internal const string CancleWxSub = "UserSNSInfo/CancleWxSub";
        /// <summary>
        /// 微信用户信息
        /// </summary>
        internal const string GetWxUserInfo = "UserSNSInfo/GetWxUserInfo";
        /// <summary>
        /// 集团商场微信登录
        /// </summary>
        internal const string GroupLoginWX = "UserSNSInfo/GroupLoginWX";

        #endregion

        #region UserGiftPackage
        /// <summary>
        /// 用户大礼包
        /// </summary>
        internal const string GetUserGiftPackage = "User/GetUserGiftPackage";

        #endregion

        #region RegisterPosTicket
        /// <summary>
        /// 拍照积分登记
        /// </summary>
        internal const string RegisterPosTicket = "Consume/RegisterPosTicket";
        #endregion

        #region GetConsumeConfig
        /// <summary>
        /// 获取消费积分配置
        /// </summary>
        internal const string GetConsumeConfig = "Consume/GetConsumeConfig";
        #endregion

        #region UpdateConBonus
        /// <summary>
        /// 批量标记消费积分满赠
        /// </summary>
        internal const string UpdateConBonus = "Consume/UpdateConBonus";
        #endregion

        #region 获取积分引导数据
        internal const string GetPreUserBonus = "Bonus/GetPreUserBonus";
        #endregion

        #region Test
        /// <summary>
        /// Test
        /// </summary>
        internal const string Test = "Test/Test1";
        /// <summary>
        /// Test
        /// </summary>
        internal const string Test2 = "Test/Test2";
        #endregion

        #region GetConsumeOrderDetail
        internal const string GetConsumeOrderDetail = "Consume/GetConsumeOrderDetail";
        #endregion

        #region GetConsumeBonusList
        internal const string GetConsumeBonusList = "Consume/GetConsumeBonusList";
        #endregion

        #region GetGroupConsumeBonusList
        internal const string GetGroupConsumeBonusList = "Consume/GetGroupConsumeBonusList";
        #endregion

        

        #region ReturnConsumeForOpen
        internal const string ReturnConsumeForOpen = "Consume/ReturnConsumeForOpen";
        #endregion

        #region ConsumeDiscard
        internal const string ConsumeDiscard = "Consume/ConsumeDiscard";
        #endregion

        #region GetShopReceiptTemplateList
        internal const string GetShopReceiptTemplateList = "ReceiptTemplate/GetShopReceiptTemplateList";
        #endregion

        #region CheckIsConsBonusOrFullGift
        internal const string CheckIsConsBonusOrFullGift = "Consume/CheckIsConsBonusOrFullGift";
        #endregion

        #region UserCardNotify
        internal const string UserCardNotify = "AlipayNotify/UserCardNotify";
        /// <summary>
        /// 支付宝用户取消授权通知
        /// </summary>
        internal const string UserAuthCancelNotify = "AlipayNotify/UserAuthCancelNotify";
        #endregion

        #region
        /// <summary>
        /// 用户到期积分
        /// </summary>
        internal const string GetUserExpiredBouns = "Bonus/GetUserExpiredBouns";

        #endregion
        /// <summary>
        /// 积分清零的积分计算或者积分清零操作
        /// </summary>
        internal const string BonusClear = "Bonus/BonusClear";
        /// <summary>
        /// 检查用户是否重复提交拍照积分
        /// </summary>
        internal const string CheckPosTicketBonusIsExist = "Bonus/CheckPosTicketBonusIsExist";
        /// <summary>
        /// 查询用户默认收货地址
        /// </summary>
        internal const string GetDefaultShippingAddres = "User/GetDefaultShippingAddres";

        internal const string UpdateOnlineMallCard = "MallCard/UpdateOnlineMallCard";
        /// <summary>
        /// 口碑外部权益推送
        /// </summary>
        internal const string AliPayMemberBenefit = "memberCardConfig/AliPayMemberBenefit";
        /// <summary>
        /// 添加UserSNSEvent信息
        /// </summary>
        internal const string AddUserSNSEvent = "UserSNSEvent/AddUserSNSEvent";
        /// <summary>
        /// 获取SNS用户 OpenID
        /// </summary>
        internal const string GetUserSNSInfo = "UserSNSInfo/GetUserSNSInfo";

        /// <summary>
        /// 批量获取会员信息
        /// </summary>
        internal const string GetBatchMallCard = "MallCard/GetBatchMallCard";

        /// <summary>
        /// 批量获取分页会员信息
        /// </summary>
        internal const string GetBatchPagingMallCard = "MallCard/GetBatchPagingMallCard";

        /// <summary>
        /// 批量获取SNS用户信息
        /// </summary>
        internal const string GetBatchUserSNSInfo = "UserSNSInfo/GetBatchUserSNSInfo";
        /// <summary>
        /// 查询用户多商场SNS用户信息
        /// </summary>
        internal const string GetUserSNSInfoByMallID = "UserSNSInfo/GetUserSNSInfoByMallID";

        /// <summary>
        /// 批量获取用户信息
        /// </summary>
        internal const string GetBatchUser = "User/GetBatchUser";

        /// <summary>
        /// 批量获取分页用户信息
        /// </summary>
        internal const string GetBatchPagingUser = "User/GetBatchPagingUser";
        /// <summary>
        /// 批量获取用户ID
        /// </summary>
        internal const string GetBatchUserID = "User/GetBatchUserID";

        /// <summary>
        /// 批量获取用户资料
        /// </summary>
        internal const string GetBatchUserInfo = "User/GetBatchUserInfo";

        internal const string AddMemberTag = "User/AddMemberTag";

        internal const string DeleteMemberTag = "User/DeleteMemberTag";
        /// <summary>
        /// 支付宝付费会员绑定Mallcoo会员
        /// </summary>
        internal const string BindAliPayVipMember = "MallCard/BindAliPayVipMember";
        /// <summary>
        /// 添加支付宝付费会员卡模板
        /// </summary>
        internal const string AddAliPayVipCardConfig = "MemberCardConfig/AddAliPayVipCardConfig";
        /// <summary>
        /// 根据用户ID获取会员标签
        /// </summary>
        internal const string GetMemberTagByUserID = "User/GetMemberTagByUserID";

        /// <summary>
        /// 获取商场待审核拍照积分数量
        /// </summary>
        internal const string GetWaitApprovePTBonus = "Bonus/GetWaitApprovePTBonus";
        /// <summary>
        /// 绑定Tmall会员
        /// </summary>
        internal const string BindTmallMember = "MallCard/BindTmallMember";
        /// 通过人脸获取用户信息
        /// </summary>
        /// <returns></returns>
        internal const string GetUserIDByFace = "MallFace/GetUserIDByFace";
        /// <summary>
        /// 根据手机号绑定人脸与用户关系
        /// </summary>
        /// <returns></returns>
        internal const string BindUserFaceByMobile = "MallFace/BindUserFaceByMobile";
        /// <summary>
        /// 提交众包审核单
        /// </summary>
        internal const string AddReceiptVerifyRecord = "ReceiptVerify/AddReceiptVerifyRecord";
        /// 获取用户签到信息集合
        /// </summary>
        /// <returns></returns>
        internal const string GetUserCheckInList = "Checkin/GetUserCheckInList";
        /// <summary>
        /// 会员变更通知
        /// </summary>
        internal const string MemberNotice = "MallCard/MemberNotice";
        /// <summary>
        /// 本地crm修改线上用户手机接口
        /// </summary>
        internal const string ChangeOnlineUserMobile = "LocalCRM/ChangeOnlineUserMobile";

        #region LocalCRM
        /// <summary>
        /// 本地crm等级变更发送mq
        /// </summary>
        internal const string MallCardUpGradeMQ = "LocalCRM/MallCardUpGradeMQ";
        /// <summary>
        /// 本地crm积分超上线事件
        /// </summary>
        internal const string SendBonusLimitMQ = "LocalCRM/SendBonusLimitMQ";
        /// <summary>
        /// 本地crm积分变更事件
        /// </summary>
        internal const string ModifyVipBonusMQ = "LocalCRM/ModifyVipBonusMQ";
        /// <summary>
        /// 本地crm修改线上用户手机事件
        /// </summary>
        internal const string ChangeUserMobileMQ = "LocalCRM/ChangeUserMobileMQ";
        /// <summary>
        /// 本地crm修改会员状态事件
        /// </summary>
        internal const string ChangeMallCardStatusMQ = "LocalCRM/ChangeMallCardStatusMQ";
        /// <summary>
        /// 本地crm会员新增事件
        /// </summary>
        internal const string AddMallCardMQ = "LocalCRM/AddMallCardMQ";
        /// <summary>
        /// 本地crm修改用户状态事件
        /// </summary>
        internal const string ChangeUserStatusMQ = "LocalCRM/ChangeUserStatusMQ";
        /// <summary>
        /// 本地crm修改用户资料事件
        /// </summary>
        internal const string ChangeUserInfoMQ = "LocalCRM/ChangeUserInfoMQ";
        /// <summary>
        /// 本地CRM消费积分事件
        /// </summary>
        internal const string ConsumeBonusMQ = "LocalCRM/ConsumeBonusMQ";
        /// <summary>
        /// 本地CRM退货退积分事件
        /// </summary>
        internal const string ReturnConsumeMQ = "LocalCRM/ReturnConsumeMQ";
        /// <summary>
        /// 本地CRM消费积分作废事件
        /// </summary>
        internal const string DiscardConsBonusMQ = "LocalCRM/DiscardConsBonusMQ";
        /// <summary>
        /// 本地CRM积分审核事件
        /// </summary>
        internal const string BonusVerifyMQ = "LocalCRM/BonusVerifyMQ";
        /// <summary>
        /// 本地crm用户黑白名单变更事件
        /// </summary>
        internal const string UserRiskMQ = "LocalCRM/UserRiskMQ";
        

        #endregion
        /// <summary>
        /// 获取第三方平台关联信息
        /// </summary>
        internal const string GetMemberCardConfigSNS = "MemberCardConfig/GetMemberCardConfigSNS";
        /// <summary>
        /// 获取会员标签（商场）
        /// </summary>
        internal const string GetMemberTagList = "User/GetMemberTagList";
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        internal const string GetUserAgreementConfig = "Agreement/GetUserAgreementConfig";
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        internal const string CheckUserAgreementConfirm = "Agreement/CheckUserAgreementConfirm";
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        internal const string UserAgreementConfirm = "Agreement/UserAgreementConfirm";
        #region GetGradeRecord
        /// <summary>
        /// 获取会员等级变更记录信息
        /// </summary>
        internal const string GetGradeRecord = "MallCard/GetGradeRecord";
        #endregion

        #region ReturnConsumeReward
        /// <summary>
        /// 消费奖励退(生成退货单据)
        /// </summary>
        internal const string ReturnConsumeReward = "Consume/ReturnConsumeReward";
        #endregion
        #region GetWaitApproveBonusLimit
        /// <summary>
        /// 获取商场待审核的超上限积分
        /// </summary>
        internal const string GetWaitApproveBonusLimit = "Bonus/GetWaitApproveBonusLimit";

        #endregion

        #region GetAliPayCRMConfig
        /// <summary>
        /// 获取支付宝会员卡配置
        /// </summary>
        internal const string GetAliPayCRMConfig = "AliPayCard/GetAliPayCRMConfig";
        #endregion

        #region AliPayCardUpgrade
        /// <summary>
        /// 保存支付宝项目级会员卡模板
        /// </summary>
        internal const string SaveAliPayProjectTemplate = "AliPayCard/SaveProjectTemplate";
        #endregion

        #region RegisterPosTicketBonus
        /// <summary>
        /// 拍照积分登记(暂MP后台调用&&返回Dto对象字段ID)
        /// </summary>
        internal const string RegisterPosTicketBonus = "Consume/RegisterPosTicketBonus";
        #endregion
        #region GetLightUID
        /// <summary>
        /// 获取lightuid
        /// </summary>
        internal const string GetLightUID = "User/GetLightUID";
        #endregion
        #region GetDynamicMemberNo
        /// <summary>
        /// 获取动态会员码
        /// </summary>
        internal const string GetDynamicMemberNo = "MallCard/GetDynamicMemberNo";
        #endregion

        #region 获取会员与第三方SNS平台关联
        /// <summary>
        /// 获取动态会员码
        /// </summary>
        internal const string GetMallCardSNS = "MallCard/GetMallCardSNS";
        #endregion

        /// <summary>
        /// 获取商场审核失败拍照积分数量
        /// </summary>
        internal const string GetFailPosTicketBonus = "Bonus/GetFailPosTicketBonus";

        /// <summary>
        /// 获取积分清零配置
        /// </summary>
        internal const string GetBonusClearConfig = "Bonus/GetBonusClearConfig";
        /// <summary>
        /// 线下积分审核回调接口
        /// </summary>
        internal const string CRMBonusVerifyCallBack = "Bonus/CRMBonusVerifyCallBack";
        /// <summary>
        /// 线下积分作废回调接口
        /// </summary>
        internal const string CRMBonusInvalidCallBack = "Bonus/CRMBonusInvalidCallBack";
        /// <summary>
        /// 获取用户积分清零明细
        /// </summary>
        internal const string GetClearBonusDetail = "Bonus/GetClearBonusDetail";
        /// <summary>
        /// 获取会员信息-根据动态会员码
        /// </summary>
        internal const string GetMallCardByDynamicMemberNo = "MallCard/GetMallCardByDynamicMemberNo";
        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        internal const string GetMallCardPreDeCondition = "MallCardUpDe/GetMallCardPreDeCondition";
        /// <summary>
        /// 获取异步开卡信息
        /// </summary>
        internal const string GetAsyncOpenCard = "MallCard/GetAsyncOpenCard";
        /// <summary>
        /// 支付宝小程序登录
        /// </summary>
        internal const string LoginAliPayMini = "AliPayCard/LoginAliPayMini";
        /// <summary>
        /// 集团商场支付宝登录-集团切换商场
        /// </summary>
        internal const string GroupLoginAliPayMini = "AliPayCard/GroupLoginAliPayMini";

        /// <summary>
        /// Post用户
        /// </summary>
        internal const string PostUserV2 = "User/PostUserV2";

        #region GetLightUser
        /// <summary>
        /// 获取LightUser
        /// </summary>
        internal const string GetLightUser = "User/GetLightUser";
        #endregion

        /// <summary>
        /// 支付宝自动积分授权
        /// </summary>
        internal const string AutoIntegralAuth = "AliPayCard/AutoIntegralAuth";

        /// <summary>
        /// 获取支付宝自动积分授权
        /// </summary>
        internal const string GetAutoIntegralAuth = "AliPayCard/GetAutoIntegralAuth";

        /// <summary>
        /// 删除支付宝自动积分授权
        /// </summary>
        internal const string DelAutoIntegralAuth = "AliPayCard/DelAutoIntegralAuth";

        /// <summary>
        /// 添加支付宝积分清零消息发送任务
        /// </summary>
        internal const string AddBonusClearSendMeassgeTask = "AliPayCard/AddBonusClearSendMeassgeTask";

        /// <summary>
        /// 用户SNSToken变更
        /// </summary>
        internal const string UserSNSTokenNotify = "UserSNSToken/UserSNSTokenNotify";
        /// <summary>
        /// 获取用户SNSToken
        /// </summary>
        internal const string GetUserSNSToken = "UserSNSToken/GetUserSNSToken";
        /// <summary>
        /// 获取用户积分清零计划
        /// </summary>
        internal const string GetUserExpiredBounsPlan = "Bonus/GetUserExpiredBounsPlan";
        /// <summary>
        /// 会员注销(暂后台使用)-只注销会员
        /// </summary>
        internal const string LoginOffMallCard = "MallCard/LoginOffMallCard";
        /// <summary>
        /// 云闪付小程序登录
        /// </summary>
        internal const string LoginYunShanFuMini = "YunShanFu/LoginYunShanFuMini";
        /// <summary>
        /// 云闪付删卡回调
        /// </summary>
        internal const string YunshanfuUserCardNotify = "YunshanfuNotify/YunshanfuUserCardNotify";
        
        /// <summary>
        /// 云闪付用户取消授权通知
        /// </summary>
        internal const string YunshanfuUserAuthCancelNotify = "YunshanfuNotify/UserAuthCancelNotify";
        
        /// <summary>
        /// 用户自动积分授权创建
        /// </summary>
        internal const string AutoIntegralAuthSNSCreate = "AutoIntegralAuthSNS/Create";
        /// <summary>
        /// 用户自动积分授权是否已授权
        /// </summary>
        internal const string AutoIntegralAuthSNSExists = "AutoIntegralAuthSNS/Exists";
        /// <summary>
        /// 添加保级记录
        /// </summary>
        internal const string AddProtectionRecord = "MallCardUpDe/AddProtectionRecord";

        #region { User Auth Code }

        /// <summary>
        /// 生成用户授权码
        /// </summary>
        internal const string UserAuthCodeCreate = "UserAuthCode/Create";
        
        /// <summary>
        /// 使用用户授权码（并校验）
        /// </summary>
        internal const string UserAuthCodeUse = "UserAuthCode/Use";

        #endregion

        #region 用户协议V2
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        internal const string GetUserAgreementConfigV2 = "AgreementV2/GetUserAgreementConfigV2";
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        internal const string CheckUserAgreementConfirmV2 = "AgreementV2/CheckUserAgreementConfirmV2";
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        internal const string UserAgreementConfirmV2 = "AgreementV2/UserAgreementConfirmV2";
        #endregion

        /// <summary>
        /// 会员卡等级保级成功提醒
        /// </summary>
        internal const string MallCardGradeRetain = "LocalCRM/MallCardGradeRetain";

        /// <summary>
        /// 获取会员最近一次等级变更记录信息
        /// </summary>
        internal const string GetLastGradeRecord = "MallCard/GetLastGradeRecord";

        /// <summary>
        /// 验证Token
        /// </summary>
        internal const string CheckToken = "UserToken/CheckToken";

        /// <summary>
        ///  获取升降级规则列表(新版)
        /// </summary>
        internal const string GetNewGradeChangeRuleList = "MallCardUpDe/GetNewGradeChangeRuleList";

        /// <summary>
        /// 获取会员预降级记录(新版)
        /// </summary>
        internal const string GetNewMallCardPreDeCondition = "MallCardUpDe/GetNewMallCardPreDeCondition";

        #region 微信会员卡
        /// <summary>
        /// 微信会员卡激活事件通知
        /// </summary>
        internal const string UserOpenCardNotify = "WinxinNotify/UserOpenCardNotify";
        /// <summary>
        /// 微信小白盒半屏拉新激活通知
        /// </summary>
        internal const string MemberCardActivateNotify = "WinxinNotify/MemberCardActivateNotify";
        /// <summary>
        /// 微信会员卡管理通知（暂时为删卡通知）
        /// </summary>
        internal const string UserCardManageNotify = "WinxinNotify/UserCardManageNotify";
        /// <summary>
        /// 获取微信会员卡配置
        /// </summary>
        internal const string GetWxMemberCardConfig = "WxMemberCard/GetWxMemberCardConfig";
        /// <summary>
        /// 微信会员卡变化通知
        /// </summary>
        internal const string WxMemberConfigNotify = "WxMemberCard/WxMemberConfigNotify";
        #endregion

        /// <summary>
        /// 绑定用户与SNS关系
        /// </summary>
        internal const string BindUserAndUserSNSInfo = "User/BindUserAndUserSNSInfo";
        /// <summary>
        /// 获取SNS用户OpenID
        /// </summary>
        internal const string GetNewUserSNSInfo = "UserSNSInfo/GetNewUserSNSInfo";

        #region 用户隐私协议
        /// <summary>
        /// 获取用户隐私协议
        /// </summary>
        internal const string GetPrivacyAgreement = "PrivacyAgreement/GetPrivacyAgreement";
        /// <summary>
        /// 用户隐私协议授权
        /// </summary>
        internal const string PrivacyAgreementAuth = "PrivacyAgreement/PrivacyAgreementAuth";
        /// <summary>
        /// 隐私协议撤回
        /// </summary>
        internal const string PrivacyAgreementRevoke = "PrivacyAgreement/PrivacyAgreementRevoke";
        /// <summary>
        /// 查询用户是否已授权隐私协议
        /// </summary>
        internal const string CheckUserPrivacyAuth = "PrivacyAgreement/CheckUserPrivacyAuth";
        #endregion
        /// <summary>
        /// 获取微信会员卡业务配置
        /// </summary>
        internal const string GetWxMemberBusConfig = "WxMemberCard/GetWxMemberBusConfig";

        /// <summary>
        /// 小票识别接口
        /// </summary>
        internal const string ReceiptDiscern = "Discern/ReceiptDiscern";

        #region 新版协议接口
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        internal const string GetNewUserAgreementConfig = "AgreementV3/GetNewUserAgreementConfig";
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        internal const string NewCheckUserAgreementConfirm = "AgreementV3/NewCheckUserAgreementConfirm";
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        internal const string NewUserAgreementConfirm = "AgreementV3/NewUserAgreementConfirm";
        /// <summary>
        /// 获取用户协议内容
        /// </summary>
        internal const string GetUserAgreementContent = "AgreementV3/GetUserAgreementContent";
        /// <summary>
        /// 获取用户隐私协议
        /// </summary>
        internal const string GetNewPrivacyAgreement = "PrivacyAgreementV2/GetNewPrivacyAgreement";
        /// <summary>
        /// 获取隐私协议内容
        /// </summary>
        internal const string GetPrivacyAgreementContent = "PrivacyAgreementV2/GetPrivacyAgreementContent";
        #endregion

        /// <summary>
        /// 查询用户资料修改记录
        /// </summary>
        internal const string GetUserInfoChangeHistory = "MallCard/GetUserInfoChangeHistory";
        /// <summary>
        /// 查询用户资料修改记录明细
        /// </summary>
        internal const string GetUserInfoChangeItems = "MallCard/GetUserInfoChangeItems";
        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        internal const string GetGradeCommentConfig = "MallCard/GetGradeCommentConfig";

        /// <summary>
        /// 查询消费积分汇总(批量)
        /// </summary>
        internal const string GetConsBonusSumBatch = "MallCard/GetConsBonusSumBatch";
        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        internal const string GetConsumeAmonutSum = "MallCard/GetConsumeAmonutSum";

        #region 招商融合定制相关
        internal const string ZsskGetHuiDouList = "MallCard/ZsskGetHuiDouList";

        internal const string ZsskGetHuiDouDetail= "MallCard/ZsskGetHuiDouDetail";

        internal const string ZsskGetCrmUserBonusDetailList = "MallCard/GetCrmUserBonusDetailList";
        #endregion


        /// <summary>
        /// 获取高级配置
        /// </summary>
        internal const string GetAdvanceConfig = "Consume/GetAdvanceConfig ";

        /// <summary>
        /// 获取风控中心分级处置配置
        /// </summary>
        internal const string GetUserRiskCenterDisposeConfig = "User/GetUserRiskCenterDisposeConfig ";

        /// <summary>
        /// 解绑SNSInfo关系
        /// </summary>
        internal const string UnBindUserSNSInfo = "UserSNSInfo/UnBindUserSNSInfo ";

        /// <summary>
        /// 抖音无感积分可积分判定
        /// </summary>
        internal const string DouyinCheckPointsEligible = "DouYin/CheckPointsEligible ";

        /// <summary>
        /// 校验抖音账户与商场（项目）是否匹配
        /// </summary>
        internal const string DouyinCheckMallAccount = "DouYin/CheckMallAccount ";


        #region 作废原因配置
        /// <summary>
        /// 获取作废原因配置
        /// </summary>
        internal const string GetBonusDiscardReason = "Bonus/GetBonusDiscardReason";
        #endregion


    }
}
