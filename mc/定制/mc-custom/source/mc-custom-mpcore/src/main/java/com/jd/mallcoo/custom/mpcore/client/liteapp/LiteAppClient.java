package com.jd.mallcoo.custom.mpcore.client.liteapp;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.McBaseResponseV2;
import com.jd.mallcoo.custom.mpcore.client.liteapp.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-01-10
 */
@RetrofitClient(baseUrl = "${liteApp.service.url:http://liteapp.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface LiteAppClient {

    /**
     * 获取短码链接
     * @param request
     * @return
     */
    @POST("WxMiniAppCode/GenerateScheme")
    public McBaseResponseV2<GenerateSchemeDto> generateScheme(@Body GenerateSchemeRequest request);

    /**
     * 获取商场的小程序列表
     * @param request
     * @return
     */
    @POST("WxMiniApp/AcquireWxMiniAppList")
    public McBaseResponseV2<List<AcquireWxMiniAppDto>>  acquireWxMiniAppList(@Body AcquireWxMiniAppListRequest request);

    /**
     * 获取微信解密数据
     * @param request
     * @return
     */
    @POST("Service/DecryptWeChatData")
    public McBaseResponseV2<DecryptWeChatDataResponse>  DecryptWeChatData(@Body DecryptWeChatDataRequest request);
}
