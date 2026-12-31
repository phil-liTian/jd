package com.jd.mallcoo.tuan.service.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.service.core.client.request.RefundRequest;
import com.jd.mallcoo.tuan.service.core.client.response.RefundResponse;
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

}
