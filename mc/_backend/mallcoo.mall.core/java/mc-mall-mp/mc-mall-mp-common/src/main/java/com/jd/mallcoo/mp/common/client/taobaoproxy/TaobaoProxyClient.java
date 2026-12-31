package com.jd.mallcoo.mp.common.client.taobaoproxy;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.taobaoproxy.dto.request.*;
import com.jd.mallcoo.mp.common.client.taobaoproxy.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 淘宝代理服务客户端
 * 对应 C#: Mc.TaobaoProxy.Client.APIClient
 */
@RetrofitClient(baseUrl = "${taobaoproxy.service.url:http://taobaoproxy.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface TaobaoProxyClient {

    /**
     * 授权
     * @param request 授权请求
     * @return 授权结果
     */
    @POST("TaobaoProxy/Auth")
    ClientResponse<AuthResultModel> auth(@Body AuthRequest request);

    /**
     * 取消授权
     * @param request 取消授权请求
     * @return 取消授权结果
     */
    @POST("TaobaoProxy/CancelAuth")
    ClientResponse<Boolean> cancelAuth(@Body CancelAuthRequest request);

    /**
     * 获取授权信息
     * @param request 授权信息请求
     * @return 授权信息
     */
    @POST("TaobaoProxy/GetAuthInfo")
    ClientResponse<AuthInfoModel> getAuthInfo(@Body GetAuthInfoRequest request);
}