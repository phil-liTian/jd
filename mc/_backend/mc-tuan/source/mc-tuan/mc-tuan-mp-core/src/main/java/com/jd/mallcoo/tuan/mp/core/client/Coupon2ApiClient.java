package com.jd.mallcoo.tuan.mp.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.mp.core.client.request.*;
import com.jd.mallcoo.tuan.mp.core.client.response.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${coupon2.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface Coupon2ApiClient {

    /**
     * 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】
     * 可能会返回的Code有：1、2、3、6、649
     */
    @POST("Coupon/Operating/v1/FreezeAndThaw")
    ResponseModel<Void> freezeAndThaw(@Body FreezeAndThawParam param);

    /**
     * 根据事务ID集合获取对应的卡券集合
     */
    @POST("Coupon/Query/v1/CouponList/ByBusinessIDs")
    ResponseModel<GetCouponListByBusinessIDsModel> getCouponListByBusinessIDs(@Body GetCouponListByBusinessIDsParam param);

    /**
     * 券领取撤销（券作废）Check【单BusinessID】【异步】 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
     */
    @POST("Coupon/Operating/v1/CheckCancelByBusinessID")
    ResponseModel<List<CancelByBusinessIDModel>> checkCancelByBusinessID(@Body CheckCancelByBusinessIDParam param);

    /**
     * 券领取撤销（券作废）（根据三级渠道ID作废）【异步】 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
     */
    @POST("Coupon/Operating/v1/CancelByBusinessID")
    ResponseModel<List<CancelByBusinessIDModel>> cancelByBusinessID(@Body CancelByBusinessIDParam param);

    /**
     * 获取投放的券模板基本信息列表
     */
    @POST("Coupon/Query/v1/GetRuleByPutIDs")
    ResponseModel<List<GetRuleByPutIDsModel>> getRuleByPutIds(@Body GetRuleByPutIDsParam param);

    /**
     * 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
     */
    @POST("Coupon/Query/v1/CouponRuleList")
    ResponseModel<GetCouponRuleListModel> getCouponRuleList(@Body GetCouponRuleListParam param);

    /**
     * 通过商场ID+券模板ID批量查询券模板接口
     */
    @POST("Coupon/Query/v1/CVRByMallIDAndIDs")
    ResponseModel<CVRByMallIDAndIDsModel> getBatchCVRByMallIDAndID(@Body CVRByMallIDAndIDsParam param);

    /**
     *  投放批量接口，支持新增投放，修改投放，删除投放
     */
    @POST("Coupon/Operating/v1/PutInCouponBatch")
    ResponseModel<PutInCouponBatchModel> initPutInV2(@Body PutInCouponsParam param);

    /**
     *  投放批量接口，支持新增投放，修改投放，删除投放
     */
    @POST("Coupon/Query/v1/Rule/GetJoinShopByRules")
    ResponseModel<List<GetJoinShopByRulesModel>> getJoinShopByRules(@Body GetJoinShopByRulesRequest request);
}
