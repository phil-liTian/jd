package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.base.PayNotifyRequest;
import com.jd.mallcoo.custom.contract.base.RefundNotifyDto;
import com.jd.mallcoo.custom.contract.dto.jinguanghua.CardExpirationNoticeRequest;
import com.jd.mallcoo.custom.contract.dto.wxminiapp.GenerateSchemeRequest;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.core.client.liteapp.dto.GenerateSchemeDto;
import com.jd.mallcoo.custom.core.service.custom.JGHService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * @author
 * @date 2022-09-01
 */
@RestController
@RequestMapping("/JGH")
@Api(tags = "金光华-储值卡服务接口")
public class JGHController extends BaseContoller {

    @Autowired
    private JGHService jghService;

    /**
     * 储值卡过期通知
     * @return
     */
    @PostMapping(value = "/CardExpirationNotice")
    @ApiOperation("储值卡过期通知")
    public BizResult<Boolean> cardExpirationNotice(@RequestBody CardExpirationNoticeRequest request)
    {
        return getResult(()->jghService.cardExpirationNotice(request));
    }

    @RequestMapping(value = "/orderExpire", method = RequestMethod.POST)
    @ApiOperation("超时未支付，取消订单")
    public BizResult<Boolean> orderExpire() {
        return getResult(()->jghService.orderExpire());
    }


    @PostMapping(value = "/PayNotify")
    @ApiOperation("支付中心回调-支付通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse payNotify(@RequestBody PayNotifyRequest request) {
        return jghService.payNotify(request);
    }

    @PostMapping(value = "/RefundNotify")
    @ApiOperation("支付中心回调-退款通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse refundNotify(@RequestBody RefundNotifyDto request) {
        return jghService.refundNotify(request);
    }

    //region test
    //endregion

}
