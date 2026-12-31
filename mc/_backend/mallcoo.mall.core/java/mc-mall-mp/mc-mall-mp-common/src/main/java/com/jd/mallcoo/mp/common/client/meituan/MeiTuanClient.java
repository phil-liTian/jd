package com.jd.mallcoo.mp.common.client.meituan;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.meituan.dto.request.AppKeyRequest;
import com.jd.mallcoo.mp.common.client.meituan.dto.request.SessionAuthorizationRequest;
import com.jd.mallcoo.mp.common.client.meituan.dto.response.AppKeyModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 美团服务客户端
 * 对应 C#: Mc.MeiTuan.APIClient
 */
@RetrofitClient(baseUrl = "${meituan.service.url:http://meituan.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MeiTuanClient {

    /**
     * 获取AppKey
     * @param request AppKey请求
     * @return AppKey响应
     */
    @POST("inner/AppKey/GetAppKey")
    ClientResponse<AppKeyModel> getAppKey(@Body AppKeyRequest request);

    /**
     * 会话授权
     * @param request 授权请求
     * @return 授权结果
     */
    @POST("inner/AppKey/SessionAuthorization")
    ClientResponse<Void> sessionAuthorization(@Body SessionAuthorizationRequest request);
}