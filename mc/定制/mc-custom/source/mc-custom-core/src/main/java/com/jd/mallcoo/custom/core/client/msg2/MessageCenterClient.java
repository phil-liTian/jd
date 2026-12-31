package com.jd.mallcoo.custom.core.client.msg2;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageResponse;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${msg2.service.url:http://msg2.dispatcher-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MessageCenterClient {

    @POST("msg/send")
    UserBaseResponse<SendMessageResponse> sendMessage(@Body SendMessageRequest param);

}
