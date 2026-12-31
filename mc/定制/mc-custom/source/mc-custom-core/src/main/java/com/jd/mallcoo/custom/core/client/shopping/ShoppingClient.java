package com.jd.mallcoo.custom.core.client.shopping;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.shopping.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
@RetrofitClient(baseUrl = "${shopping.service.url:http://shopping.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ShoppingClient {
    /**
     * 根据Ids查询商品信息
     * @param request
     * @return
     */
    @POST("Product/GetDetailList")
    BaseResponse<List<GetProductDetailDTO>> GetDetailList(@Body GetDetailListRequest request);


    @POST("Order/GetOrderInfoBatch")
    BaseResponse<OrderResponse> GetOrderInfoBatch(@Body GetOrderInfoBatchRequest request);

    @POST("ReturnOrder/GetReturnOrderBatch")
    BaseResponse<ReturnOrderSearchResponse> GetReturnOrderBatch(@Body GetReturnOrderBatchRequest request);

    /**
     * 根据支付单号获取订单商户支付金额
     */
    @POST("/XinHe/Order/Shop/PayAmount")
    BaseResponse<List<GetShopPayAmountModel>> GetShopPayAmountByOrder(@Body GetShopPayAmountByOrderRequest request);



    /**
     * 根据支付中心 退款单号获取退单商户退款金额
     */
    @POST("/XinHe/Order/Shop/RefundAmount")
    BaseResponse<GetShopRefundAmountModel> GetShopRefundAmountByOrder(@Body GetShopRefundAmountByOrderRequest request);


}
