package com.jd.mallcoo.mall.client.api;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mall.client.request.AuditingOrderCountRequest;
import com.jd.mallcoo.mall.client.request.ManualRefundOrderRequest;
import com.jd.mallcoo.mall.client.response.ApiResponse;
import com.jd.mallcoo.mall.client.response.AuditingOrderCountModel;
import com.jd.mallcoo.mall.client.response.ManualRefundOrderResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${pay.service.url}", poolName = "tuan")
public interface PayServiceApi {

    @POST("Refund/GetManualRefundOrder/")
    ApiResponse<ManualRefundOrderResponse> getManualRefundOrder(@Body ManualRefundOrderRequest request);
}
