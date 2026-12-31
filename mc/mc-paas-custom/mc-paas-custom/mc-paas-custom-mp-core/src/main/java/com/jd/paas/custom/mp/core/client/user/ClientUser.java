package com.jd.paas.custom.mp.core.client.user;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.mp.core.client.user.dto.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 15:35
 * @Desc 用户中心客户端
 */
@RetrofitClient(baseUrl = "${user.service.url:http://user.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface ClientUser {

    /**
     * 查询用户信息
     * @param request
     * @return
     */
    @POST("User/GetUser")
    UserBaseResponse<UserCModel> getUser(@Body GetUserRequest request);

    /**
     * 查询会员积分
     * @param request
     * @return
     */
    @POST("MallCard/GetMallCard")
    UserBaseResponse<GetMallCardResponse> getMallCard(@Body GetMallCardRequest request);

    /**
     * 查询会员消费列表
     * @param request
     * @return
     */
    @POST("Consume/GetConsumeBonusList")
    UserBaseResponse<ConsumeBonusListModel> GetConsumeBonusList(@Body GetConsumeBonusListRequest request);

    /**
     * 创建或更新会员信息
     * @param request
     * @return
     */
    @POST("/MallCard/PostMallCard")
    UserBaseResponse<UserLoginCModel> postMallCard(@Body PostMallCardRequest request);

    /**
     * 获取商场卡级
     * @param request
     * @return
     */
    @POST("MemberCardConfig/GetMemberCardConfig")
    UserBaseResponse<List<MemberCardConfigModel>> getMemberCardConfig(@Body GetMemberCardConfigRequest request);

    /**
     * 增减积分回滚
     * @param request
     * @return
     */
    @POST("Bonus/ModifyVipBonusRevoke")
    UserBaseResponse<ModifyVipBonusRevokeModel> ModifyVipBonusRevoke(@Body ModifyVipBonusRevokeRequest request);
}
