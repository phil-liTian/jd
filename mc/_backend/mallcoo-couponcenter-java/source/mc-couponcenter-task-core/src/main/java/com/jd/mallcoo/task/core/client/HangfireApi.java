package com.jd.mallcoo.task.core.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.common.apidto.hangfire.request.BatchStagingRequest;
import com.jd.mallcoo.common.apidto.hangfire.request.StagingRequestString;
import com.jd.mallcoo.common.apidto.hangfire.response.BatchEnqueueV3Model;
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
