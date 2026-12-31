package com.jd.mallcoo.custom.core.client.user;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${user.service.url:http://user.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface ClientUser {

    @POST("User/GetUser")
    UserBaseResponse<UserCModel> getUser(@Body GetUserRequest request);

    @POST("MallCard/GetMallCard")
    UserBaseResponse<GetMallCardResponse> getMallCard(@Body GetMallCardRequest request);

    /**
     * 获取清零积分计划
     * @param request
     * @return
     */
    @POST("Bonus/GetUserExpiredBounsPlan")
    UserBaseResponse<List<UserExpiredBonusPlanModel>> getUserExpiredBonusPlan(@Body UserExpiredBonusPlanRequest request);
    /**
     * 增减积分
     * @param request
     * @return
     */
    @POST("Bonus/ModifyVipBonus")
    UserBaseResponse<BonusPostModel>  ModifyVipBonus(@Body BonusPostRequest request);

    /**
     * 增减积分回滚
     * @param request
     * @return
     */
    @POST("Bonus/ModifyVipBonusRevoke")
    UserBaseResponse<ModifyVipBonusRevokeModel> ModifyVipBonusRevoke(@Body ModifyVipBonusRevokeRequest request);


    @POST("Bonus/GetBonus")
    UserBaseResponse<BonusCModel> GetBonus(@Body BonusGetRequest request);

    /**
     * 更新会员信息
     * @param request
     * @return
     */
    @POST("/MallCard/UpdateMallCard")
    UserBaseResponse updateMallCard(@Body UpdateMallCardRequest request);

    /**
     * 更新会员信息
     * @param request
     * @return
     */
    @POST("/MallCard/PostMallCard")
    UserBaseResponse<UserLoginCModel> postMallCard(@Body PostMallCardRequest request);

    /**
     * 更新用户信息
     * @param request
     * @return
     */
    @POST("/User/PostUser")
    UserBaseResponse postUser(@Body PostUserRequest request);

    /**
     * 获取商场卡级
     * @param request
     * @return
     */
    @POST("MemberCardConfig/GetMemberCardConfig")
    UserBaseResponse<List<MemberCardConfigModel>> getMemberCardConfig(@Body GetMemberCardConfigRequest request);


    /**
     * 添加保级记录
     * @param request
     * @return
     */
    @POST("MallCardUPDe/AddProtectionRecord")
    UserBaseResponse addProtectionRecord(@Body AddProtectionRecordRequest request);


    /**
     * 添加会员标签
     * @param request
     * @return
     */
    @POST("User/AddMemberTag")
    UserBaseResponse addMemberTag(@Body AddMemberTagRequest request);

    /**
     * 删除会员标签
     * @param request
     * @return
     */
    @POST("User/DeleteMemberTag")
    UserBaseResponse DeleteMemberTag(@Body DeleteMemberTagRequest request);

    /**
     * 获取用户标签
     * @param request
     * @return
     */
    @POST("User/GetMemberTagByUserID")
    UserBaseResponse<GetMemberTagByUserIDResponse> GetMemberTagByUserID(@Body GetMemberTagByUserIDRequest request);


    /**
     * 退货退积分
     * @param request
     * @return
     */
    @POST("Consume/ReturnConsumeForOpen")
    UserBaseResponse<ReturnConsume> ReturnConsumeForOpen(@Body ReturnConsumeForOpenRequest request);

    /**
     * 获取SNSInfo
     * @param request
     * @return
     */
    @POST("UserSNSInfo/GetUserSNSInfo")
    UserBaseResponse<UserSNSInfoModel> getUserSNSInfo(@Body GetUserSNSInfoRequest request);

    /**
     * 注销用户
     * @param request
     * @return
     */
    @POST("User/LoginOff")
    UserBaseResponse loginOff(@Body LoginOffRequest request);

    /**
     * 获取微信用户信息
     * @param request
     * @return
     */
    @POST("UserSNSInfo/GetWxUserInfo")
    UserBaseResponse<WxUserInfoModel> getWxUserInfo(@Body GetUserSNSInfoRequest request);

    /**
     * 查询会员消费列表
     * @param request
     * @return
     */
    @POST("Consume/GetConsumeBonusList")
    UserBaseResponse<ConsumeBonusListModel> GetConsumeBonusList(@Body GetConsumeBonusListRequest request);

    /**
     * 发送短信验证码
     * @param request
     * @return
     */
    @POST("SMS/SendSMSCode")
    UserBaseResponse<Integer> SendSMSCode(@Body SendSMSCodeRequest request);

    /**
     * 验证短信验证码正确性
     * @param request
     * @return
     */
    @POST("SMS/VerSMSCode")
    UserBaseResponse<Integer> VerSMSCode(@Body VerSMSCodeRequest request);

    /**
     * 消费积分
     * @param request
     * @return
     */
    @POST("Spend/ConsumeV2")
    UserBaseResponse<SpendConsumeModel> SpendConsumeV2(@Body SpendConsumeRequest request);


    /**
     * 查询消费积分
     * @param request
     * @return
     */
    @POST("Consume/GetConsumeOrderDetail")
    UserBaseResponse<GetConsumeOrderModel> GetConsumeOrderDetail(@Body RequestModelConsume request);


    @POST("MallCardUpDe/GetNewMallCardPreDeCondition")
    UserBaseResponse<GetNewMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(@Body GetNewMallCardPreDeConditionRequest request);

    /**
     * 根据动态会员码获取会员数据
     * @param request
     * @return
     */
    @POST("MallCard/GetMallCardByDynamicMemberNo")
    UserBaseResponse<GetMallCardResponse> GetMallCardByDynamicMemberNo(@Body GetMallCardByDynamicMemberNoRequest request);

    /**
     * 获取用户到期积分
     * @param request
     * @return
     */
    @POST("Bonus/GetUserExpiredBouns")
    UserBaseResponse<UserExpiredBounsModel> GetUserExpiredBouns(@Body UserExpiredBounsRequest request);

    /**
     * 查询升降级规则
     * @param request
     * @return
     */
    @POST("MallCardUpDe/GetGradeChangeRuleV2List")
    UserBaseResponse<List<GradeChangeRuleV2Model>> GetGradeChangeRuleV2List(@Body GetGradeChangeRuleV2ListRequest request);
}
