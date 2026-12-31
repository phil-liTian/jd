package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.request.brand.BrandBaseRequest;
import com.jd.mallcoo.custom.contract.request.steamerticket.SteamerTicketSyncRequest;
import com.jd.mallcoo.custom.contract.response.brand.ExchangeResponse;
import com.jd.mallcoo.custom.contract.response.brand.GetInfoResponse;
import com.jd.mallcoo.custom.contract.response.brand.RegisterResponse;
import com.jd.mallcoo.custom.core.service.custom.SteamerTicketService;
import com.jd.mallcoo.custom.core.service.custom.TXHuaiHaiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("Brand")
@Api(tags = "高德云台-品牌会员接口")
public class TXHuaiHaiController extends BaseContoller{
    @Autowired
    TXHuaiHaiService huaiHaiService;

    @RequestMapping(value = "/VipRegister", method = RequestMethod.POST)
    @ApiOperation("注册会员")
    public BizResult<RegisterResponse> VipRegister(@RequestBody BrandBaseRequest request) {
        return huaiHaiService.vipRegister(request);
    }

    @RequestMapping(value = "/VipExchange", method = RequestMethod.POST)
    @ApiOperation("积分兑换")
    public BizResult<ExchangeResponse> VipExchange(@RequestBody BrandBaseRequest request) {
        return huaiHaiService.vipExchange(request);
    }

    @RequestMapping(value = "/VipGetInfo", method = RequestMethod.POST)
    @ApiOperation("查询会员信息")
    public BizResult<GetInfoResponse> VipGetInfo(@RequestBody BrandBaseRequest request) {
        return huaiHaiService.vipGetInfo(request);

    }
}
