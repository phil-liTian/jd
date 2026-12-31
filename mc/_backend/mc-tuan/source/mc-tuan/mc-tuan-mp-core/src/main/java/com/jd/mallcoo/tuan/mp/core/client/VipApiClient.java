package com.jd.mallcoo.tuan.mp.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.mp.core.client.request.GetByMallIdRequest;
import com.jd.mallcoo.tuan.mp.core.client.response.GetConfigByMallIDModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${vip.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface VipApiClient {
    /**
     * 获取指定商场的付费会员相关配置信息
     */
    @POST("MemberPlus/Config/v1/GetConfig/ByMallID")
    ResultVO<GetConfigByMallIDModel> getConfigByMallID(@Body GetByMallIdRequest request);
}
