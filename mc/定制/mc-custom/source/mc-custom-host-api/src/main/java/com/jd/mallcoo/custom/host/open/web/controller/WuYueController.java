package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.wuyue.*;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.payOrderNotifyRequest;
import com.jd.mallcoo.custom.contract.response.InvoicingResponse;
import com.jd.mallcoo.custom.core.service.custom.WYService;
import com.jd.mallcoo.custom.core.service.custom.WuYueMonthParkService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 吾悦接口
 *
 * @author yeshuaihui
 */
@RestController
@Api(tags = "吾悦")
@RequestMapping("WuYue")
public class WuYueController extends BaseController {
    @Autowired
    private WuYueMonthParkService wuYueMonthParkService;
    @Autowired
    private WYService wyService;

    /**
     * 吾悦车场列表
     *
     * @return
     */
    @RequestMapping(value = "/getWyParkConfig", method = RequestMethod.POST)
    @ApiOperation("吾悦车场列表")
    public BizResult<List<WyMonthParkConfigResponse>> getWyParkConfig() {
        return getResult(() -> wuYueMonthParkService.getWyParkConfig());
    }

    /**
     * 根据商场ID查询月租车场配置
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getWyParkConfigByMallid", method = RequestMethod.POST)
    @ApiOperation("根据ID查询月租车场配置")
    public BizResult<WyMonthParkConfigResponse> getWyParkConfigByMallid(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.getWyParkConfigByMallid(x), request);
    }


    /**
     * 根据ID查询月租车场配置
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getWyParkConfigById", method = RequestMethod.POST)
    @ApiOperation("根据ID查询月租车场配置")
    public BizResult<WyMonthParkConfigResponse> getWyParkConfigById(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.getWyParkConfigById(x), request);
    }

    /**
     * 查询用户绑定的车牌
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getUserBindCards", method = RequestMethod.POST)
    @ApiOperation("查询用户绑定的车牌")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<CardBindResponse>> getUserBindCards(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> wuYueMonthParkService.getUserBindCards(x), request);
    }

    /**
     * 验证车辆是否被绑定
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getValidateBindData", method = RequestMethod.POST)
    @ApiOperation("验证车辆是否被绑定")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ValidateBindData> getValidateBindData(@RequestBody CardValidateRequest request) {
        return getResult(x -> wuYueMonthParkService.getValidateBindData(x), request);
    }

    /**
     * 绑定车牌
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/bindCardNo", method = RequestMethod.POST)
    @ApiOperation("绑定车牌")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<BindCardNoResponse> bindCardNo(@RequestBody BindCardNoRequest request) {
        return getResult(x -> wuYueMonthParkService.bindCardNo(x), request);
    }

    /**
     * 创建申请单
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/createApply", method = RequestMethod.POST)
    @ApiOperation("创建申请单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Long> createApply(@RequestBody CreateApplyRequest request) {
        return getResult(x -> wuYueMonthParkService.createApply(x), request);
    }

    /**
     * 提交申请单
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/submitApply", method = RequestMethod.POST)
    @ApiOperation("提交申请单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> submitApply(@RequestBody SubmitApplyRequest request) {
        return getResult(x -> wuYueMonthParkService.submitApply(x), request);
    }

    /**
     * 申请单记录
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getApplyRecord", method = RequestMethod.POST)
    @ApiOperation("申请单记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<GetApplyRecordResponse>> getApplyRecord(@RequestBody GetApplyRecordRequest request) {
        return getResult(x -> wuYueMonthParkService.getApplyRecord(x), request);
    }

    /**
     * 申请单详情
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getApplyById", method = RequestMethod.POST)
    @ApiOperation("申请单详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetApplyByIdResponse> getApplyById(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.getApplyById(x), request);
    }

    /**
     * 支付
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/payOfApply", method = RequestMethod.POST)
    @ApiOperation("支付")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<PayOfApplyResponse> payOfApply(@RequestBody PayOfApplyRequest request) {
        return getResult(x -> wuYueMonthParkService.payOfApply(x), request);
    }

    /**
     * 取消支付订单
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/cancelPay", method = RequestMethod.POST)
    @ApiOperation("取消支付")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> cancelPay(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.cancelPay(x), request);
    }


    /**
     * 支付成功通知
     *
     * @param request
     * @return
     */
    @ApiOperation("支付成功通知")
    @IgnoreResponseBodyAdvice
    @RequestMapping(value = "/YZCPayOrderNotify", method = RequestMethod.POST)
    public PayNotifyResponse YZCPayOrderNotify(@RequestBody payOrderNotifyRequest request) {
        return wuYueMonthParkService.yzcPayOrderNotify(request);
    }


