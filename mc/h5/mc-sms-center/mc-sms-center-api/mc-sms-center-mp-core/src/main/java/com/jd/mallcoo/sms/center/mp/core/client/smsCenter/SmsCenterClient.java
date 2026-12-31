package com.jd.mallcoo.sms.center.mp.core.client.smsCenter;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.sms.center.common.headerContext.CustomHeaderInterceptor;
import com.jd.mallcoo.sms.center.mp.core.client.dto.BaseResponse;
import com.jd.mallcoo.sms.center.mp.core.client.smsCenter.dto.SendRequest;
import com.jd.mallcoo.sms.center.mp.core.client.smsCenter.dto.SendResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;

/**
 * @author lxq
 * @date 2023-06-16
 */
@RetrofitClient(baseUrl = "${sms.center.api.url}")
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
@Intercept(handler = CustomHeaderInterceptor.class)
public interface SmsCenterClient {

    /**
     * 验证短信
     * @param request
     * @return
     */
    @POST("Sms/Send")
    public SendResponse send(@Body SendRequest request);

    /**
     * 单发营销
     * @param request
     * @return
     */
    @POST("Sms/SendMu")
    public SendResponse sendMu(@Body SendRequest request);

    /**
     * 营销短信
     * @param request
     * @return
     */
    @POST("Sms/Sends")
    public SendResponse sends(@Body SendRequest request);

    /**
     * 验证service站点是否或者
     * @return
     */
    @GET("test/invoke")
    public BaseResponse<String> invoke();
}
