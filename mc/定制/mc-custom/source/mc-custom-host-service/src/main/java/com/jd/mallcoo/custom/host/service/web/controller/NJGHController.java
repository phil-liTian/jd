package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.base.PayNotifyRequest;
import com.jd.mallcoo.custom.contract.base.RefundNotifyDto;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.core.service.custom.NJGHOrderService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 南京光环来宾楼 - 预约订单 Controller
 *
 * @author liuxiaoqing45
 */
@Api(tags = "南京光环来宾楼-预约订单")
@RestController
@RequestMapping("/NJGH")
public class NJGHController extends BaseContoller {

    @Autowired
    private NJGHOrderService njghOrderService;

    // region 支付/退款回调

    @PostMapping(value = "/PayNotify")
    @ApiOperation("支付中心回调-支付通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse payNotify(@RequestBody PayNotifyRequest request) {
        return njghOrderService.payNotify(request);
    }

    @PostMapping(value = "/RefundNotify")
    @ApiOperation("支付中心回调-退款通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse refundNotify(@RequestBody RefundNotifyDto request) {
        return njghOrderService.refundNotify(request);
    }

    // endregion

    // region 超时取消（Job 触发）

    @PostMapping(value = "/CancelTimeoutOrders")
    @ApiOperation("超时未支付自动取消")
    public BizResult<Integer> cancelTimeoutOrders() {
        try {
            int count = njghOrderService.cancelTimeoutOrders();
            return new BizResult<>(count);
        } catch (Exception e) {
            return new BizResult<>(0, e.getMessage());
        }
    }

    @PostMapping(value = "/ExpireTimeoutOrders")
    @ApiOperation("超时未使用自动过期")
    public BizResult<Integer> expireTimeoutOrders() {
        try {
            int count = njghOrderService.expireTimeoutOrders();
            return new BizResult<>(count);
        } catch (Exception e) {
            return new BizResult<>(0, e.getMessage());
        }
    }

    // endregion
}