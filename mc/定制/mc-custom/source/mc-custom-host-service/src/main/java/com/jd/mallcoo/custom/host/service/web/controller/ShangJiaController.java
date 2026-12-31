package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.contract.dto.shangjia.*;
import com.jd.mallcoo.custom.core.service.custom.ShangJiaService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/ShangJia")
@Api(tags = "尚嘉服务接口")
public class ShangJiaController extends BaseContoller {

    @Autowired
    private ShangJiaService shangJiaService;

    @RequestMapping(value = "/GetParkDiscount", method = RequestMethod.POST)
    @ApiOperation("尚嘉车场可用优惠查询")
    public BizResult<ParkDiscountResponse> getParkDiscount(@RequestBody ParkDiscountRequest request) {

        return getResult(()->shangJiaService.getParkDiscount(request));
    }

    @RequestMapping(value = "/ParkPointDeduction", method = RequestMethod.POST)
    @ApiOperation("尚嘉车场积分抵扣")
    public BizResult<ParkPointDeductionResponse> parkPointDeduction(@RequestBody ParkPointDeductionRequest request) {

        return getResult(()->shangJiaService.parkPointDeduction(request));
    }

    @RequestMapping(value = "/GetUserInfoByCardNo", method = RequestMethod.POST)
    @ApiOperation("尚嘉车场查询用户信息")
    public BizResult<GetUserInfoByCardNoResponse> getUserInfoByCardNo(@RequestBody GetUserInfoByCardNoRequest request) {

        return getResult(()->shangJiaService.getUserInfoByCardNo(request));
    }

    @RequestMapping(value = "/MQ/GradeChange", method = RequestMethod.POST)
    @ApiOperation("尚嘉会员升降级通知")
    public BizResult<Boolean> gradeChange(@RequestBody MQGradeChangeModel request) {
        return getResult(()->shangJiaService.gradeChange(request));
    }

}
