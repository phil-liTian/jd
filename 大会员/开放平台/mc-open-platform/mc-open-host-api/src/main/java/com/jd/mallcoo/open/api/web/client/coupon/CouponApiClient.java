package com.jd.mallcoo.open.api.web.client.coupon;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.coupon.request.*;
import com.jd.mallcoo.open.api.web.client.coupon.response.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 卡券服务API客户端
 */
@RetrofitClient(baseUrl = "${coupon.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface CouponApiClient {

    /**
     * 通过用户ID分页查询券列表
     */
    @POST("Coupon/OpenAPI/v1/CouponPageByUID")
    ResultVO<CouponPageByUIDResult> couponPageByUID(@Body CouponPageByUIDParam request);

    /**
     * 通过券码或ID查询券详情
     */
    @POST("Coupon/OpenAPI/v1/CouponByIDOrVCode")
    ResultVO<CouponDetailModel> couponByIDOrVCode(@Body CouponByIDOrVCodeParam request);

    /**
     * 批量发券
     */
    @POST("Coupon/OpenAPI/v1/GetMultiCoupon")
    ResultVO<List<GetCouponResult>> getMultiCoupon(@Body GetMultiCouponParam request);

    /**
     * 核销券
     */
    @POST("Coupon/OpenAPI/v1/UseCoupon")
    ResultVO<Void> useCoupon(@Body UseCouponParam request);

    /**
     * 作废券
     */
    @POST("coupon/invalid")
    ResultVO<Void> invalidCoupon(@Body InvalidCouponParam request);

    /**
     * 核销撤销接口
     */
    @POST("coupon/use/cancel")
    ResultVO<CancelUseResult> cancelUse(@Body CancelUseRequest request);

    /**
     * 上传第三方券码
     */
    @POST("Coupon/OpenAPI/v1/ThirdVCode/BatchAdd")
    ResultVO<ThirdVCodeBatchAddResult> thirdVCodeBatchAdd(@Body ThirdVCodeBatchAddRequest request);

    /**
     * 根据券码批量查询券状态
     */
    @POST("Coupon/OpenAPI/v1/GetBatchUseState/ByVCode")
    ResultVO<List<BatchUseStateItem>> getBatchUseStateByVCode(@Body GetBatchUseStateByVCodeRequest request);

    /**
     * 券作废（领取撤销）
     */
    @POST("Coupon/OpenAPI/v1/CancelByBusinessID")
    ResultVO<CancelByBusinessIDResult> cancelByBusinessID(@Body CancelByBusinessIDRequest request);

    /**
     * 券冻结/解冻
     */
    @POST("Coupon/OpenAPI/v1/FreezeAndThaw")
    ResultVO<FreezeAndThawResult> freezeAndThaw(@Body FreezeAndThawRequest request);

    /**
     * 券核销
     */
    @POST("Coupon/OpenAPI/v1/UseCoupon")
    ResultVO<UseCouponResult> useCoupon(@Body UseCouponRequest request);

    /**
     * 券核销（不能使用停车券）
     */
    @POST("Coupon/OpenAPI/v1/UseCoupon/CanNotUsePark")
    ResultVO<UseCouponResult> useCouponCanNotUsePark(@Body UseCouponRequest request);

    /**
     * 券核销检查
     */
    @POST("Coupon/OpenAPI/v1/GetCouponByVCode")
    ResultVO<GetCouponByVCodeResult> getCouponByVCode(@Body GetCouponByVCodeRequest request);

    /**
     * 券核销检查（不能使用停车券）
     */
    @POST("Coupon/OpenAPI/v1/GetCouponByVCode/CanNotUsePark")
    ResultVO<GetCouponByVCodeResult> getCouponByVCodeCanNotUsePark(@Body GetCouponByVCodeRequest request);

    /**
     * 批量核销券（不支持停车券）
     */
    @POST("Coupon/OpenAPI/v2/BatchUseCoupon/CanNotUsePark")
    ResultVO<BatchUseCouponResult> batchUseCoupon(@Body BatchUseCouponParam request);

    /**
     * 核销撤销接口V2（无用户信息）
     */
    @POST("Coupon/OpenAPI/v1/CancelUse")
    ResultVO<CancelUseCouponResult> cancelUseCoupon(@Body CancelUseCouponParam request);

    /**
     * 获取投放ID列表
     */
    @POST("coupon/putin/picmid")
    ResultVO<GetPICMIDByAPPIDResult> getPICMIDByAPPID(@Body GetPICMIDByAPPIDParam request);

    /**
     * 获取券投放规则管理信息
     */
    @POST("Coupon/OpenAPI/v1/GetPutInCouponRuleManage")
    ResultVO<List<GetPutInCouponRuleManageModel>> getPutInCouponRuleManage(@Body GetPutInCouponRuleManageParam request);

    /**
     * 获取券投放规则管理信息V2（包含更多字段）
     */
    @POST("Coupon/OpenAPI/v2/GetPutInCouponRuleManage")
    ResultVO<List<GetPutInCouponRuleManageModelV2>> getPutInCouponRuleManageV2(@Body GetPutInCouponRuleManageParam request);

    /**
     * 根据用户和商户获取可用券列表
     */
    @POST("Coupon/OpenAPI/v1/GetCouponByUserAndShop")
    ResultVO<GetCouponByUserAndShopModel> getCouponByUserAndShop(@Body GetCouponByUserAndShopParam request);
}