package com.jd.mallcoo.sms.center.service.core.client.thirdapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.AnyRequest;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.AnyResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author liuxiaoqing45
 * @date 2024-02-22
 */
@RetrofitClient(baseUrl = "${thirdMallCard.service.url:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface ThirdApiClient {
    /**
     * AnyMallCard
     * @param request
     * @return
     */
    @POST("Any/Invoke/V1")
    AnyResponse AnyMallCard(@Body AnyRequest request);
}
