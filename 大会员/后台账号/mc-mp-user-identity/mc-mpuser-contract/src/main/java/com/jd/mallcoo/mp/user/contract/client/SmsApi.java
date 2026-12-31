package com.jd.mallcoo.mp.user.contract.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mp.user.contract.SmsRequest;
import com.jd.mallcoo.mp.user.contract.SmsResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/21 16:12
 */
@RetrofitClient(baseUrl = "${sms.api.url}")
public interface SmsApi {

    /**
     * 发送短信
     * @param request
     * @return
     */
    @POST("Sms/Send")
    SmsResponse send(@Body SmsRequest request);
}
