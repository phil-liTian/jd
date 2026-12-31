package com.jd.mallcoo.mp.common.client.custom;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.custom.dto.request.GetMallExtentionConfigRequest;
import com.jd.mallcoo.mp.common.client.custom.dto.response.MallExtentionConfigModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 自定义服务客户端
 * 对应 C#: Mc.Custom.Client.APIClient
 */
@RetrofitClient(baseUrl = "${custom.service.url:http://custom.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface CustomClient {

    /**
     * 获取商场扩展配置
     * @param request 配置请求
     * @return 商场扩展配置
     */
    @POST("Custom/GetMallExtentionConfig")
    ClientResponse<MallExtentionConfigModel> getMallExtentionConfig(@Body GetMallExtentionConfigRequest request);
}