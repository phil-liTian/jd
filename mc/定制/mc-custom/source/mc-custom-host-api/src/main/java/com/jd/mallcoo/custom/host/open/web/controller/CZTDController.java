package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.cztd.GetMerchantPositionRequest;
import com.jd.mallcoo.custom.contract.response.cztd.GetMerchantMapConfigResponse;
import com.jd.mallcoo.custom.contract.response.cztd.GetMerchantPositionDetailResponse;
import com.jd.mallcoo.custom.contract.response.cztd.GetMerchantPositionResponse;
import com.jd.mallcoo.custom.core.service.custom.cztd.MerchantPositionService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;


@RestController
@RequestMapping("/CZTD")
@Api(tags = "创智天地相关定制接口")
public class CZTDController extends BaseController{

    @Autowired
    private MerchantPositionService merchantPositionService;

    @ApiOperation("查看地图配置")
    @RequestMapping(value = "/GetMerchantMapConfig", method = RequestMethod.POST)
    public BizResult<GetMerchantMapConfigResponse> getMerchantMapConfig(@RequestBody BaseMallIDRequest request){
        return getResult(x -> merchantPositionService.getMerchantMapConfig(x), request);
    }

    @ApiOperation("查询商户配置")
    @RequestMapping(value = "/GetMerchantPositionList", method = RequestMethod.POST)
    public BizResult<Pager<GetMerchantPositionResponse>> getMerchantPositionList(@RequestBody GetMerchantPositionRequest request){
        return merchantPositionService.getMerchantPositionList(request);
    }

    @ApiOperation("查询商户配置详情")
    @RequestMapping(value = "/GetMerchantPosition", method = RequestMethod.POST)
    public BizResult<GetMerchantPositionDetailResponse> getMerchantPosition(@RequestBody IdRequest request){
        return merchantPositionService.getMerchantPosition(request);
    }



}
