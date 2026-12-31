package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.base.PayNotifyRequest;
import com.jd.mallcoo.custom.contract.base.RefundNotifyDto;
import com.jd.mallcoo.custom.contract.dto.hj.RefundforServiceRequest;
import com.jd.mallcoo.custom.contract.dto.sanlitun.*;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.payOrderNotifyRequest;
import com.jd.mallcoo.custom.core.service.custom.SanlitunService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.RequiredArgsConstructor;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * @author jiangzhiwei15
 */
@RestController
@RequestMapping("/Sanlitun")
@Api(tags = "三里屯服务")
public class SanlitunController extends BaseContoller {
    @Autowired
    private SanlitunService sanlitunService;

    /**
     * 三里屯创建支付订单
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/createPayOrder")
    @ApiOperation("三里屯创建支付订单")
    public BizResult<CreatePayOrderResponse> createCombinePayOrder(@RequestBody CreatePayOrderRequest request) {
        return getResult(x -> sanlitunService.createCombinePayOrder(x), request);
    }

    /**
     * 查询支付订单状态
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/combineOrderStateQuery")
    @ApiOperation("查询支付订单状态")
    public BizResult<OrderStateQueryResponse> combineOrderStateQuery(@RequestBody OrderStateQueryRequest request) {
        return getResult(x -> sanlitunService.combineOrderStateQuery(x), request);
    }

    /**
     * 合并订单支付渠道预下单
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getCombineOrderParams")
    @ApiOperation("合并订单支付渠道预下单")
    public BizResult<CombineOrderPayParamsResult> getCombineOrderParams(@RequestBody CombineOrderPayParamsParam request) {
        return getResult(x -> sanlitunService.getCombineOrderParams(x), request);
    }

    /**
     * 获取合并订单相关信息
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getCombineOrderInfo")
    @ApiOperation("获取合并订单相关信息")
    public BizResult<CombineOrderInfoResult> getCombineOrderInfo(@RequestBody CombineOrderInfoParam request) {
        return getResult(x -> sanlitunService.getCombineOrderInfo(x), request);
    }

    /**
     * 获取合并订单相关信息
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/createCombineOrderRefund")
    @ApiOperation("获取合并订单相关信息")
    public BizResult<CreateRefundOrderResponse> createCombineOrderRefund(@RequestBody CreateRefundOrderRequest request) {
        return getResult(x -> sanlitunService.createCombineOrderRefund(x), request);
    }


    /**
     * 解冻资金
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/sharingFinishOrder")
    @ApiOperation("获取合并订单相关信息")
    public BizResult<SharingFinishOrderResult> sharingFinishOrder(@RequestBody SharingFinishOrderParam request) {
        return getResult(x -> sanlitunService.sharingFinishOrder(x), request);
    }


    @PostMapping(value = "/PayNotify")
    @ApiOperation("支付通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse payNotify(@RequestBody PayNotifyRequest request) {
        return sanlitunService.payNotify(request);
    }

    @PostMapping(value = "/refundNotify")
    @ApiOperation("支付通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse refundNotify(@RequestBody RefundNotifyDto request) {
        return sanlitunService.refundNotify(request);
    }
}
