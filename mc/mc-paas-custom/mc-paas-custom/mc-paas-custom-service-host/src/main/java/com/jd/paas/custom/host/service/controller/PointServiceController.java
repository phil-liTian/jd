package com.jd.paas.custom.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.service.contract.request.point.*;
import com.jd.paas.custom.service.contract.response.point.*;
import com.jd.paas.custom.service.core.service.PointService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/Point/OpenAPI")
@Api(tags = "积分抵现OpenAPI接口")
public class PointServiceController{
    @Autowired
    private PointService xingHePointService;

    @ApiOperation("预计算接口")
    @RequestMapping(value = "/PointDeductionCheck", method = RequestMethod.POST)
    public BizResult<PointDeductionCheckResponse> pointDeductionCheck(@RequestBody PointDeductionCheckRequest request) {
        return xingHePointService.pointDeductionCheck(request);
    }

    @ApiOperation("抵现扣除接口")
    @RequestMapping(value = "/PointDeductionUse", method = RequestMethod.POST)
    public BizResult<PointDeductionUseResponse> pointDeductionUse(@RequestBody PointDeductionUseRequest request) {
        return xingHePointService.pointDeductionUse(request);
    }

    @ApiOperation("抵现查询接口")
    @RequestMapping(value = "/GetPointDeduction", method = RequestMethod.POST)
    public BizResult<GetPointDeductionResponse> getPointDeduction(@RequestBody GetPointDeductionRequest request) {
        return xingHePointService.getPointDeduction(request);
    }

    @ApiOperation("退回接口")
    @PostMapping(value = "/PointDeductionReturn")
    public BizResult<PointDeductionReturnResponse> pointDeductionReturn(@RequestBody PointDeductionReturnRequest request) {
        return xingHePointService.pointDeductionReturn(request);
    }

    @ApiOperation("退回查询接口")
    @RequestMapping(value = "/GetPointDeductionReturn", method = RequestMethod.POST)
    public BizResult<GetPointDeductionReturnResponse> getPointDeductionReturn(@RequestBody GetPointDeductionReturnRequest request) {
        return xingHePointService.getPointDeductionReturn(request);
    }



}
