package com.jd.paas.custom.mp.core.client.lite;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;

import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.mp.core.client.lite.dto.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${liteapp.url:http://liteapp.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface LiteAppApi {
    /***
     * 查询商场绑定的小程序
     * @param request
     * @return
     */
    @POST("/WxMiniApp/AcquireWxMiniAppList")
    ResultV1<List<AcquireWxMiniAppListResponse>> AcquireWxMiniAppList(@Body AcquireWxMiniAppListRequest request);
    /***
     * 下载小程序码
     * @param request
     * @return
     */
    @POST("/WxMiniAppCode/GetPathWxaCode")
    ResultV1<GetPathWxaCodeResponse> GetPathWxaCode(@Body GetPathWxaCodeRequest request);


}
