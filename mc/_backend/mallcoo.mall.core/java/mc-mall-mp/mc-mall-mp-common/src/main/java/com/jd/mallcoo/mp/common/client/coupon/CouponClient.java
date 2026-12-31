package com.jd.mallcoo.mp.common.client.coupon;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.*;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.*;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 优惠券服务客户端 (V1)
 * 对应 C#: Mc.Coupon.API.Client.V1.CouponAPIClient
 */
@RetrofitClient(baseUrl = "${coupon.service.url:http://coupon.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface CouponClient {

    /**
     * 根据ID列表获取投放列表
     */
    @POST("Coupon/Query/v1/GetPutList/ByIDs")
    CouponResponse<List<PutInModel>> getPutListByIDs(@Body GetPutListByIDsRequest request);

    /**
     * 批量投放优惠券
     */
    @POST("Coupon/Operating/v1/PutInCouponBatch")
    CouponResponse<PutInCouponBatchModel> putInCouponBatch(@Body PutInCouponBatchRequest request);

    /**
     * 获取优惠券规则列表（分页查询）
     */
    @POST("Coupon/Query/v1/CouponRuleList")
    CouponResponse<List<CouponRuleModel>> getCouponRuleList(@Body GetCouponRuleListRequest request);

    /**
     * 根据 CVRID 和 PutInID 列表获取卡券规则列表
     * 对应 C#: CouponAPIClient.GetCouponRuleListAsync(GetCouponRuleListParam)
     */
    @POST("Coupon/Query/v1/CouponRuleList")
    CouponResponse<CouponRuleListData> getCouponRuleListByIDs(@Body GetCouponRuleListByIDsRequest request);

    /**
     * 获取优惠券配置
     */
    @POST("Coupon/Query/v1/MallConfig")
    CouponResponse<CouponConfigModel> getCouponConfig(@Body GetCouponConfigRequest request);

    /**
     * 操作优惠券配置
     */
    @POST("Coupon/Operating/v1/CouponConfig/Update")
    Void operatingCouponConfig(@Body OperatingCouponConfigRequest request);
}