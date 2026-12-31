package com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.request.AnyRequest;
import com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.response.AnyResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 17:26
 * @desc : 文件描述
 */
@RetrofitClient(baseUrl = "${3rdmallcard.service.url:http://3rdmallcard.service.mallcoo.cn/}",
        connectTimeoutMs = 5000,readTimeoutMs = 5000,writeTimeoutMs = 5000,retryOnConnectionFailure = false)
@Intercept(handler = TraceInterceptor.class)
public interface TrdMallCardClient {

    @POST("Any/Invoke/V1")
    AnyResponse AnyMallCard(@Body AnyRequest request);
}
