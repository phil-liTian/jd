package com.jd.mallcoo.mp.common.client.paycenter;


import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.jd.mallcoo.mp.common.client.paycenter.dto.ApiResponse;
import com.jd.mallcoo.mp.common.client.paycenter.dto.request.ManualRefundOrderRequest;
import com.jd.mallcoo.mp.common.client.paycenter.dto.response.ManualRefundOrderResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${pay.service.url}")
public interface PayServiceApi {

    @POST("Refund/GetManualRefundOrder/")
    ApiResponse<ManualRefundOrderResponse> getManualRefundOrder(@Body ManualRefundOrderRequest request);
}
