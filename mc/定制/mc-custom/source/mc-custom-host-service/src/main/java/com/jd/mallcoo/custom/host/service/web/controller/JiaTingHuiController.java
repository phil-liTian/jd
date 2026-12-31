package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQSendCouponRequest;
import com.jd.mallcoo.custom.contract.request.jiaTingHui.ParkCouponUseRequest;
import com.jd.mallcoo.custom.core.service.custom.JiaTingHuiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/JiaTingHui/")
@Api(tags = "嘉亭荟OpenAPI接口")
public class JiaTingHuiController extends BaseContoller{
    @Autowired
    private JiaTingHuiService jiaTingHuiService;

    @ApiOperation("券核销接口")
    @RequestMapping(value = "OpenAPI/ParkCouponUse", method = RequestMethod.POST)
    public BizResult<Boolean> parkCouponUse(@RequestBody ParkCouponUseRequest request) {
        return jiaTingHuiService.parkCouponUse(request);
    }

    @ApiOperation("券发放事件")
    @RequestMapping(value = "MQ/SendCoupon", method = RequestMethod.POST)
    public BizResult sendCoupon(@RequestBody MQSendCouponRequest request) {
        return jiaTingHuiService.sendCoupon(request);
    }

    //todo 定时任务
    @RequestMapping(value = "CouponRecordTaskJob", method = RequestMethod.POST)
    @ApiOperation("券记录定时任务")
    public BizResult CouponRecordTaskJob() {
        return jiaTingHuiService.couponRecordTaskJob();
    }

    //endregion


}
