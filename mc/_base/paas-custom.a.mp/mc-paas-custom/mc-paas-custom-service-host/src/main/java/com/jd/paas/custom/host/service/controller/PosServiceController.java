package com.jd.paas.custom.host.service.controller;

import com.jd.paas.custom.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.service.contract.request.PayNotifyRequest;
import com.jd.paas.custom.service.contract.request.*;
import com.jd.paas.custom.service.contract.response.PayNotifyResponse;
import com.jd.paas.custom.service.contract.response.dto.RefundResultDto;
import com.jd.paas.custom.service.contract.request.coupon.*;
import com.jd.paas.custom.service.contract.response.dto.coupon.*;
import com.jd.paas.custom.service.core.service.CombinationCouponService;
import com.jd.paas.custom.service.core.service.PosService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 15:08
 * @Desc POS定制接口
 */
@Api(tags = "提供给外部调用的接口")
@RestController
@RequestMapping("/pos")
public class PosServiceController {
    @Autowired
    private PosService posService;
    @Autowired
    private CombinationCouponService combinationCouponService;

    //region pos退单
    /**
     * 退单预校验
     * @param request 请求参数
     * @return
     */
    @PostMapping("/refund/preCheck")
    @ApiOperation("退单预校验")
    public BizResult refundPreCheck(@RequestBody RefundCheckByTradeNoRequest request) {
        BizResult<Boolean> ret = posService.refundPreCheck(request);
        return new BizResult<>(ret.getBizCode(),ret.getMsg());
    }

    /**
     * 执行退单
     * @param request
     * @return
     */
    @PostMapping("/refund/deal")
    @ApiOperation("执行退单")
    public BizResult<RefundResultDto> refundDeal(@RequestBody RefundByTradeNoRequest request) {
        return posService.refundDeal(request);
    }

    @PostMapping(value = "/payNotify")
    @ApiOperation("支付中心回调-支付通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse payNotify(@RequestBody PayNotifyRequest request) {
        return posService.payNotify(request);
    }
    //endregion


    //region 组合券核销
    /**
     * 查询会员可用券接口
     * @param request 请求参数
     * @return 可用券列表
     */
    @PostMapping("/coupon/available-coupons")
    @ApiOperation("查询会员可用券接口")
    public BizResult<AvailableCouponsDto> getAvailableCoupons(@RequestBody AvailableCouponsRequest request) {
        return combinationCouponService.getAvailableCoupons(request);
    }

    /**
     * 券组合核销检查接口
     * @param request 请求参数
     * @return 券组合核销检查结果
     */
    @PostMapping("/coupon/verify-combination")
    @ApiOperation("券组合核销检查接口")
    public BizResult<CouponVerifyCombinationDto> verifyCouponCombination(@RequestBody CouponVerifyCombinationRequest request) {
        return combinationCouponService.verifyCouponCombination(request);
    }

    /**
     * 券组合核销接口
     * @param request 请求参数
     * @return 券组合核销结果
     */
    @PostMapping("/coupon/verify")
    @ApiOperation("券组合核销接口")
    public BizResult<CouponVerifyDto> verifyCoupon(@RequestBody CouponVerifyRequest request) {
        return combinationCouponService.verifyCoupon(request);
    }

    /**
     * 券核销单查询接口
     * @param request 请求参数
     * @return 券核销单信息
     */
    @PostMapping("/coupon/verify-order")
    @ApiOperation("券核销单查询接口")
    public BizResult<CouponVerifyOrderDto> getCouponVerifyOrder(@RequestBody CouponVerifyOrderRequest request) {
        return combinationCouponService.getCouponVerifyOrder(request);
    }

    /**
     * 券撤销核销接口
     * @param request 请求参数
     * @return 券撤销核销结果
     */
    @PostMapping("/coupon/cancel-verify")
    @ApiOperation("券撤销核销接口")
    public BizResult<CouponCancelVerifyDto> cancelCouponVerify(@RequestBody CouponCancelVerifyRequest request) {
        return combinationCouponService.cancelCouponVerify(request);
    }

    /**
     * 券核销规则状态刷新
     * @return
     */
    @PostMapping("/coupon/refresh-verify-status")
    @ApiOperation("券核销规则状态刷新")
    public BizResult refreshCouponVerifyRule() {
        return combinationCouponService.refreshCouponVerifyRule();
    }
    //endregion
}
