package com.jd.mallcoo.open.api.web.client.user;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.open.api.web.client.user.request.*;
import com.jd.mallcoo.open.api.web.client.user.response.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 用户中心API客户端
 */
@RetrofitClient(baseUrl = "${user.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface UserApi {

    /**
     * 获取会员卡信息
     */
       @POST("MallCard/GetMallCard")
       ResultVO<MallCardModel> getMallCard(@Body MallCardGetRequest request);

    /**
     * 批量获取用户信息
     */
    @POST("User/GetUserBatch")
    ResultVO<UserBatchModel> getUserBatch(@Body GetUserBatchRequest request);

    /**
     * 修改会员积分
     */
    @POST("Bonus/ModifyVipBonus")
    ResultVO<BonusResultModel> modifyVipBonus(@Body BonusPostRequest request);

    /**
     * 回滚积分
     */
    @POST("Bonus/ModifyVipBonusRevoke")
    ResultVO<BonusResultModel> modifyVipBonusRevoke(@Body ModifyVipBonusRevokeRequest request);

    /**
     * 获取积分历史
     */
    @POST("MallCard/GetBonusHistoryList")
    ResultVO<BonusHistoryModel> getBonusHistoryList(@Body BonusHistoryRequest request);

    /**
     * 获取用户即将过期积分
     */
    @POST("Bonus/GetUserExpiredBouns")
    ResultVO<ExpiredBonusModel> getUserExpiredBonus(@Body UserExpiredBonusRequest request);

    /**
     * CRM积分变更通知
     */
    @POST("LocalCRM/ModifyVipBonusMQ")
    ResultVO<Void> modifyVipBonusMQ(@Body ModifyVipBonusMQRequest request);

    /**
     * 更新CRM消费积分
     */
    @POST("Bonus/UpdateCRMConsumeBonus")
    ResultVO<Void> updateCRMConsumeBonus(@Body UpdateCRMConsumeBonusRequest request);

    /**
     * 更新CRM消费积分V2
     */
    @POST("Bonus/UpdateCRMConsumeBonusV2")
    ResultVO<Void> updateCRMConsumeBonusV2(@Body UpdateCRMConsumeBonusV2Request request);

    /**
     * CRM积分处理回调
     */
    @POST("Bonus/CRMBonusVerifyCallBack")
    ResultVO<Void> crmBonusVerifyCallback(@Body CRMBonusVerifyCallBackRequest request);

    /**
     * 发送积分超限MQ
     */
    @POST("LocalCRM/SendBonusLimitMQ")
    ResultVO<Void> sendBonusLimitMQ(@Body SendBonusLimitMQRequest request);

    // ========== 会员卡配置相关 ==========

    /**
     * 获取会员卡配置
     */
    @POST("MemberCardConfig/GetMemberCardConfig")
    ResultVO<List<MemberCardConfigModel>> getMemberCardConfig(@Body MemberCardConfigRequest request);

    // ========== 获取开放平台用户信息 ==========

    /**
     * 获取开放平台用户信息
     */
    @POST("User/GetUserForOpen")
    ResultVO<UserCModelForOpen> getUserForOpen(@Body GetUserForOpenRequest request);

    // ========== 开卡相关 ==========

    /**
     * 通过手机号开卡
     */
    @POST("User/CreateMallCardForOpen")
    ResultVO<OpenByMobileResponse> openByMobile(@Body OpenByMobileRequest request);

    /**
     * 通过手机号和会员卡类型开卡
     */
    @POST("User/CreateMallCardForOpen")
    ResultVO<Long> openByMallCardTypeID(@Body OpenByMallCardTypeIDRequest request);

    // ========== 获取用户信息 ==========

    /**
     * 获取用户信息
     */
    @POST("User/GetUser")
    ResultVO<UserModel> getUser(@Body GetUserRequest request);

    // ========== 消费积分相关 ==========

    /**
     * 获取消费积分列表
     */
    @POST("Consume/GetConsumeBonusList")
    ResultVO<ConsumeBonusListResponse> getConsumeBonusList(@Body GetConsumeBonusRequest request);

    /**
     * 检查是否消费积分或满赠
     */
    @POST("Consume/CheckIsConsBonusOrFullGift")
    ResultVO<ConsBonusFullGiftResponse> checkIsConsBonusOrFullGift(@Body ConsBonusFullGiftRequest request);

    /**
     * 退货退积分
     */
    @POST("Consume/ReturnConsumeForOpen")
    ResultVO<ReturnConsumeResponse> returnConsumeForOpen(@Body ReturnConsumeForOpenRequest request);

    /**
     * 积分审核MQ
     */
    @POST("LocalCRM/BonusVerifyMQ")
    ResultVO<Void> bonusVerifyMQ(@Body BonusVerifyMQRequest request);

    /**
     * 消费积分MQ
     */
    @POST("LocalCRM/ConsumeBonusMQ")
    ResultVO<Void> consumeBonusMQ(@Body ConsumeBonusMQRequest request);

    /**
     * 作废消费积分MQ
     */
    @POST("LocalCRM/DiscardConsBonusMQ")
    ResultVO<Void> discardConsBonusMQ(@Body DiscardConsBonusMQRequest request);

    // ========== 会员高级信息相关 ==========

    /**
     * 变更会员卡状态
     */
    @POST("MallCard/ChangeMallCardStatus")
    ResultVO<Void> changeMallCardStatus(@Body ChangeMallCardStatusRequest request);

    /**
     * 更新会员卡
     */
    @POST("MallCard/UpdateMallCard")
    ResultVO<Void> updateMallCard(@Body UpdateMallCardRequest request);

    /**
     * 会员升级MQ
     */
    @POST("LocalCRM/MallCardUpGradeMQ")
    ResultVO<Void> mallCardUpGradeMQ(@Body MallCardUpGradeMQRequest request);

    /**
     * 会员信息变更通知
     */
    @POST("MallCard/MemberNotice")
    ResultVO<Void> memberNotice(@Body MemberNoticeRequest request);

    /**
     * 提交用户资料
     */
    @POST("User/PostUser")
    ResultVO<Void> postUser(@Body UserPostRequestV2 request);

    /**
     * 新增用户（开放平台）
     * 对应 C# APIClient.PostUserForOpenAsync -> "User/PostUserForOpen"
     */
    @POST("User/PostUserForOpen")
    ResultVO<UserPostResponse> postUserForOpen(@Body UserPostRequestV2 request);

    /**
     * 通过手机号给会员打标签
     * 对应 C# APIClient.AddMemberTagAsync -> "User/AddMemberTag"
     */
    @POST("User/AddMemberTag")
    ResultVO<Void> addMemberTag(@Body AddMemberTagRequest request);

    /**
     * 通过手机号删除会员标签
     * 对应 C# APIClient.DeleteMemberTagAsync -> "User/DeleteMemberTag"
     */
    @POST("User/DeleteMemberTag")
    ResultVO<Void> deleteMemberTag(@Body DeleteMemberTagRequest request);

    /**
     * 修改线上会员手机号
     */
    @POST("LocalCRM/ChangeOnlineUserMobile")
    ResultVO<Void> changeOnlineUserMobile(@Body ChangeOnlineUserMobileRequest request);

    /**
     * 开卡MQ
     */
    @POST("LocalCRM/AddMallCardMQ")
    ResultVO<Void> addMallCardMQ(@Body AddMallCardMQRequest request);

    /**
     * 修改用户资料MQ
     */
    @POST("LocalCRM/ChangeUserInfoMQ")
    ResultVO<Void> changeUserInfoMQ(@Body ChangeUserInfoMQRequest request);

    /**
     * 修改用户状态MQ
     */
    @POST("LocalCRM/ChangeUserStatusMQ")
    ResultVO<Void> changeUserStatusMQ(@Body ChangeUserStatusMQRequest request);

    /**
     * 修改会员状态MQ
     */
    @POST("LocalCRM/ChangeMallCardStatusMQ")
    ResultVO<Void> changeMallCardStatusMQ(@Body ChangeMallCardStatusMQRequest request);

    /**
     * 修改用户手机号MQ
     */
    @POST("LocalCRM/ChangeUserMobileMQ")
    ResultVO<Void> changeUserMobileMQ(@Body ChangeUserMobileMQRequest request);

    /**
     * 修改用户风险类型MQ
     */
    @POST("LocalCRM/UserRiskMQ")
    ResultVO<Void> userRiskMQ(@Body UserRiskMQRequest request);

    /**
     * 会员保级事件
     */
    @POST("LocalCRM/MallCardGradeRetain")
    ResultVO<Void> mallCardGradeRetain(@Body MallCardGradeRetainRequest request);

}
