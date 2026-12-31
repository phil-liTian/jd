package com.jd.paas.custom.service.core.client.thirdapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.service.core.client.thirdapi.request.SendSmsRequest;
import com.jd.paas.custom.service.core.client.thirdapi.response.AnyResponse;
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

    @POST("/Sms/Sends")
    AnyResponse Sends(@Body SendSmsRequest request);


}


