package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.AppRefundNotify;
import com.jd.mallcoo.custom.contract.dto.hj.*;
import com.jd.mallcoo.custom.contract.dto.yidigang.CreateOrderResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.InvoicingResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.payOrderNotifyRequest;
import com.jd.mallcoo.custom.contract.request.hj.*;
import com.jd.mallcoo.custom.contract.request.hjCensent.ConsentRequest;
import com.jd.mallcoo.custom.contract.response.hj.HJMerchantImageItemResponse;
import com.jd.mallcoo.custom.core.service.custom.HJConsentService;
import com.jd.mallcoo.custom.core.service.custom.HJService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@Api(tags = "荟聚")
@RequestMapping("HJ")
public class HJController extends BaseController {

    @Autowired
    private HJService hjService;
    @Autowired
    private HJConsentService consentService;

    @RequestMapping(value = "/SaveSearcKey", method = RequestMethod.POST)
    @ApiOperation("关键字搜索数据采集")
    public BizResult<Boolean> saveSearchKey(@RequestBody HJSearckKeyBIRequest request) {
        return getResult(x -> hjService.saveSearchKey(x), request);

    }

    @RequestMapping(value = "/SaveSearcType", method = RequestMethod.POST)
    @ApiOperation("采纳结果数据采集")
    public BizResult<Boolean> saveSearchType(@RequestBody HJSearchTypeBIRequest request) {
        return getResult(x -> hjService.saveSearchType(x), request);

    }

    @RequestMapping(value = "/hjAggregation", method = RequestMethod.POST)
    @ApiOperation("聚合页接口")
    public BizResult<List<HJAggregationResponse>> hjAggregation(@RequestBody IdRequest request) {
        return getResult(x -> hjService.hjAggregation(x), request);
    }

    @RequestMapping(value = "/orderType", method = RequestMethod.POST)
    @ApiOperation("订单类型列表")
    public BizResult<List<OrderTypeResponse>> orderType(@RequestBody IdRequest request) {
        return getResult(x -> hjService.orderType(x), request);
    }

    @RequestMapping(value = "/getAdvertisement", method = RequestMethod.POST)
    @ApiOperation("获取广告配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetAdvertisementResponse> getAdvertisement(@RequestBody GetAdvertisementRequest request) {
        return getResult(x -> hjService.getAdvertisement(x), request);
    }


    @RequestMapping(value = "/getReveiveInfoById", method = RequestMethod.POST)
    @ApiOperation("物品领取、礼品包装前端展示")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ReceiveInfoByIdResponse> getReceiveInfoById(@RequestBody IdRequest request) {
        return getResult(x -> hjService.getReceiveInfoById(x), request);
    }

    @RequestMapping(value = "/createReveiveInfoOrder", method = RequestMethod.POST)
    @ApiOperation("物品领取、礼品包装下单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreateOrderResponse> createReceiveInfoOrder(@RequestBody CreateReveiveInfoOrderRequest request) {
        return getResult(x -> hjService.createReceiveInfoOrder(x), request);
    }

    @RequestMapping(value = "/HJSPayOrderNotify", method = RequestMethod.POST)
    @ApiOperation("物品领取、礼品包装支付成功通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse HJSPayOrderNotify(@RequestBody payOrderNotifyRequest request) {
        return hjService.HJSPayOrderNotify(request);
    }

    @RequestMapping(value = "/HJSRefundOrderNotify", method = RequestMethod.POST)
    @ApiOperation("物品领取、礼品包装退款通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse HJSRefundOrderNotify(@RequestBody AppRefundNotify request) {
        return hjService.HJSRefundOrderNotify(request);
    }

    @RequestMapping(value = "/serviceReceiveOrderorderList", method = RequestMethod.POST)
    @ApiOperation("订单列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<ServiceReceiveOrderorderListResponse>> serviceReceiveOrderList(@RequestBody ServiceReceiveOrderorderListRequest request) {
        return getResult(x -> hjService.serviceReceiveOrderList(x), request);
    }

    @RequestMapping(value = "/orderDetail", method = RequestMethod.POST)
    @ApiOperation("订单详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<OrderDetailResponse> orderDetail(@RequestBody OrderDetailRequest request) {
        return getResult(x -> hjService.orderDetail(x), request);
    }

    @RequestMapping(value = "/getRetList", method = RequestMethod.POST)
    @ApiOperation("退款记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<RetListResponse>> getRetList(@RequestBody OrderDetailRequest request) {
        return getResult(x -> hjService.getRetList(x), request);
    }

    @RequestMapping(value = "/cancleServiceOrder", method = RequestMethod.POST)
    @ApiOperation("取消订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> cancleServiceOrder(@RequestBody IdRequest request) {
        return getResult(x -> hjService.cancleServiceOrder(x), request);
    }

