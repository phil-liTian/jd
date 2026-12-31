package com.jd.mallcoo.custom.host.service.web.controller;


import com.jd.mallcoo.custom.contract.base.mq.CouponExpireNotifyRequest;
import com.jd.mallcoo.custom.contract.dto.hj.hjQueryUserRequest;
import com.jd.mallcoo.custom.core.service.custom.HJService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/HJ")
@Api(tags = "荟聚服务")
public class HJContoller extends  BaseContoller {


    @Autowired
    private HJService hjService;

    @RequestMapping(value = "/orderExpire", method = RequestMethod.POST)
    @ApiOperation("荟聚订单超时未支付，取消订单")
    public BizResult<Boolean> orderExpire() {
        return  getResult(()->hjService.orderExpire());
    }
    @RequestMapping(value = "/CouponExpirNotify", method = RequestMethod.POST)
    @ApiOperation("券过期退款(由券过期事件触发)")
    public BizResult<Boolean> CouponExpirNotify(@RequestBody CouponExpireNotifyRequest request) {
        return  getResult(()->hjService.CouponExpirNotify(request));
    }

    @RequestMapping(value = "/hjQueryUser", method = RequestMethod.POST)
    @ApiOperation("荟聚查询会员")
    public BizResult<Boolean> hjQueryUser(@RequestBody hjQueryUserRequest request) {
        return  getResult(()->hjService.hjQueryUser(request));
    }


}
