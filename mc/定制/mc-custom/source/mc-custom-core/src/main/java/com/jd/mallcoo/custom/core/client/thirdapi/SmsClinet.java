package com.jd.mallcoo.custom.core.client.thirdapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.thirdapi.request.SendSMSCodeRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.SendSmsRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.VerSMSCodeRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.response.AnyResponse;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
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

    //region 获取验证码，验证验证码
    /**
     * 获取验证码
     * @return
     */
    @POST("/SmsVCode/SendSMSCode")
    ResultVO<BizResult> sendSMSCode(@Body SendSMSCodeRequest request);

    /**
     * 验证验证码
     * @return
     */
    @POST("/SmsVCode/VerSMSCode")
    ResultVO<BizResult> verSMSCode(@Body VerSMSCodeRequest request);
    //endregion
}


