package com.jd.mallcoo.cardvoucher.client.messagecenter2;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.request.SendMessageRequest;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.response.SendMessageResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 消息中心2.0接口客户端
 *
 * @author gelian
 * @date 2023/7/5
 * @deprecated 已废弃，改用出向代理客户端（MessageCenter2ProxyApi）。
 */
@Deprecated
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
