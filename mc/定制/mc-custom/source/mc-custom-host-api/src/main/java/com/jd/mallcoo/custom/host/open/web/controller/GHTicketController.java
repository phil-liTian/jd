package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.ghTicket.*;
import com.jd.mallcoo.custom.contract.response.ghTicket.*;
import com.jd.mallcoo.custom.core.service.custom.GHTicketService;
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

import java.util.List;

@RestController
@Api(tags = "重庆光环票务预约-API接口")
@RequestMapping("/GHTicket")
public class GHTicketController extends BaseController {
    @Autowired
    private GHTicketService ghTicketService;

    /**
     * 分页获取产品基础信息
     */
    @ApiOperation("产品列表")
    @RequestMapping(value = "/GetProductList",method = RequestMethod.POST)
    public BizResult<ProductListResponse> getProductListByPage(@RequestBody GetProductListRequest request){
        return getResult(x->ghTicketService.getProductListByPage(x),request);
    }


    /**
     * 通过产品编号获取产品详情
     */
    @ApiOperation("通过产品编号获取产品详情")
    @RequestMapping(value = "/GetProductDetail", method = RequestMethod.POST)
    public BizResult<ProductDetailResponse> getProductDetailByCode(@RequestBody GetProductDetailRequest request)
    {
        return getResult(x->ghTicketService.getProductDetailByCode(x), request);
    }

    /**
     * 获取产品授权日历价格
     */
    @ApiOperation("获取产品授权日历价格")
    @RequestMapping(value = "/GetProductPriceList", method = RequestMethod.POST)
    public BizResult<List<GetProductPriceListResponse>> getProductPriceList(@RequestBody GetProductPriceListRequest request)
    {
        return getResult(x->ghTicketService.getProductPriceList(x), request);
    }

    /**
     * 获取产品分时库存
     */
    @ApiOperation("获取产品分时库存")
    @RequestMapping(value = "/GetProductDayPartStockList", method = RequestMethod.POST)
    public BizResult<List<GetProductDayPartStockListResponse>> getProductDayPartStockList(@RequestBody GetProductDayPartStockListRequest request)
    {
        return getResult(x->ghTicketService.getProductDayPartStockList(x), request);
    }


    /**
     * 创建订单
     */
    @ApiOperation("创建订单")
    @RequestMapping(value = "/CreateOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreateOrderResponse> createOrder(@RequestBody CreateOrderRequest request)
    {
        return getResult(x->ghTicketService.createOrder(x), request);
    }


    /**
     * 9、	查询订单详情
     */
    @ApiOperation("查询订单详情")
    @RequestMapping(value = "/GetOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetOrderDetailResponse> getOrder(@RequestBody GetOrderDetailRequest request)
    {
        return getResult(x->ghTicketService.getOrder(x), request);
    }


    /**
     * 10、	查询订单列表接口
     */
    @ApiOperation("查询订单列表接口")
    @RequestMapping(value = "/GetOrderList",method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetOrderListResponse> getOrderList(@RequestBody GetOrderListRequest request){
        return getResult(x->ghTicketService.getOrderList(x),request);
    }


    /**
     * 11、	退单申请接口
     */
    @ApiOperation("退单申请接口")
    @RequestMapping(value = "/RefundOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> refundOrder(@RequestBody RefundOrderRequest request)
    {
        return getResult(x->ghTicketService.refundOrder(x), request);
    }

    /**
     * 14、	用户待核销数统计接口
     */
    @ApiOperation("用户待核销数统计接口")
    @RequestMapping(value = "/CountCanUse", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CountCanUseResponse> countCanUse(@RequestBody BaseUserIdRequest request)
    {
        return getResult(x->ghTicketService.countCanUse(x), request);
    }

}
