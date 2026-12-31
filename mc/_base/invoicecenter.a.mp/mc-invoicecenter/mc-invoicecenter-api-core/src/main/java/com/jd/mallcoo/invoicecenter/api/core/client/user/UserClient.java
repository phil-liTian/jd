package com.jd.mallcoo.invoicecenter.api.core.client.user;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.invoicecenter.api.core.client.base.BaseResponse;
import com.jd.mallcoo.invoicecenter.api.core.client.user.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 11:17
 * @desc : 文件描述
 */
@RetrofitClient(baseUrl = "${user.service.url:http://user.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface UserClient {

    /**
     * 查詢用戶
     * @param request
     * @return
     */
    @POST("User/GetUser")
    BaseResponse<UserCModel> getUser(@Body GetUserRequest request);

    /**
     * 查詢會員卡
     * @param request
     * @return
     */
    @POST("MallCard/GetMallCard")
    BaseResponse<GetMallCardResponse> getMallCard(@Body GetMallCardRequest request);

   /**
     * 增减积分
     * @param request
     * @return
     */
    @POST("Bonus/ModifyVipBonus")
    BaseResponse<BonusPostModel>  ModifyVipBonus(@Body BonusPostRequest request);

    /**
     * 增减积分回滚
     * @param request
     * @return
     */
    @POST("Bonus/ModifyVipBonusRevoke")
    BaseResponse<ModifyVipBonusRevokeModel> ModifyVipBonusRevoke(@Body ModifyVipBonusRevokeRequest request);


    @POST("Bonus/GetBonus")
    BaseResponse<BonusCModel> GetBonus(@Body BonusGetRequest request);

    /**
     * 获取项目卡级
     * @param request
     * @return
     */
    @POST("MemberCardConfig/GetMemberCardConfig")
    BaseResponse<List<MemberCardConfigModel>> getMemberCardConfig(@Body GetMemberCardConfigRequest request);


    /**
     * 获取SNSInfo
     * @param request
     * @return
     */
    @POST("UserSNSInfo/GetUserSNSInfo")
    BaseResponse<UserSNSInfoModel> getUserSNSInfo(@Body GetUserSNSInfoRequest request);

    /**
     * 获取微信用户信息
     * @param request
     * @return
     */
    @POST("UserSNSInfo/GetWxUserInfo")
    BaseResponse<WxUserInfoModel> getWxUserInfo(@Body GetUserSNSInfoRequest request);
}