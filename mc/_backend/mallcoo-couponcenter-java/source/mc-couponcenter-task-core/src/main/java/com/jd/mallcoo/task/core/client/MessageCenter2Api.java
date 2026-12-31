package com.jd.mallcoo.task.core.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.common.apidto.messagecenter2.request.SendMessageRequest;
import com.jd.mallcoo.common.apidto.messagecenter2.response.SendMessageResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 消息中心2.0接口客户端
 *
 * @author gelian
 * @date 2023/7/5
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${msg2.service.baseurl:http://www.baidu.com/}")
@Intercept(handler = TraceInterceptor.class)
public interface MessageCenter2Api {
    /**
     * 发送消息
     *
     * @param request
     * @return
     */
    @POST("msg/send")
    ResultVO<SendMessageResponse> sendMessage(@Body SendMessageRequest request);
}
