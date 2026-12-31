package com.jd.mallcoo.tuan.api.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.api.core.client.request.GetInfoByUIDRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetUserBatchRequest;
import com.jd.mallcoo.tuan.api.core.client.response.GetConfigByMallIDModel;
import com.jd.mallcoo.tuan.api.core.client.response.GetInfoByUIDModel;
import com.jd.mallcoo.tuan.api.core.client.response.UserBatchDicCModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${member.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MemberApiClient {

    /**
     * 获取某个用户的付费会员信息/获取指定用户是否为付费会员
     */
    @POST("MemberPlus/info/v1/GetInfo/ByUID")
    ResultVO<GetInfoByUIDModel> getInfoByUID(@Body GetInfoByUIDRequest request);

    /**
     * 获取指定商场的付费会员相关配置信息
     */
    @POST("MemberPlus/Config/v1/GetConfig/ByMallID")
    ResultVO<GetConfigByMallIDModel> getConfigByMallID(@Body GetMallInfoRequest request);
}
