package com.jd.mallcoo.mp.common.client.message;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.message.request.SealTemplateCountRequest;
import com.jd.mallcoo.mp.common.client.message.request.SendMessageRequest;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * MessageCenterClient
 * 对应 C# 客户端: WechatMessageTemplateService
 */
@RetrofitClient(baseUrl = "${message.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MessageServiceClient {

    @POST("msg/send")
    ResultVO msgSend(@Body SendMessageRequest request);

    @POST("api/WechatTemplate/GetSealCount")
    ResultVO<Long> getSealTemplateCount(@Body SealTemplateCountRequest request);

}