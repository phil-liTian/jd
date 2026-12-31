package com.jd.mallcoo.tuan.task.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.task.core.client.request.SendMessageRequest;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${msg2.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface Msg2ApiClient {

    /**
     * 发送
     */
    @POST("msg/send")
    ResultVO<Object> sendMessage(@Body SendMessageRequest request);

}
