package com.jd.mallcoo.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.mp.contract.InferenceRequest;
import com.jd.mallcoo.mp.contract.dto.InferenceResponse;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Url;

/**
 * service 模块识别接口 Retrofit 客户端
 *
 * @author mallcoo
 */
@Retry(maxRetries = 0, retryRules = {})
@RetrofitClient(baseUrl = "${modelengine.service.url}", connectTimeoutMs = 15000, readTimeoutMs = 15000, writeTimeoutMs = 15000)
@Intercept(handler = TraceInterceptor.class)
public interface InferenceApi {

    @POST
    BizResult<InferenceResponse> modelTest(@Url String url, @Body InferenceRequest request);
}