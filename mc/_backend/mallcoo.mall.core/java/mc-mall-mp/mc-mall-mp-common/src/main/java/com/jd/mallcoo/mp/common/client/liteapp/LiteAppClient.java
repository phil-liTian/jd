package com.jd.mallcoo.mp.common.client.liteapp;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.liteapp.dto.request.*;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 轻应用服务客户端
 * 对应 C#: Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient
 */
@RetrofitClient(baseUrl = "${liteapp.service.url:http://liteapp.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface LiteAppClient {

    /**
     * 获取微信小程序列表
     * @param request 小程序列表请求
     * @return 小程序列表
     */
    @POST("WxMiniApp/AcquireWxMiniAppList")
    ClientResponse<List<WxMiniAppModel>> acquireWxMiniAppList(@Body GetWxMiniAppRequest request);

    /**
     * 获取小程序码
     * @param request 小程序码请求
     * @return 小程序码信息
     */
    @POST("WxMiniAppCode/GetPathWxaCode")
    ClientResponse<WxaCodeModel> getPathWxaCode(@Body GetWxMiniAppWxaCodePathRequest request);

    /**
     * 获取商场小程序码
     * @param request 小程序码请求
     * @return 小程序码信息
     */
    @POST("WxMiniAppCode/GetMallWxaCode")
    ClientResponse<WxaCodeModel> getMallWxaCode(@Body GetMallWxaCodeRequest request);
}