package com.jd.mallcoo.open.api.web.client.paycenter;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.open.api.web.client.paycenter.request.*;
import com.jd.mallcoo.open.api.web.client.paycenter.response.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 支付中心API客户端
 * 对应C#中的 Mc.PayCenter.Client.PayService
 */
@RetrofitClient(baseUrl = "${paycenter.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface PayCenterApi {

    /**
     * 创建订单
     */
    @POST("OffLineCallback/LakalaCreate")
    LaResponseData<CreateOrderResponse> lakalaCreate(@Body CreateOrderRequest request);

    /**
     * 同步订单
     */
    @POST("OffLineCallback/LakalaSyncOrder")
    LaResponse lakalaSyncOrder(@Body SyncOrderRequest request);

    /**
     * 同步支付结果
     */
    @POST("OffLineCallback/LakalaSyncPayResult")
    LaResponse lakalaSyncPayResult(@Body SyncPayResultRequest request);

    /**
     * 订单查询
     */
    @POST("OffLineCallback/LakalaOrderQuery")
    LaResponseData<OrderQueryResponse> lakalaOrderQuery(@Body OrderQueryRequest request);

    /**
     * 退款
     */
    @POST("OffLineCallback/LakalaRefund")
    LaResponseData<RefundResponse> lakalaRefund(@Body RefundRequest request);

    /**
     * 同步退款结果
     */
    @POST("OffLineCallback/LakalaSyncRefundResult")
    LaResponse lakalaSyncRefundResult(@Body RefundResultRequest request);

    /**
     * 退款查询
     */
    @POST("OffLineCallback/LakalaRefundQuery")
    LaResponseData<RefundQueryResponse> lakalaRefundQuery(@Body RefundQueryRequest request);

    /**
     * 取消订单
     */
    @POST("OffLineCallback/LakalaCancelOrder")
    LaResponse lakalaCancelOrder(@Body CancelOrderRequest request);
}