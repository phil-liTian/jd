package com.jd.paas.custom.service.core.client.thirdapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.service.core.client.thirdapi.request.AnyRequest;
import com.jd.paas.custom.service.core.client.thirdapi.response.AnyResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 调用其他项目接口示例，可自动映射
 *
 * @author mallcoo
 */
@RetrofitClient(baseUrl = "${thirdMallCard.service.url:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface ThirdApi {

    @POST("Any/Invoke/V1")
    AnyResponse AnyMallCard(@Body AnyRequest request);

}
