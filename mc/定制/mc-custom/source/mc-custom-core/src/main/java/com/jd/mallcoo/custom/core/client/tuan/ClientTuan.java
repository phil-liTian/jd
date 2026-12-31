package com.jd.mallcoo.custom.core.client.tuan;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.tuan.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${tuan.service.url:http://tuan.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface ClientTuan {
    @POST("order/QueryOrder")
    TuanBaseResponse<QueryOrderResponse> QueryOrder(@Body QueryOrderRequest request);
    @POST("refund/QueryRefundOrder")
    TuanBaseResponse<QueryRefundOrderResponse> QueryRefundOrder(@Body QueryRefundOrderRequest request);

    /**
     *根据TuanIds获取团购列表
     * @param request
     * @return
     */
    @POST("Tuan/GetTuanListByIds")
    BaseResponse<TuanListResult> GetTuanListByIds(@Body GetTuanListByIdsRequest request);
    /**
     * 获取商户团购列表
     * @param request
     * @return
     */
    @POST("Tuan/GetShopTuanList")
    BaseResponse<TuanListResult> getShopTuanList(@Body GetShopTuanListRequest request);


    @POST("Order/QueryOrderDetail")
    TuanBaseResponse<QueryOrderDetailResponse> QueryOrderDetail(@Body QueryOrderDetailRequest request);

}
