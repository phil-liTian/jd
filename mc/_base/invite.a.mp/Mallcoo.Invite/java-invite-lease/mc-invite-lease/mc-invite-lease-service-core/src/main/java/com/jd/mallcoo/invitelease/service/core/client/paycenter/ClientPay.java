package com.jd.mallcoo.invitelease.service.core.client.paycenter;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.invitelease.service.core.client.paycenter.dto.*;
import com.jd.mallcoo.invitelease.service.core.client.paycenter.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author jiangzhiwei15
 */
@RetrofitClient(baseUrl = "${paycenter.service.url:http://pay.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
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

    /**
     * 创建退款单
     * @param request
     * @return
     */
    @POST("Refund/CreateRefund/")
    PaymentBaseResponse<RefundResponse> createRefund(@Body RefundRequest request);

    /**
     * 创建合单
     * @param request
     * @return
     */
    @POST("Combine/CreateOrder")
    PaymentBaseResponse<CombinePayOrderResponse> CombineCreateOrder(@Body CombineCreateOrderRequest request);

    /**
     * 合单订单查询
     * @param request
     * @return
     */
    @POST("Combine/OrderStateQuery")
    PaymentBaseResponse<CombineOrderStateQueryResponse> CombineOrderStateQuery(@Body CombineOrderStateQueryRequest request);

    /**
     * 创建退款单
     * @param request
     * @return
     */
    @POST("Combine/CreateRefund")
    PaymentBaseResponse<CombineCreateRefundResponse> CombineCreateRefund(@Body CombineCreateRefundRequest request);

    /**
     * 获取订单详情
     * @param request
     * @return
     */
    @POST("Combine/GetOrderInfo")
    PaymentBaseResponse<CombineOrderInfoResponse> CombineOrderInfo(@Body CombineOrderInfoRequest request);

    /**
     * 获取订单详情
     * @param request
     * @return
     */
    @POST("Payment/GetOrderInfo")
    PaymentBaseResponse<CombineOrderInfoResponse> GetOrderInfo(@Body PayOrderInfoRequest request);

    /**
     * 非会员 获取订单详情
     * @param request
     * @return
     */
    @POST("Payment/GetOrderInfoWithOutLogin")
    PaymentBaseResponse<CombineOrderInfoResponse> GetOrderInfoWithOutLogin(@Body PayOrderInfoRequest request);

    /**
     * 订单通知接口
     * @param request
     * @return
     */
    @POST("callback/paycallbackcommon")
    PaymentBaseResponse<PayCallbackCommonResponse> PayCallbackCommon(@Body PayCallbackCommonRequest request);


    /**
     * 支付渠道预下单
     * @param request
     * @return
     */
    @POST("Combine/GetPayParams")
    PaymentBaseResponse<CombineOrderPayParamsResponse> CombineOrderPayParams(@Body CombineOrderPayParamsRequest request);

    /**
     * 完结分账（解冻资金）
     * @param request
     * @return
     */
    @POST("Sharing/SharingFinishOrder")
    PaymentBaseResponse<SharingFinishOrderResponse> CombineSharingFinishOrder(@Body SharingFinishOrderRequest request);
}
