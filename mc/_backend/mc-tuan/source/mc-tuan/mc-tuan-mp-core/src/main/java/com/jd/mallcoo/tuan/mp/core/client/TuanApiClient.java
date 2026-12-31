package com.jd.mallcoo.tuan.mp.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.mp.core.client.response.SendCouponModel;
import retrofit2.http.Body;
import retrofit2.http.GET;

import java.util.List;
import java.util.Map;

@RetrofitClient(baseUrl = "${tuan.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface TuanApiClient {

    /**
     * 根据配置ID更新状态
     */
    @GET("Dev/ReDeliveryCoupon")
    ResponseModel<List<SendCouponModel>> reDeliveryCoupon(@Body Map<String, Object> param);

    @GET("Dev/UpdateCouponReceiveState")
    ResponseModel<Void> updateCouponReceiveState(@Body Map<String, Object> requestItem);
}