    @RequestMapping(value = "/orderCoupons", method = RequestMethod.POST)
    @ApiOperation("订单券列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<OrderCouponResponse>> orderCoupons(@RequestBody IdRequest request) {
        return getResult(x -> hjService.orderCoupons(x), request);
    }

    @RequestMapping(value = "/refundforService", method = RequestMethod.POST)
    @ApiOperation("退款")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> refundforService(@RequestBody RefundforServiceRequest request) {
        return getResult(x -> hjService.refundforService(x), request);
    }


    @RequestMapping(value = "/GetServiceRegisterConfig", method = RequestMethod.POST)
    @ApiOperation("根据商场ID和类型获取全局配置（失物招领，广播服务）")
    public BizResult<ServiceRegisterConfigDto> getServiceRegisterConfig(@RequestBody GetServiceRegisterConfigRequest request) {
        return hjService.getServiceRegisterConfig(request);
    }

    @RequestMapping(value = "/GetBroadcastRegistrationRecordList", method = RequestMethod.POST)
    @ApiOperation("分页获取广播登记记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public Pager<BroadcastRegistrationRecordDto> getBroadcastRegistrationRecordList(@RequestBody BroadcastRegistrationRecordRequest request) {
        return hjService.getBroadcastRegistrationRecordList(request);
    }

    @RequestMapping(value = "/getBroadcastRegistrationRecord", method = RequestMethod.POST)
    @ApiOperation("获取广播记录详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<BroadcastRegistrationRecordDto> getBroadcastRegistrationRecord(@RequestBody HuiJuServiceIDRequest request) {
        return hjService.getBroadcastRegistrationRecord(request);
    }

    @RequestMapping(value = "/CancelBroadcast", method = RequestMethod.POST)
    @ApiOperation("取消广播订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult cancelBroadcast(@RequestBody HuiJuServiceIDRequest request) {
        return hjService.cancelBroadcast(request);
    }

    @RequestMapping(value = "/BroadcastRegistration", method = RequestMethod.POST)
    @ApiOperation("广播下单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<BroadcastRegistrationRecordDto> broadcastRegistration(@RequestBody BroadcastRegistrationRequest request) {
        return hjService.broadcastRegistration(request);
    }

    @RequestMapping(value = "/GetLostArticleRegistrationRecordList", method = RequestMethod.POST)
    @ApiOperation("分页获取失物订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public Pager<LostArticleRegistrationRecordDto> getLostArticleRegistrationRecordList(@RequestBody LostArticleRegistrationRecordRequest request) {
        return hjService.getLostArticleRegistrationRecordList(request);
    }

    @RequestMapping(value = "/GetLostArticleRegistrationRecord", method = RequestMethod.POST)
    @ApiOperation("失物订单详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<LostArticleRegistrationRecordDto> getLostArticleRegistrationRecord(@RequestBody HuiJuServiceIDRequest request) {
        return hjService.getLostArticleRegistrationRecord(request);
    }


    @RequestMapping(value = "/UpdateLostArticleStatus", method = RequestMethod.POST)
    @ApiOperation("变更失物订单状态")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult updateLostArticleStatus(@RequestBody UpdateLostArticleStatusRequest request) {
        return hjService.updateLostArticleStatus(request);
    }

    @RequestMapping(value = "/LostArticleRegistration", method = RequestMethod.POST)
    @ApiOperation("失物下单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<LostArticleRegistrationRecordDto> lostArticleRegistration(@RequestBody LostArticleRegistrationRequest request) {
        return hjService.lostArticleRegistration(request, true);
    }

