package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.dlsdgc.*;
import com.jd.mallcoo.custom.core.service.custom.DaLianShiDaiService;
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

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:03
 */
@RestController
@Api(tags = "大连时代广场")
@RequestMapping("DLSDGC")
public class DaLianShiDaiController extends BaseController {

    @Autowired
    private DaLianShiDaiService daLianShiDaiService;

    @RequestMapping(value = "/GetGiftActivityInfo", method = RequestMethod.POST)
    @ApiOperation("获取定制积分换礼活动大图及规则")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GiftActivityInfoResponse> getGiftActivityInfo(
            @RequestBody GiftActivityRequest request) {
        return getResult(x->daLianShiDaiService.getGiftActivityInfo(x), request);
    }

    @RequestMapping(value = "/GetGiftCouponInfo", method = RequestMethod.POST)
    @ApiOperation("获取积分换礼活动及兑换券信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GiftActivityResponse> getGiftCouponInfo(
            @RequestBody GiftActivityRequest request) {
        return getResult(x->daLianShiDaiService.getGiftCouponInfo(x), request);
    }
    @RequestMapping(value = "/GetUsableBonus", method = RequestMethod.POST)
    @ApiOperation("获取可参与积分")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Double> getUsableBonus(@RequestBody UsableBonusRequest request)
    {
        return new BizResult<>(daLianShiDaiService.getUsableBonus(request));
    }

    @RequestMapping(value = "/ExchangeGift", method = RequestMethod.POST)
    @ApiOperation("兑换礼品")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> exchangeGift(@RequestBody ExchangeGiftRequest request){
        return getResult(x->daLianShiDaiService.exchangeGift(x), request);
    }

    @RequestMapping(value = "/GetOrderList", method = RequestMethod.POST)
    @ApiOperation("兑换记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<GiftExchangeOrderModel>> getOrderList(@RequestBody ExchangeOrderRequest request)
    {
        return getResult(x->daLianShiDaiService.getOrderList(x), request);
    }
}
