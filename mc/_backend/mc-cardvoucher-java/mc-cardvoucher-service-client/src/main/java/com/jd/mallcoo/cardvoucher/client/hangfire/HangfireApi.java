package com.jd.mallcoo.cardvoucher.client.hangfire;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.hangfire.request.BatchStagingRequest;
import com.jd.mallcoo.cardvoucher.client.hangfire.request.StagingRequestString;
import com.jd.mallcoo.cardvoucher.client.hangfire.response.BatchEnqueueV3Model;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;


/**
 * hangfire api
 *
 * @author gelian
 * @date 2022/2/17
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${hangfireapi.baseUrl}")
@Intercept(handler = TraceInterceptor.class)
public interface HangfireApi {
    /**
     * 单条推送任务
     *
     * @param request 接口入参
     * @return
     */
    @POST("DynamicJob/Enqueue")
    ResultVO<String> enqueue(@Body StagingRequestString request);

    /**
     * 批量推送任务
     *
     * @param request 接口入参
     * @return
     */
    @POST("DynamicJob/BatchEnqueueV3")
    ResultVO<List<BatchEnqueueV3Model>> batchEnqueueV3(@Body BatchStagingRequest request);
}
