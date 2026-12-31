package com.jd.mallcoo.cardvoucher.client.user;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.ConditionalClientOnProperty;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.*;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.*;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common.ResponseModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 客户用户服务客户端
 * 对应C#: Mc.ClientUser.Service.Client.APIClient
 *
 * @deprecated 已废弃，改用出向代理客户端（ClientUserProxyClient）。
 */
@Deprecated
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${clientuser.service.url:http://clientuser.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@ConditionalClientOnProperty(name = "clientuser.service.url")
public interface ClientUserClient {



    /**
     * 批量获取用户信息
     * @param request 请求参数
     * @return 用户列表
     */
    @POST("User/GetUserBatch")
    ResultVO<UserBatchDicCModel> getUserBatch(@Body GetUserBatchRequest request);


    @POST("User/GetAuthStatusByOauthID")
    ResultVO<Integer> getAuthStatusByOauthID(@Body GetAuthStatusByOauthIDRequest request);

    /**
     * Get用户
     * @param userGetRequest
     * @return
     */
    @POST("User/GetUser")
    ResultVO<UserCModel> getUser(@Body UserGetRequest userGetRequest);


    /**
     * 更改积分
     * @param request
     * @return
     */
    @POST("Bonus/ModifyVipBonus")
    ResultVO<BonusPostCModel>  modifyVipBonus(@Body BonusPostRequest request);
}