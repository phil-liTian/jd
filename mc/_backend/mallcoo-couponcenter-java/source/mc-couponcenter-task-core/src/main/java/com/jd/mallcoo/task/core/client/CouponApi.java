package com.jd.mallcoo.task.core.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CouponDataSyncParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author gelian
 * @date 2022/6/13
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${coupon.service.baseUrl}")
@Intercept(handler = TraceInterceptor.class)
public interface CouponApi {
    /**
     * 发券后的信息同步接口
     *
     * @param request
     * @return
     */
    @POST("coupon/operating/v1/coupondatasync")
    APIResponse couponDataSync(@Body CouponDataSyncParam request);

    /**
     * 发券
     *
     * @param param
     * @return
     */
    @POST("Coupon/Operating/v1/Send")
    APIResponse<List<SendCouponModel>> sendCoupon(@Body SendCouponParam param);
}
