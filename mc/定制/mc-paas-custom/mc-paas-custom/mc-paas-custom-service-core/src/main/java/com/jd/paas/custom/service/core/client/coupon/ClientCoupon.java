package com.jd.paas.custom.service.core.client.coupon;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.service.core.client.coupon.dto.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-03-11
 */
@RetrofitClient(baseUrl = "${coupon.service.url:http://coupon2.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface ClientCoupon {
    /**
     * 券作废检查
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/CheckCancel/ByBusinessIDs")
    CouponBaseResponse<List<CheckCancelModel>> CheckCancel(@Body CheckCancelParam request);

    /**
     * 根据BusinessID编号查询券信息
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/CouponList/ByBusinessIDs")
    CouponBaseResponse<ByBusinessIDResponse> ByBusinessIDs(@Body ByBusinessIDRequest request);

    /**
     * 用户券列表
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/MyCouponList/BySearch")
    CouponBaseResponse<List<GetMyCouponListModel>> getMyCouponList(@Body GetMyCouponListParam request);

    /**
     * 券核销检查
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/BatchCheckUse")
    CouponBaseResponse<List<BatchCheckUseModel>> BatchCheckUse(@Body BatchCheckUseParam request);

    /**
     * 核销
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/Use")
    CouponBaseResponse<UseCouponModel> UseCoupon(@Body UseCouponRequest request);


    /**
     * 券撤销核销检查
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/CancelVerifiCheck")
    CouponBaseResponse<CancelVerifiModel> CancelVerifyCheck(@Body CancelVerifyParam request);

    /**
     * 券撤销核销
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/CancelVerifi")
    CouponBaseResponse<CancelVerifiModel> CancelVerify(@Body CancelVerifyParam request);
}
