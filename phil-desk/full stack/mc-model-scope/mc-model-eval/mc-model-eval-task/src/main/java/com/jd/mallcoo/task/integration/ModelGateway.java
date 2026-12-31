package com.jd.mallcoo.task.integration;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.task.evaluation.InferenceRequest;
import com.jd.mallcoo.task.evaluation.InferenceResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

/** task 应用调用模型服务的同步网关。 */
@RetrofitClient(
        baseUrl = "${model.engine.service.url}",
        connectTimeoutMs = 5000,
        readTimeoutMs = 10000,
        writeTimeoutMs = 5000)
public interface ModelGateway {
    @POST("/inference/receipt")
    BizResult<InferenceResponse> receipt(@Body InferenceRequest request);
}
