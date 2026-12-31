package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQSendCouponRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCouponRequest;
import com.jd.mallcoo.custom.core.service.custom.ZhongDaGuoJiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/ZDGJ")
@Api(tags = "中大国际")
public class ZDGJController extends BaseContoller {
    @Autowired
    private ZhongDaGuoJiService zhongDaGuoJiService;
    @PostMapping("/sendCoupon")
    public BizResult<Boolean> sendMISCoupon(@RequestBody MQSendCouponRequest request) {
        return getResult(x -> zhongDaGuoJiService.sendCoupon(x), request);
    }

    @PostMapping(value = "/UseCoupon")
    public BizResult useCoupon(@RequestBody MQUseCouponRequest request) {
        return getResult(x -> zhongDaGuoJiService.useCoupon(x), request);
    }


}
