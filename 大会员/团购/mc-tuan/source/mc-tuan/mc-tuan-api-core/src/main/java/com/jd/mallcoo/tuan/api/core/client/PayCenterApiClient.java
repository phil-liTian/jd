package com.jd.mallcoo.tuan.api.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.api.core.client.request.CombineOrderRequest;
import com.jd.mallcoo.tuan.api.core.client.request.OrderQueryRequest;
import com.jd.mallcoo.tuan.api.core.client.request.PayOrderRequest;
import com.jd.mallcoo.tuan.api.core.client.request.RefundRequest;
import com.jd.mallcoo.tuan.api.core.client.response.CombinePayOrderResponse;
import com.jd.mallcoo.tuan.api.core.client.response.PayOrderResponse;
import com.jd.mallcoo.tuan.api.core.client.response.PayOrderStatus;
import com.jd.mallcoo.tuan.api.core.client.response.RefundResponse;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${paycenter.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface PayCenterApiClient {
    /**
     * 退款请求接口
     */
    @POST("Refund/CreateRefund/")
    ResponseModel<RefundResponse> refund(@Body RefundRequest request);

    /**
     * 生成支付单接口
     */
    @POST("Combine/CreateOrder/")
    ResponseModel<CombinePayOrderResponse> createPayOrder(@Body CombineOrderRequest request);


    /**
     * 生成支付单接口
     */
    @POST("Payment/CreateOrder/")
    ResponseModel<PayOrderResponse> createPayOrder(@Body PayOrderRequest request);

    /**
     * 查询支付单状态
     */
    @POST("Payment/OrderStateQuery/")
    ResponseModel<PayOrderStatus> orderStateQuery(@Body OrderQueryRequest request);
}
