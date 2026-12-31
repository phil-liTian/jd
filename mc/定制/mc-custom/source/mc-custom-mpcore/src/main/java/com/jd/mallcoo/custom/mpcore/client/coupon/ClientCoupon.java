package com.jd.mallcoo.custom.mpcore.client.coupon;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.*;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMpAPIResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${coupon.service.url:http://coupon2.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientCoupon
{
    /**
     * 投放群
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/PutInCouponBatch")
    BaseMpAPIResponse<PutInCouponBatchModel> putInCouponBatch(@Body PutInCouponsParam request);

    /**
     * 发券
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/Send")
    BaseMpAPIResponse<List<SendCouponModel>> SendCoupon(@Body SendCouponRequest request);

    /**
     * 核销
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/Use")
    BaseMpAPIResponse<UseCouponModel> UseCoupon(@Body UseCouponRequest request);

    /**
     * 批量查询券信息
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/CouponRuleList")
    BaseMpAPIResponse<GetCouponRuleListModel> GetCouponRuleList(@Body GetCouponRuleListParam request);


    @POST("Coupon/Query/v1/GetRules")
    BaseMpAPIResponse<GetRulesResponse> getRules(@Body GetRulesRequest request);
    /**
     * 根据投放ID查询投放库存
     * @param request
     * @return
     */
    @POST("Coupon/Query/v1/GetPutList/ByIDs")
    BaseMpAPIResponse<List<GetPutListByIDsModel>> GetPutListByIDs(@Body GetPutListByIDsParam request);


    /**
     * 券领取撤销（券作废）（根据券码批量作废）
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/Cancel/ByVCodes")
    BaseMpAPIResponse<List<CancelByBusinessIDModel>> CancelByVCodes(@Body CancelByVCodesParam request);


    /**
     * 校验VCode
     * @param param
     * @return 可能会返回的Code有：1、3、7、616、617、626、642、7500、7501、7503、7502
     */
    @POST("Coupon/Operating/v1/CheckVCode")
    BaseMpAPIResponse<CheckVCodeModel> checkVCode(@Body CheckVCodeParam param);


    /**
     * 查询单张券的基本信息【同步】
     * @param param
     * @return
     */
    @POST("Coupon/Query/v1/QuerySingleCouponBasicMessage")
    BaseMpAPIResponse<QuerySingleCouponModel> querySingleCouponBasicMessage(@Body QuerySingleCouponParam param);




    /**
     * 券撤销核销
     * @param request
     * @return
     */
    @POST("Coupon/Operating/v1/CancelVerifi")
    BaseMpAPIResponse<CancelVerifiModel> CancelVerifi(@Body CancelVerifiParam request);


    /**
     * 查询单张券的基本信息【同步】
     * @param param
     * @return
     */
    @POST("Coupon/Query/v1/GetRuleList/ByIDs")
    BaseMpAPIResponse<List<GetRuleListByIDReponse>> GetRuleListByIDs(@Body GetRuleListByIDRequest param);



    /**
     * 根据券模板ID获取其对应的券模板详细信息
     * @param request 接口入参
     * @return 券模板详细信息
     */
    @POST("Coupon/Query/v1/GetRuleDetail/ByID")
    BaseMpAPIResponse<GetRuleDetailByIDModel> getRuleDetailByID(@Body GetRuleDetailByIDParam request);

}
