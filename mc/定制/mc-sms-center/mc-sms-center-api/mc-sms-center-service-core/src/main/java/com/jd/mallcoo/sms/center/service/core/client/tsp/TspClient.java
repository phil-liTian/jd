package com.jd.mallcoo.sms.center.service.core.client.tsp;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.sms.center.service.core.client.tsp.dto.BaseResponse;
import com.jd.mallcoo.sms.center.service.core.client.tsp.dto.EnqueueRequest;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author liuxiaoqing45
 * @date 2023-01-04
 */
@RetrofitClient(baseUrl = "${monitor.tsp.service.url:http://localhost:8080/}")
//@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface TspClient {

    /**
     * 实时方法
     *
     * @param request
     * @return
     */
    @POST("DynamicJob/Enqueue")
    BaseResponse Enqueue(@Body EnqueueRequest request);
}
