package com.jd.mallcoo.custom.core.client.coupon;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.coupon.dto.*;
import com.jd.mallcoo.custom.core.client.dto.McBaseResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-03-11
 */
@RetrofitClient(baseUrl = "${coupon.service.url:http://coupon2.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface ClientCoupon {
    /**
     * 发券
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/Send")
    McBaseResponse<List<SendCouponModel>> SendCoupon(@Body SendCouponRequest request);
    /**
     * 用户券列表
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/MyCouponList/BySearch")
    McBaseResponse<List<GetMyCouponListModel>> getMyCouponList(@Body GetMyCouponListParam request);


    /**
     * 作废券
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/CancelByBusinessID")
    McBaseResponse<List<CancelByBusinessIDModel>> CancelByBusinessID(@Body CancelByBusinessIDParam request);


    /**
     * 作废券
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/Cancel/ByVCodes")
    McBaseResponse<List<CancelByBusinessIDModel>> CancelByVCodes(@Body CancelByVCodesParam request);

    /**
     * 投放群
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/PutInCouponBatch")
    McBaseResponse<PutInCouponBatchModel> putInCouponBatch(@Body PutInCouponsParam request);

    /**
     * 团购订单编号查询券信息
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/CouponList/ByBusinessIDs")
    McBaseResponse<ByBusinessIDResponse> ByBusinessIDs(@Body ByBusinessIDRequest request);
    /**
     * 根据投放ID查询投放库存
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/GetPutList/ByIDs")
    McBaseResponse<List<GetPutListByIDsModel>> GetPutListByIDs(@Body GetPutListByIDsParam request);

    /**
     * 根据券模板ID获取其对应商户以及业态基本信息
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/Shop/ByCVRID")
    McBaseResponse<List<GetShopByCVRIDModel>> GetShopByCVRID(@Body GetShopByCouponIDParam request);




    /**
     * 查询单张券的基本信息【同步】
     * @param param
     * @return
     */
    @POST("Coupon/Query/v1/QuerySingleCouponBasicMessage")
    McBaseResponse<QuerySingleCouponModel> querySingleCouponBasicMessage(@Body QuerySingleCouponParam param);



    /**
     * 查询单张券的基本信息【同步】
     * @param param
     * @return
     */
    @POST("Coupon/Query/v1/GetRuleList/ByIDs")
    McBaseResponse<List<GetRuleListByIDReponse>> GetRuleListByIDs(@Body GetRuleListByIDRequest param);



    /**
     * 根据券模板ID获取其对应商户以及业态基本信息
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/CouponByIDOrVCode")
    McBaseResponse<CouponByIDOrVCodeModel> GetCouponByVCode(@Body GetCouponByVCodeParam request);


    /**
     * 核销
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/Use")
    McBaseResponse<UseCouponModel> UseCoupon(@Body UseCouponRequest request);


    /**
     * 券撤销核销
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/CancelVerifi")
    McBaseResponse<CancelVerifiModel> CancelVerifi(@Body CancelVerifiParam request);

    /**
     * 券撤销核销检查
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/CheckCancel/ByBusinessIDs")
    McBaseResponse<List<CheckCancelVerifiModel>> CheckCancelVerifi(@Body CheckCancelVerifiParam request);

    /**
     * 券模板查询
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/GetRules")
    McBaseResponse<GetRulesModel> CouponGetRules(@Body GetRulesParam request);

    /**
     * 根据CouponID或VCode获取指定券的明细【第三方平台专用】
     * @param request
     * @return
     */
    @POST("Coupon/OpenAPI/v1/CouponByIDOrVCode")
    McBaseResponse<CouponByIDOrVCodeByOpenModel> CouponByIDOrVCode_OP(@Body CouponByIDOrVCodeParam request);


    /**
     * 券模板查询
     * @param request
     * @return
     */
    @POST("Csutom/v1/GetCouponListByRule")
    McBaseResponse<GetCouponListByRuleModel> GetCouponListByRuleNo(@Body GetCouponListByRuleParam request);
}
