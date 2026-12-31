package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.request.xinghePoint.GetShopListRequest;
import com.jd.mallcoo.custom.contract.response.xingheCZK.GetShopListV2Response;
import com.jd.mallcoo.custom.contract.response.xinghePoint.PointDeductionRuleResponse;
import com.jd.mallcoo.custom.core.service.custom.XingHePointService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/XingHe/Point")
@Api(tags = "星河集团积分抵现API接口")
public class XingHePointController extends BaseController {

    @Autowired
    private XingHePointService xhjService;

    @ApiOperation("获取集团积分抵现配置")
    @PostMapping(value = "/GetDeductionMallRule")
    public BizResult<PointDeductionRuleResponse> getDeductionMallRule(@RequestBody IdRequest request) {
        return getResult(x -> xhjService.getDeductionMallRule(x), request);
    }


    @RequestMapping(value = "/GetShopList", method = RequestMethod.POST)
    @ApiOperation("抵扣商户列表[平铺]")
    public BizResult<GetShopListV2Response> getShopList(
            @RequestBody GetShopListRequest request) {
        return getResult(x-> xhjService.getShopList(x), request);
    }
}
