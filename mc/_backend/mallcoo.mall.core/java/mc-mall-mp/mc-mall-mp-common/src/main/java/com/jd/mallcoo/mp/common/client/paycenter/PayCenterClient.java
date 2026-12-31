package com.jd.mallcoo.mp.common.client.paycenter;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.paycenter.dto.request.RefundRequest;
import com.jd.mallcoo.mp.common.client.paycenter.dto.response.RefundResponse;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${paycenter.service.url:http://paycenter.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface PayCenterClient {

    @POST("PayService/Refund")
    ClientResponse<RefundResponse> refund(@Body RefundRequest request);
}
