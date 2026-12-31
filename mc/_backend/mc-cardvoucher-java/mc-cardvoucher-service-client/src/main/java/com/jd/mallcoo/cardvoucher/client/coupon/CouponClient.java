package com.jd.mallcoo.cardvoucher.client.coupon;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.ConditionalClientOnProperty;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.param.GetShopByCVRIDParam;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.param.GetShopByCouponIDParam;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.param.PasswordUseParam;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.*;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.*;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.coupon.model.GetCVIDetailByIDAndUserModel;
import com.jd.mallcoo.cardvoucher.coupon.model.GetMyCouponListModel;
import com.jd.mallcoo.cardvoucher.coupon.model.GetRuleDetailByIDModel;
import com.jd.mallcoo.cardvoucher.coupon.param.GetCVIDetailByIDAndUserParam;
import com.jd.mallcoo.cardvoucher.coupon.param.GetMyCouponListParam;
import com.jd.mallcoo.cardvoucher.coupon.param.GetRuleDetailByIDParam;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.model.GetDonationInfoByNoModel;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.CreateDonationRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.GetDonationInfoByNoRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.ReceiveDonationRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.openapi.model.ThirdVCodeBatchAddModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.*;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.BindUserByVCodeParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CancelVerifiParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CheckVCodeParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.UseCouponParam;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.model.GetPutListByIDsModel;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.param.GetPutListByIDsParam;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetCouponRuleListModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRuleListByIDsModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRulesModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetCardVoucherRuleBySCIIDParam;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetCouponRuleListParam;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRuleListByIDsParam;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRulesParam;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.param.ThirdVCodeBatchAddParam;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 优惠券核心操作客户端
 * 对应C#: Mc.Coupon.API.Client.V1.CouponAPIClient
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${coupon.service.url:http://coupon.api.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@ConditionalClientOnProperty(name = "coupon.service.url")
public interface CouponClient {

    /**
     * 根据ID列表获取投放优惠券
     * @param request 请求参数
     * @return 投放优惠券列表
     */
    @POST("Coupon/Query/v1/GetPutList/ByIDs")
    CouponResult<List<GetPutListByIDsModel>> getPutListByIDs(@Body GetPutListByIDsRequest request);

    /**
     * 批量投放优惠券
     * @param request 请求参数
     * @return 投放结果
     */
    @POST("Coupon/Operating/v1/PutInCouponBatch")
    CouponResult<PutInCouponBatchResponse> putInCouponBatch(@Body PutInCouponBatchRequest request);

    /**
     * 发放优惠券
     * @param request 请求参数
     * @return 发放结果
     */
    @POST("Coupon/Operating/v1/Send")
    CouponResult<List<SendCouponModel>> sendCoupon(@Body SendCouponParam request);

    /**
     * 使用优惠券
     * @param request 请求参数
     * @return 使用结果
     */
    @POST("Coupon/Operating/v1/Use")
    CouponResult<UseCouponModel> use(@Body UseCouponParam request);

    /**
     * 校验验证码
     * @param request 请求参数
     * @return 校验结果
     */
    @POST("Coupon/Operating/v1/CheckVCode")
    CouponResult<CheckVCodeModel> checkVCode(@Body CheckVCodeParam request);

    /**
     * 取消核销检查
     * @param request 请求参数
     * @return 检查结果
     */
    @POST("Coupon/Operating/v1/CancelVerifiCheck")
    CouponResult<CancelVerifiCheckModel> cancelVerifiCheck(@Body CancelVerifiParam request);

    /**
     * 取消核销
     * @param request 请求参数
     * @return 取消结果
     */
    @POST("Coupon/Operating/v1/CancelVerifi")
    CouponResult<CancelVerifiModel> cancelVerifi(@Body CancelVerifiParam request);

    /**
     * 获取规则列表
     * @param request 请求参数
     * @return 规则列表
     */
    @POST("Coupon/Query/v1/GetRules")
    CouponResult<GetRulesModel> getRules(@Body GetRulesParam request);

    /**
     * 批量添加第三方验证码
     * @param request 请求参数
     * @return 添加结果
     */
    @POST("Coupon/Operating/v1/ThirdVCode/BatchAdd")
    CouponResult<ThirdVCodeBatchAddModel> thirdVCodeBatchAdd(@Body ThirdVCodeBatchAddParam request);

    /**
     * 根据ID或验证码获取列表
     * @param request 请求参数
     * @return 列表结果
     */
    @POST("Coupon/LifeCycle/v1/GetList/ByIDOrVCode")
    CouponResult<GetListByIDOrVCodeResponse> getListByIDOrVCode(@Body GetListByIDOrVCodeRequest request);

//    /**
//     * 根据ID获取规则列表
//     * @param request 请求参数
//     * @return 规则列表
//     */
//    @POST("Rule/GetRuleListByIDs")
//    ResultVO<GetRuleListByIDsResponse> getRuleListByIDs(@Body GetRuleListByIDsRequest request);

    /**
     * 获取优惠券规则列表
     * @param request 请求参数
     * @return 规则列表
     */
    @POST("Coupon/Query/v1/CouponRuleList")
    CouponResult<GetCouponRuleListModel> getCouponRuleList(@Body GetCouponRuleListParam request);

    /**
     * 根据业务ID取消
     * @param request 请求参数
     * @return 取消结果
     */
    @POST("Cancel/CancelByBusinessID")
    ResultVO<CancelByBusinessIDResponse> cancelByBusinessID(@Body CancelByBusinessIDRequest request);

    /**
     * 密码使用
     * @param request 请求参数
     * @return 使用结果
     */
    @POST("UseCoupon/PasswordUse")
    ResultVO<PasswordUseResponse> passwordUse(@Body PasswordUseRequest request);

    /**
     * 删除
     * @param request 请求参数
     * @return 删除结果
     */
    @POST("Coupon/Delete")
    ResultVO<DeleteResponse> delete(@Body DeleteRequest request);

    /**
     * 根据商场ID和ID列表获取
     * @param request 请求参数
     * @return 列表结果
     */
    @POST("Coupon/CVRByMallIDAndIDs")
    ResultVO<CVRByMallIDAndIDsResponse> cvrByMallIDAndIDs(@Body CVRByMallIDAndIDsRequest request);

    /**
     * OpenAPI-获取投放规则管理
     * @param request 请求参数
     * @return 规则管理列表
     */
    @POST("OpenAPI/GetPutInCouponRuleManage_OP")
    ResultVO<GetPutInCouponRuleManageOPResponse> getPutInCouponRuleManageOP(@Body GetPutInCouponRuleManageOPRequest request);

    /**
     * OpenAPI-获取多张优惠券
     * @param request 请求参数
     * @return 优惠券列表
     */
    @POST("OpenAPI/GetMultiCoupon_OP")
    ResultVO<GetMultiCouponOPResponse> getMultiCouponOP(@Body GetMultiCouponOPRequest request);

    /**
     * OpenAPI-使用优惠券
     * @param request 请求参数
     * @return 使用结果
     */
    @POST("OpenAPI/UseCoupon_OP")
    ResultVO<UseCouponOPResponse> useCouponOP(@Body UseCouponOPRequest request);

    /**
     * OpenAPI-取消使用
     * @param request 请求参数
     * @return 取消结果
     */
    @POST("OpenAPI/CancelUse_OP")
    ResultVO<CancelUseOPResponse> cancelUseOP(@Body CancelUseOPRequest request);

    /**
     * OpenAPI-根据用户和店铺获取优惠券
     * @param request 请求参数
     * @return 优惠券列表
     */
    @POST("OpenAPI/GetCouponByUserAndShop_OP")
    ResultVO<GetCouponByUserAndShopOPResponse> getCouponByUserAndShopOP(@Body GetCouponByUserAndShopOPRequest request);

    /**
     * OpenAPI-根据验证码获取优惠券
     * @param request 请求参数
     * @return 优惠券信息
     */
    @POST("OpenAPI/GetCouponByVCode_OP")
    ResultVO<GetCouponByVCodeOPResponse> getCouponByVCodeOP(@Body GetCouponByVCodeOPRequest request);

    @POST("Coupon/Query/v1/GetRuleDetail/ByID")
    CouponResult<GetRuleDetailByIDModel> getRuleDetailByID(@Body GetRuleDetailByIDParam request);

    @POST("Coupon/Query/v1/CouponDetail/ByIDAndUser")
    CouponResult<GetCVIDetailByIDAndUserModel> getCVIDetailByIDAndUser(@Body GetCVIDetailByIDAndUserParam getCouponRequest);


    @POST("Coupon/Query/v1/MyCouponList/BySearch")
    CouponResult<List<GetMyCouponListModel>> getMyCouponList(@Body GetMyCouponListParam request);

    @POST("Coupon/Query/v1/Shop/ByCouponID")
    CouponResult<List<GetShopByCVRIDModel>> getShopByCouponID(@Body GetShopByCouponIDParam request);

    @POST("Coupon/Query/v1/Shop/ByCVRID")
    CouponResult<List<GetShopByCVRIDModel>> getShopByCVRID(@Body GetShopByCVRIDParam param);

    @POST("Coupon/Operating/v1/PasswordUse")
    CouponResult<PasswordUseResponse> passwordUse(@Body PasswordUseParam param);

    /**
     *
     * @param param
     * @return
     */
    @POST("Coupon/Operating/v1/CheckUseDist")
    CouponResult<CheckUseDistModel> checkUseDist(@Body CheckUseDistRequest param);

    /**
     *根据发券订单/券码集合，获取对应的券信息整合
     * @param param
     * @return
     */
    @POST("Coupon/Query/v1/GetInfoGroup")
    CouponResult<List<GetInfoGroupResponse>> getInfoGroup(@Body GetInfoGroupRequest param);

    /**
     * 获取投放的券模板基本信息列表
     * @param param
     * @return
     */
    @POST("Coupon/Query/v1/GetRuleByPutIDs")
    CouponResult<List<GetRuleByPutIDsResponse>> getRuleByPutIds(@Body GetRuleByPutIDsRequest param);

    /**
     * 获取券模板模板要展示的数据
     * @param param
     * @return
     */
    @POST("Coupon/Query/v1/GetRuleTemplate")
    CouponResult<CouponRuleTemplateResponse> getRuleTemplate(@Body GetRuleTemplateRequest param);

    /**
     * 券生成转赠接口
     * @param param
     * @return
     */
    @POST("Coupon/Operating/v1/Donation/Create")
    CouponResult<CreateDonationResponse> createDonation(@Body CreateDonationRequest param);

    /**
     * 领取转赠接口
     * @param param
     * @return
     */
    @POST("Coupon/Operating/v1/Donation/Receive")
    CouponResult receiveDonation(@Body ReceiveDonationRequest param);

    @POST("Coupon/Query/v1/Donation/GetInfo/ByNo")
    CouponResult<GetDonationInfoByNoModel> getDonationInfoByNo(@Body GetDonationInfoByNoRequest request);


    /**
     * 通过发券ID查询券模板信息接口
     * @param param
     * @return
     */
    @POST("Coupon/Query/v1/CardVoucherRule/BySCIID")
    CouponResult<GetCardVoucherRuleBySCIIDModel> getCardVoucherRuleBySCIID(@Body GetCardVoucherRuleBySCIIDParam param);

    @POST("Coupon/Query/v1/GetRuleList/ByIDs")
    CouponResult<List<GetRuleListByIDsModel>> getRuleListByIDs(@Body GetRuleListByIDsParam request);

    /**
     * 导出券码绑定用户接口
     * @param param 请求参数
     * @return 绑定结果（券ID / 发券方NodeID）
     */
    @POST("Coupon/Operating/v1/BindUserByVCode")
    CouponResult<BindUserByVCodeModel> bindUserByVCode(@Body BindUserByVCodeParam param);
}