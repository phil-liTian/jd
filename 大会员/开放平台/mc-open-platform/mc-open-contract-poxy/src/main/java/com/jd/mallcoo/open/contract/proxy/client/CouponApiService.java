package com.jd.mallcoo.open.contract.proxy.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.dto.rpc.APIResponse;
import com.jd.mallcoo.open.contract.proxy.request.GetCouponRuleListRequest;
import com.jd.mallcoo.open.contract.proxy.request.PutInCouponsRequest;
import com.jd.mallcoo.open.contract.proxy.response.GetCouponRuleListResponse;
import com.jd.mallcoo.open.contract.proxy.response.PutInCouponBatchResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${coupon2.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface CouponApiService {

    /**
     * 投放批量接口，支持新增投放，修改投放，删除投放
     */
    @POST("/Coupon/Operating/v1/PutInCouponBatch")
    APIResponse<PutInCouponBatchResponse> putInCouponBatch(@Body PutInCouponsRequest request);

    /**
     * 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
     */
    @POST("/Coupon/Query/v1/CouponRuleList")
    APIResponse<GetCouponRuleListResponse> couponRuleList(@Body GetCouponRuleListRequest request);
}
