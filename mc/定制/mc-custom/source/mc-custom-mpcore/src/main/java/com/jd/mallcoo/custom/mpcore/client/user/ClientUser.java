package com.jd.mallcoo.custom.mpcore.client.user;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMcAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
@RetrofitClient(baseUrl = "${user.service.url:http://localhost:8080}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientUser
{
    /**
     * 获取用户信息
     * @param request
     * @return
     */
    @POST("User/GetUser")
    BaseMcAPIResponse<UserCModel> getUser(@Body GetUserRequest request);

    /**
     * 添加保级记录
     * @param request
     * @return
     */
    @POST("MallCardUPDe/AddProtectionRecord")
    BaseMcAPIResponse addProtectionRecord(@Body AddProtectionRecordRequest request);


    @POST("MemberCardConfig/GetMemberCardConfig")
    BaseMcAPIResponse<List<MemberCardConfigModel>> GetMemberCardConfig(@Body GetMemberCardConfigRequest request);
    /**
     * 获取商场卡级
     * @param request
     * @return
     */
    @POST("MemberCardConfig/GetMemberCardConfig")
    BaseMcAPIResponse<List<MemberCardConfigModel>> getMemberCardConfig(@Body GetMemberCardConfigRequest request);
    /**
     * 获取会员数据
     * @param request
     * @return
     */
    @POST("MallCard/GetMallCard")
    BaseMcAPIResponse<GetMallCardResponse> getMallCard(@Body GetMallCardRequest request);
  /**
    /**
     * 添加会员标签
     * @param request
     * @return
     */
    @POST("User/AddMemberTag")
    BaseMcAPIResponse  addMemberTag(@Body AddMemberTagRequest request);
    /**
     * 获取商场标签列表
     * @param request
     * @return
     */
    @POST("User/GetMemberTagList")
    BaseMcAPIResponse<List<MemberTagCModel>>  getMemberTagList(@Body GetMemberTagListRequest request);

    /**
     * 更新会员信息
     * @param request
     * @return
     */
    @POST("/MallCard/UpdateMallCard")
    BaseMcAPIResponse updateMallCard(@Body UpdateMallCardRequest request);

    /**
     * 更新用户信息
     * @param request
     * @return
     */
    @POST("/User/PostUser")
    BaseMcAPIResponse postUser(@Body PostUserRequest request);



    /**
     * 获取清零积分计划
     * @param request
     * @return
     */
    @POST("Bonus/GetUserExpiredBounsPlan")
    BaseMcAPIResponse<List<UserExpiredBonusPlanModel>> getUserExpiredBonusPlan(@Body UserExpiredBonusPlanRequest request);

    /**
     * 增减积分
     * @param request
     * @return
     */
    @POST("Bonus/ModifyVipBonus")
    BaseMcAPIResponse<BonusPostModel> ModifyVipBonus(@Body BonusPostRequest request);

    /**
     * 批量增减积分
     * @param request
     * @return
     */
    @POST("Bonus/ModifyVipBonusBatch")
    BaseMcAPIResponse<ModifyVipBonusBatchResponse> ModifyVipBonusBatch(@Body ModifyVipBonusBatchRequest request);

    /**
     * 增减积分回滚
     * @param request
     * @return
     */
    @POST("Bonus/ModifyVipBonusRevoke")
    BaseMcAPIResponse<ModifyVipBonusRevokeModel> ModifyVipBonusRevoke(@Body ModifyVipBonusRevokeRequest request);

    /**
     * 获取集团消费积分
     * @param request
     * @return
     */
    @POST("Consume/GetGroupConsumeBonusList")
    BaseMcAPIResponse<ConsumeBonusModel> GetGroupConsumeBonusList(@Body  GetGroupConsumeBonusModelRequest request);

    /**
     * 获取会员最近一次等级变更记录信息
     * @param request
     * @return
     */
    @POST("MallCard/GetLastGradeRecord")
    BaseMcAPIResponse<GradeRecordCModel> GetLastGradeRecord(@Body GetGradeRecordRequest request);

    /**
     * 批量获取uid
     * @param request
     * @return
     */

    @POST("User/GetUserBatch")
    BaseMcAPIResponse<UserBatchDicCModel> GetUserBatch(@Body GetUserBatchRequest request);

    /**
     * 获取会员卡升级相差条件
     * @param request
     * @return
     */
    @POST("MallCardUpDe/GetMallCardUpCondition")
    BaseMcAPIResponse<GradeMarginConditionModel> GetMallCardUpCondition(@Body GradeMarginConditionModelRequest request);

    /**
     * 获取用户到期积分
     * @param request
     * @return
     */
    @POST("Bonus/GetUserExpiredBouns")
    BaseMcAPIResponse<UserExpiredBounsModel> GetUserExpiredBouns(@Body UserExpiredBounsRequest request);

    /**
     * 获取会员预降级记录
     * @param request
     * @return
     */
    @POST("MallCardUpDe/GetNewMallCardPreDeCondition")
    BaseMcAPIResponse<MallCardPreDeConditionModel> GetMallCardPreDeCondition(@Body GetMallCardPreDeConditionRequest request);

    /**
     * 获取用户标签
     * @param request
     * @return
     */
    @POST("User/GetMemberTagByUserID")
    BaseMcAPIResponse<GetMemberTagByUserIDResponse> GetMemberTagByUserID(@Body GetMemberTagByUserIDRequest request);


    /**
     * 删除会员标签
     * @param request
     * @return
     */
    @POST("User/DeleteMemberTag")
    BaseMcAPIResponse DeleteMemberTag(@Body DeleteMemberTagRequest request);

    /**
     * 获取用户资料配置
     * @param request
     * @return
     */
    @POST("MallCardSetting/GetMallCardSetting")
    BaseMcAPIResponse<MallCardSettingCModel> GetMallCardSetting(@Body MallCardSettingGetRequest request);

    /**
     * 消费积分
     * @param request
     * @return
     */
    @POST("Spend/ConsumeV2")
    BaseMcAPIResponse<SpendConsumeModel> SpendConsumeV2(@Body SpendConsumeRequest request);
}
