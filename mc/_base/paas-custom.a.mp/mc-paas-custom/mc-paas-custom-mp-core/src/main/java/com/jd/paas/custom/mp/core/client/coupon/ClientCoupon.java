package com.jd.paas.custom.mp.core.client.coupon;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.paas.custom.mp.core.client.coupon.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 14:57
 * @Desc TODO
 */
@RetrofitClient(baseUrl = "${coupon.service.url:http://coupon2.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface ClientCoupon {
    /**
     * 用户券列表
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/MyCouponList/BySearch")
    CouponBaseResponse<List<GetMyCouponListModel>> getMyCouponList(@Body GetMyCouponListParam request);

    /**
     * 券冻结与解冻
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/FreezeAndThaw")
    CouponBaseResponse FreezeAndThaw(@Body FreezeAndThawParam request);

    /**
     * 查询可用券规则
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/GetRules")
    CouponBaseResponse<GetRulesListModel> GetRules(@Body GetRulesParam request);
}
