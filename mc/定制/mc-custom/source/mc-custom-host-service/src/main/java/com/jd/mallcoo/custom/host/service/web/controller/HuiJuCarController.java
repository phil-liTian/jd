package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.base.InvoiceCenterNotifyRequest;
import com.jd.mallcoo.custom.contract.base.PayNotifyRequest;
import com.jd.mallcoo.custom.contract.base.RefundNotifyDto;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.core.service.custom.HJCarService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/HJCar")
@Api(tags = "荟聚月租车服务接口")
public class HuiJuCarController extends BaseContoller{

    @Autowired
    private HJCarService huiJuService;

    /**
     * 定时任务-取消未支付押金订单
     */
    @RequestMapping(value = "/CarOrderExpire", method = RequestMethod.POST)
    @ApiOperation("超时未支付，取消订单")
    public BizResult leaseOrderExpire() {
        return huiJuService.carOrderExpire();
    }

    @RequestMapping(value = "/ChangeOrderStatus", method = RequestMethod.POST)
    @ApiOperation("变更订单状态/每晚一次")
    public BizResult changeOrderStatus() {
        return huiJuService.changeOrderStatus();
    }


    @PostMapping(value = "/PayNotify")
    @ApiOperation("支付中心回调-支付通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse payNotify(@RequestBody PayNotifyRequest request) {
        return huiJuService.payNotify(request);
    }

    @PostMapping(value = "/RefundNotify")
    @ApiOperation("支付中心回调-退款通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse refundNotify(@RequestBody RefundNotifyDto request) {
        return huiJuService.refundNotify(request);
    }

    @RequestMapping(value = "/InvoiceCenterNotify", method = RequestMethod.POST)
    @ApiOperation("发票状态变更通知")
    public BizResult<Boolean> InvoiceCenterNotify(
            @RequestBody InvoiceCenterNotifyRequest request) {
        return getResult(x -> huiJuService.invoiceCenterNotify(x), request);
    }

}
