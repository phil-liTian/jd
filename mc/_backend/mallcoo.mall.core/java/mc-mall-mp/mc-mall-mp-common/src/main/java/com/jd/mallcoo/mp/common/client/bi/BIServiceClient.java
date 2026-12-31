package com.jd.mallcoo.mp.common.client.bi;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.bi.dto.request.BIRequestModel;
import com.jd.mallcoo.mp.common.client.bi.dto.response.BIResponseModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * BI服务客户端
 * 对应 C#: Raven.Rpc.HttpProtocol.RpcHttpClient 调用 BI服务
 */
@RetrofitClient(baseUrl = "${bi.open.service.url:http://bi.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface BIServiceClient {

    /**
     * 行为分析
     * @param request BI请求
     * @return BI响应
     */
    @POST("v2/mall/analysis/behavior")
    ClientResponse<BIResponseModel> analyzeBehavior(@Body BIRequestModel request);

    /**
     * 属性分析
     * @param request BI请求
     * @return BI响应
     */
    @POST("v2/mall/analysis/attribute")
    ClientResponse<BIResponseModel> analyzeAttribute(@Body BIRequestModel request);
}