    /**
     * 取消订单
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/cancelApply", method = RequestMethod.POST)
    @ApiOperation("取消订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> cancelApply(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.cancelApply(x), request);
    }

    /**
     * 重新申请
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/reshApply", method = RequestMethod.POST)
    @ApiOperation("重新申请")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Long> reshApply(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.reshApply(x), request);
    }

    /**
     * 编辑申请单
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/editApply", method = RequestMethod.POST)
    @ApiOperation("编辑申请单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreateApplyResponse> editApply(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.editApply(x), request);
    }

    /**
     * 支付记录
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/payOrderbyApplyId", method = RequestMethod.POST)
    @ApiOperation("支付记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<ParkOrderResponse>> payOrderbyApplyId(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.payOrderbyApplyId(x), request);
    }

    /**
     * 根据id查询绑定车辆信息
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/cardDetail", method = RequestMethod.POST)
    @ApiOperation("根据id查询绑定车辆信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CardDetailResponse> cardDetail(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.cardDetail(x), request);
    }


    /**
     * 修改车主车辆信息
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/editCard", method = RequestMethod.POST)
    @ApiOperation("修改车主车辆信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> editCard(@RequestBody EditCardRequest request) {
        return getResult(x -> wuYueMonthParkService.editCard(x), request);
    }

    /**
     * 解绑车辆
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/unbindCard", method = RequestMethod.POST)
    @ApiOperation("解绑车辆")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> unbindCard(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.unbindCard(x), request);
    }

    /**
     * 支付订单列表
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/payOrderList", method = RequestMethod.POST)
    @ApiOperation("支付订单列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<ParkOrderResponse>> payOrderList(@RequestBody PayOrderListRequest request) {
        return getResult(x -> wuYueMonthParkService.payOrderList(x), request);
    }

    /**
     * 支付订单详情
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/payOrderDetail", method = RequestMethod.POST)
    @ApiOperation("支付订单详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<PayOrderDetailResponse> payOrderDetail(@RequestBody IdRequest request) {
        return getResult(x -> wuYueMonthParkService.payOrderDetail(x), request);
    }


    @RequestMapping(value = "/invoicing", method = RequestMethod.POST)
    @ApiOperation("开票")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<InvoicingResponse> invoicing(@RequestBody InvoicingRequest request) {
        return getResult(x -> wuYueMonthParkService.invoicing(x), request);
    }

    @RequestMapping(value = "/testnoticeReviewer", method = RequestMethod.POST)
    @ApiOperation("测试通知人")
    public BizResult<Boolean> testnoticeReviewer() {
        return getResult(() -> wuYueMonthParkService.testnoticeReviewer());
    }

    @RequestMapping(value = "/change", method = RequestMethod.POST)
    public BizResult<Boolean> change() {
        return getResult(() -> wuYueMonthParkService.change());
    }

    //region 用户投诉咨询
    @RequestMapping(value = "/addFeedback", method = RequestMethod.POST)
    @ApiOperation("新增客户投诉")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult addFeedback(@RequestBody AddFeedbackRequest request) {
        return wyService.addFeedback(request);
    }

    @RequestMapping(value = "/feedbackList", method = RequestMethod.POST)
    @ApiOperation("客户反馈列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<FeedbackModel>> feedbackList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> wyService.feedbackList(x), request);
    }

    @RequestMapping(value = "/comment", method = RequestMethod.POST)
    @ApiOperation("客户评价")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult feedbackComment(@RequestBody FeedbackCommentRequest request) {
        return getResult(x -> wyService.feedbackComment(x), request);
    }
    //endregion

    @RequestMapping(value = "/syncWyUser", method = RequestMethod.POST)
    @ApiOperation("同步用户信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult syncWyUser(@RequestBody SyncWyUserRequest request) {
        return getResult(x -> wyService.syncWyUser(x), request);
    }
}
