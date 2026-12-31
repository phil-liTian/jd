package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQShoppingPostSaleRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQShoppingPostSaleReturnRequest;
import com.jd.mallcoo.custom.contract.dto.xsjc.CouponByIDOrVCodeDto;
import com.jd.mallcoo.custom.core.client.coupon.dto.CouponByIDOrVCodeParam;
import com.jd.mallcoo.custom.core.service.custom.XSJCService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.text.ParseException;

/**
 * @author liuxiaoqing45
 * @date 2025-03-18
 */
@RestController
@RequestMapping("/XSJC")
@Api(tags = "新世界城接口")
public class XSJCController {

    @Autowired
    private XSJCService xsjcService;

    @ApiOperation("通过券码获取该券的详细信息")
    @RequestMapping(value = "/GetCouponByVCode", method = RequestMethod.POST)
    public BizResult<CouponByIDOrVCodeDto> getCouponByVCode(@RequestBody CouponByIDOrVCodeParam request) {
        return xsjcService.GetCouponByVCode(request);
    }

    /**
     * 下单事件
     * @param request
     * @return
     */
    @ApiOperation("下单事件")
    @RequestMapping(value = "/MQShoppingPostSale", method = RequestMethod.POST)
    public BizResult   MQShoppingPostSale(@RequestBody  MQShoppingPostSaleRequest request) throws ParseException {
        return xsjcService.MQShoppingPostSale(request);
    }


    @ApiOperation("退单事件")
    @RequestMapping(value = "/MQShoppingPostSaleReturn", method = RequestMethod.POST)
    public BizResult   MQShoppingPostSaleReturn(@RequestBody  MQShoppingPostSaleReturnRequest request) throws ParseException {
        return xsjcService.MQShoppingPostSaleReturn(request);
    }
}
