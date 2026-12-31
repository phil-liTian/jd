package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.request.yishidan.GetParkingBenefitRequest;
import com.jd.mallcoo.custom.contract.request.yishidan.UseByVCodesRequest;
import com.jd.mallcoo.custom.contract.response.yishidan.CouponInfoResponse;
import com.jd.mallcoo.custom.contract.response.yishidan.UseCouponResponse;
import com.jd.mallcoo.custom.core.service.custom.TJYiShiDanService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;


/**
 * 仁恒伊势丹
 */
@RestController
@RequestMapping("/TiJinYiShiDan/OpenAPI")
@Api(tags = "天津伊势丹停车权益OpenAPI接口")
public class TJYiShiDanController extends BaseContoller{
    @Autowired
    private TJYiShiDanService yiShiDanService;

    @ApiOperation("查询可用权益接口")
    @RequestMapping(value = "/GetParkingBenefit", method = RequestMethod.POST)
    public BizResult<CouponInfoResponse> getParkingBenefit(@RequestBody GetParkingBenefitRequest request) {
        return yiShiDanService.getParkingBenefit(request);
    }

    @ApiOperation("权益核销接口")
    @RequestMapping(value = "/UseByVCodes", method = RequestMethod.POST)
    public BizResult<List<UseCouponResponse>> useByVCodes(@RequestBody UseByVCodesRequest request) {
        return yiShiDanService.useByVCodes(request);

    }

}