    /**
     * 模糊搜索失物订单编号
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetRecruitmentOrderNoByOrderNo", method = RequestMethod.POST)
    @ApiOperation("模糊搜索失物订单编号")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<String>> getRecruitmentOrderNoByOrderNo(@RequestBody RecruitmentOrderNoByOrderNoRequest request) {
        return hjService.getRecruitmentOrderNoByOrderNo(request);
    }

    /**
     * 刷失物的分类数据
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/BrushServiceRegisterCategoryData", method = RequestMethod.POST)
    @ApiOperation("刷失物的分类数据")
    public BizResult brushServiceRegisterCategoryData(@RequestBody BaseMallIDRequest request) {
        return hjService.brushServiceRegisterCategoryData(request);
    }
    //region 小程序评分

    /**
     * 获取评分标签
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetCommentLabel", method = RequestMethod.POST)
    @ApiOperation("获取评分标签")
    public BizResult<List<AppCommentLabelDto>> getCommentLabel(@RequestBody BaseMallIDRequest request) {
        return hjService.getCommentLabel(request);
    }

    /**
     * 提交反馈
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/SubmitComment", method = RequestMethod.POST)
    @ApiOperation("提交反馈")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult submitComment(@RequestBody SubmitCommentRequest request) {
        return hjService.submitComment(request);
    }

    /**
     * 今日是否提交过
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/HasSubmitCommentByDay", method = RequestMethod.POST)
    @ApiOperation("今日是否提交过")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> hasSubmitCommentByDay(@RequestBody BaseMallIDRequest request) {
        return hjService.hasSubmitCommentByDay(request);
    }

    /**
     * 获取今日提交数据
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetCommentRecordByDay", method = RequestMethod.POST)
    @ApiOperation("获取今日提交数据")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<AppCommentRecordDto> GetCommentRecordByDay(@RequestBody BaseMallIDRequest request) {
        return hjService.GetCommentRecordByDay(request);
    }
    //endregion

    //region 服务全部订单
    @RequestMapping(value = "/ServiceOrderList", method = RequestMethod.POST)
    @ApiOperation("服务订单列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<ServiceOrderResponse>> serviceOrderList(@RequestBody ServiceOrderRequest request) {
        return getResult(x -> hjService.serviceOrderList(x), request);
    }
    @RequestMapping(value = "/ServiceOrderCount", method = RequestMethod.POST)
    @ApiOperation("未完结服务订单数量")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Long> serviceOrderCount(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> hjService.serviceOrderCount(x), request);
    }
    //endregion
    //region 根据车牌号查询会员信息

    /**
     * 根据车牌号查询会员信息
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetUserInfoByPlateNo", method = RequestMethod.POST)
    @ApiOperation("根据车牌号查询会员信息")
    public BizResult<UserInfoByPlateNoDto> getUserInfoByPlateNo(@RequestBody GetUserInfoByPlateNoRequest request) {
        return hjService.getUserInfoByPlateNo(request);
    }
    //endregion

    //region 宜家荟聚车场订单定制开票

    /**
     * 宜家荟聚车场订单查询
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getParkInvoiceOrderList", method = RequestMethod.POST)
    public BizResult<List<ParkInvoiceOrderDto>> getParkInvoiceOrderList(@RequestBody ParkInvoiceOrderListRequest request) {
        return hjService.getParkInvoiceOrderList(request);
    }

    /**
     * 开具发票预下单
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/preOpenInvoiceOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<InvoicingResponse> preOpenInvoiceOrder(@RequestBody PreOpenInvoiceOrderRequest request) {
        return hjService.preOpenInvoiceOrder(request);
    }

    //endregion

    //region 荟聚员工认证
    @PostMapping("applyHJEmployee")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> applyHJEmployee(@RequestBody ApplyHJEmployeeRequest request) {
        return getResult(x -> hjService.applyHJEmployee(x), request);
    }

    @PostMapping("applyHJEmployeeResult")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ApplyHJEmployeeResponse> applyHJEmployeeResult(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> hjService.applyHJEmployeeResult(x), request);
    }

    @PostMapping("HJOfficeConfigList")
    public BizResult<List<String>> HJOfficeConfigList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> hjService.HJOfficeConfigList(x), request);
    }

    @PostMapping("getCouponList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CouponListResponse> getCouponList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> hjService.getCouponList(x), request);
    }

    @PostMapping("asyncCreateMember")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> asyncCreateMember(@RequestBody AsyncCreateMemberRequest request) {
        return getResult(x -> hjService.asyncCreateMember(x), request);
    }
    //endregion


    //region 荟聚 - 极验插件 二次验证
    @PostMapping("Validate")
    public BizResult<Boolean> validate(@RequestBody ValidateRequest request) {
        return getResult(x -> hjService.validate(x), request);
    }
    //endregion

    //region 小程序首页对接宜家产品展示

    /**
     * 获取小程序首页对接宜家产品展示
     * @return
     */
    @PostMapping("GetYiJiaContentLivat")
    public BizResult getYiJiaContentLivat(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hjService.getYiJiaContentLivat(x), request);
    }
    //endregion



    //region 荟聚隐私接口
    @PostMapping("/Consent")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Boolean> consent(@RequestBody ConsentRequest request) {
        return consentService.consent(request);
    }

    @PostMapping("/GetConsent")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Boolean> getConsent(@RequestBody ConsentRequest request) {
        return consentService.getConsent(request);
    }

    //endregion

    //region 荟聚集团 商户图片查询
    @PostMapping("/Merchant/GetImage")
    @ApiOperation("查询商户已配置图片")
    public BizResult<HJMerchantImageItemResponse> getMerchantImage(@RequestBody HJMerchantImageQueryRequest request) {
        return getResult(x -> hjService.queryMerchantImage(x), request);
    }
    //endregion

}
