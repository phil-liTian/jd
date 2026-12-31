package com.jd.mallcoo.tuan.task.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.task.core.client.request.TemplateMessageRequest;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${msg.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MsgApiClient {

    /**
     * 发送
     */
    @POST("api/TemplateMessage")
    ResponseModel<Boolean> send(@Body TemplateMessageRequest request);

}
