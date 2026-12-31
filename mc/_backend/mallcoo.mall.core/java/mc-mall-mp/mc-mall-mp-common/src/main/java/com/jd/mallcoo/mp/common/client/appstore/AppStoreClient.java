package com.jd.mallcoo.mp.common.client.appstore;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.appstore.dto.request.MallPluginIsGrantedRequest;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 应用商店客户端
 * 对应 C#: Mc.AppStore.Client.APIClient
 */
@RetrofitClient(baseUrl = "${appstore.service.url:http://appstore.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface AppStoreClient {

    /**
     * 检查商场插件是否已授权
     * @param request 插件授权检查请求
     * @return 是否已授权
     */
    @POST("AppStore/IsMallPluginGranted")
    ClientResponse<Boolean> isMallPluginGranted(@Body MallPluginIsGrantedRequest request);
}