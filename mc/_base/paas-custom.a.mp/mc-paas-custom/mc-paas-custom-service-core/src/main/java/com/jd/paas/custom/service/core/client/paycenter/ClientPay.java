package com.jd.paas.custom.service.core.client.paycenter;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.service.core.client.paycenter.dto.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 14:21
 * @Desc 支付中心客户端
 */
@RetrofitClient(baseUrl = "${paycenter.service.url:http://pay.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface ClientPay {
    /**
     * 创建支付单
     * @param request
     * @return
     */
    @POST("Payment/CreateOrder/")
    PaymentBaseResponse<PayOrderResponse> createOrder(@Body PayOrderRequest request);

    /**
     * 支付中心订单查询
     * @param request
     * @return
     */
    @POST("Payment/OrderStateQuery/")
    PaymentBaseResponse<PayOrderStatus> orderStateQuery(@Body OrderQueryRequest request);
}
