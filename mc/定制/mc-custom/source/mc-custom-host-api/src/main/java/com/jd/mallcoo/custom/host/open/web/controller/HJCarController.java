package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.InvoicingRequest;
import com.jd.mallcoo.custom.contract.base.InvoicingResponse;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjcar.*;
import com.jd.mallcoo.custom.contract.request.hjcar.SaveMonthCarAuthRequest;
import com.jd.mallcoo.custom.contract.response.hjcar.*;
import com.jd.mallcoo.custom.contract.response.xingheCZK.CreatePayOrderResponse;
import com.jd.mallcoo.custom.core.service.custom.HJCarService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;

@RestController
@Api(tags = "荟聚月租车API")
@RequestMapping("HJCar")
public class HJCarController extends BaseController{

    @Autowired
    private HJCarService huiJuService;

    @ApiOperation("查询基础配置")
    @RequestMapping(value = "/GetCarConfig", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetCarConfigResponse> GetCarConfig(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> huiJuService.getCarConfig(x), request);
    }

    @ApiOperation("查询套餐配置")
    @RequestMapping(value = "/GetMenuInfoConfig", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<MenuInfoResponse> GetMenuInfoConfig(@RequestBody @Valid GetMenuInfoRequest request){
        return getResult(x -> huiJuService.getMenuInfoConfig(x), request);
    }

    @ApiOperation("下单")
    @RequestMapping(value = "/CreateOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreatePayOrderResponse> CreateOrder(@RequestBody CreateOrderRequest request) {
        return getResult(x -> huiJuService.createOrderV1(x), request);
    }

    @ApiOperation("下单V2")
    @RequestMapping(value = "/CreateOrderV2", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreatePayOrderResponse> CreateOrderV2(@RequestBody CreateOrderRequest request) {
        return getResult(x -> huiJuService.createOrderV2(x), request);
    }

    @ApiOperation("订单续费")
    @RequestMapping(value = "/OrderRenewalFee", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreatePayOrderResponse> OrderRenewalFee(@RequestBody CreateOrderRequest request) {
        return getResult(x -> huiJuService.orderRenewalFee(x), request);
    }

    @ApiOperation("重新下单")
    @RequestMapping(value = "/ReCreateOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreatePayOrderResponse> ReCreateOrder(@RequestBody CreateOrderRequest request) {
        return getResult(x -> huiJuService.reCreateOrder(x), request);
    }

    @ApiOperation("我的订单")
    @RequestMapping(value = "/GetOrderList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<GetCarOrderResponse>> GetOrderList(@RequestBody GetOrderListRequest request){
        return getResult(x -> huiJuService.getOrderList(x), request);
    }


    @ApiOperation("订单详情")
    @RequestMapping(value = "/GetOrderDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetCarOrderResponse> GetOrderDetail(@RequestBody @Valid GetOrderDetailRequest request){
        return getResult(x -> huiJuService.getOrderDetail(x), request);
    }


    @ApiOperation("取消订单")
    @RequestMapping(value = "/CancelOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> CancelOrder(@RequestBody GetOrderDetailRequest request){
        return getResult(x -> huiJuService.cancelOrder(x), request);
    }


    @ApiOperation("订单退款")
    @RequestMapping(value = "/RefundOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> RefundOrder(@RequestBody GetOrderDetailRequest request){
        return getResult(x -> huiJuService.refundOrder(x), request);
    }

    @RequestMapping(value = "/invoicing", method = RequestMethod.POST)
    @ApiOperation("开票")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<InvoicingResponse> invoicing(@RequestBody InvoicingRequest request) {
        return getResult(x -> huiJuService.invoicing(x), request);
    }

    @ApiOperation("保存月租车购买协议授权")
    @RequestMapping(value = "/SaveMonthCarAuth", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> SaveMonthCarAuth(@RequestBody SaveMonthCarAuthRequest request) {
        return getResult(x -> huiJuService.saveMonthCarAuth(x), request);
    }

    @ApiOperation("查询月租车购买协议授权状态")
    @RequestMapping(value = "/CheckMonthCarAuth", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> CheckMonthCarAuth(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> huiJuService.checkMonthCarAuth(x), request);
    }


}

