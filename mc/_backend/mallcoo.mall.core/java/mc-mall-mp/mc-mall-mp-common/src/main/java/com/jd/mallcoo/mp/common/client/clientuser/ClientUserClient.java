package com.jd.mallcoo.mp.common.client.clientuser;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.clientuser.dto.request.*;
import com.jd.mallcoo.mp.common.client.clientuser.dto.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 用户服务客户端
 * 对应 C#: Mc.ClientUser.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${clientuser.service.url:http://clientuser.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientUserClient {

    /**
     * 获取商场卡设置
     */
    @POST("ClientUser/GetMallCardSetting")
    ResultVO<MallCardSettingModel> getMallCardSetting(@Body GetMallCardSettingRequest request);

    /**
     * 获取用户
     */
    @POST("User/GetUser")
    ResultVO<UserModel> getUser(@Body GetUserRequest request);

    /**
     * 获取商场卡
     */
    @POST("MallCard/GetMallCard")
    ResultVO<MallCardModel> getMallCard(@Body GetMallCardRequest request);

    /**
     * 初始化会员卡配置
     */
    @POST("ClientUser/InitMemberCardConfig")
    ResultVO<Boolean> initMemberCardConfig(@Body InitMemberCardConfigRequest request);

    /**
     * 初始化商场卡设置
     */
    @POST("ClientUser/InitMallCardSetting")
    ResultVO<Boolean> initMallCardSetting(@Body InitMallCardSettingRequest request);

    @POST("Bonus/GetWaitApprovePTBonus")
    ResultVO<GetWaitApprovePTBonusCModel> getWaitApprovePTBonus(@Body GetWaitApproveBonusRequest request);

    @POST("Bonus/GetWaitApproveBonusLimit")
    ResultVO<BonusLimitCModel> getWaitApproveBonusLimit(@Body GetWaitApproveBonusLimitRequest request);

    @POST("Bonus/GetFailPosTicketBonus")
    ResultVO<GetFailPosTicketBonusCModel> getFailPosTicketBonus(@Body GetFailPosTicketBonusRequest request);
}