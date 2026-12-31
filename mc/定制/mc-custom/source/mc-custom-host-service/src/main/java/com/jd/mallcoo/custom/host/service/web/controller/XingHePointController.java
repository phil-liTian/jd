package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.request.xinghePoint.PointDeductionCheckRequest;
import com.jd.mallcoo.custom.contract.request.xinghePoint.PointDeductionReturnRequest;
import com.jd.mallcoo.custom.contract.request.xinghePoint.PointDeductionUseRequest;
import com.jd.mallcoo.custom.contract.response.xinghePoint.PointDeductionCheckResponse;
import com.jd.mallcoo.custom.contract.response.xinghePoint.PointDeductionReturnResponse;
import com.jd.mallcoo.custom.contract.response.xinghePoint.PointDeductionUseResponse;
import com.jd.mallcoo.custom.core.service.custom.XingHePointService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/XingHe/OpenAPI")
@Api(tags = "星河积分抵现OpenAPI接口")
public class XingHePointController extends BaseContoller{
    @Autowired
    private XingHePointService xingHePointService;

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

    @ApiOperation("退回接口")
    @PostMapping(value = "/PointDeductionReturn")
    public BizResult<PointDeductionReturnResponse> pointDeductionReturn(@RequestBody PointDeductionReturnRequest request) {
        return xingHePointService.pointDeductionReturn(request);
    }

    //region 定时任务
    @PostMapping(value = "/MonthDeductionRecordJob")
    @ApiOperation("月抵扣记录定时任务")
    public BizResult<Boolean> MonthDeductionRecordJob() {
        xingHePointService.monthDeductionRecordJob();
        return new BizResult(true);
    }
    //endregion

}
