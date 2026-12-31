package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.core.service.custom.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/BFC")
@Api(tags = "BFC服务")
public class BFCController extends BaseContoller {

    @Autowired
    private BFCService bfdService;

    @RequestMapping(value = "/MQ/UseCoupon", method = RequestMethod.POST)
    @ApiOperation("券核销事件")
    public BizResult UseCoupon(@RequestBody MQCustomUseCouponRequest request) {
        return bfdService.useCoupon(request);
    }


}
