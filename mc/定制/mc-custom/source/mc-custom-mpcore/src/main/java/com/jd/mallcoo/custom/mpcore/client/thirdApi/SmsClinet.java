package com.jd.mallcoo.custom.mpcore.client.thirdApi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 调用其他项目接口示例，可自动映射
 *
 * @author mallcoo
 */
@RetrofitClient(baseUrl = "${sms.service.url:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface SmsClinet {
    @POST("/Sms/Send")
    AnyResponse Send(@Body SendSmsRequest request);
    @POST("/Sms/Sends")
    AnyResponse Sends(@Body SendSmsRequest request);
    @POST("/Sms/SendMu")
    AnyResponse SendMu(@Body SendSmsRequest request);
}


