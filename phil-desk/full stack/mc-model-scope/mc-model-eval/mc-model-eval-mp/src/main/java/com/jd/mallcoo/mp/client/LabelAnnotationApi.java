package com.jd.mallcoo.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.client.dto.LabelTaskCreateRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.Header;
import retrofit2.http.POST;

@RetrofitClient(
        baseUrl = "${model.label.service.url}",
        connectTimeoutMs = 5000,
        readTimeoutMs = 10000,
        writeTimeoutMs = 5000)
@Intercept(handler = TraceInterceptor.class)
public interface LabelAnnotationApi {
    @POST("model-label/annotation-tasks/create")
    ResultVO<BizResult<Long>> create(@Header("Cookie") String cookie,
                                     @Body LabelTaskCreateRequest request);
}
