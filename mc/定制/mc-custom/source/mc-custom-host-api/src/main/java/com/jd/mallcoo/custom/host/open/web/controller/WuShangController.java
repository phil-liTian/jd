package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.StatusRequest;
import com.jd.mallcoo.custom.contract.dto.wushang.*;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.custom.WuShangService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;

@RestController
@RequestMapping("/WuShang")
@Api(tags = "武商服务")
public class WuShangController extends BaseController {

    @Autowired
    private WuShangService wuShangService;

    @PostMapping("/getMemRebateList")
    @ApiOperation("会员权益")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<MemRebateListResponse> getMemRebateList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> wuShangService.getMemRebateList(x), request);
    }

    @PostMapping("/getMemBranchList")
    @ApiOperation("会员消费")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<MemBranchListResponse> getMemBranchList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> wuShangService.getMemBranchList(x), request);
    }

    @PostMapping("/getSaleInfo")
    @ApiOperation("消费明细")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<SaleInfoListResponse> getSaleInfo(@RequestBody SaleInfoRequest request) {
        return getResult(x -> wuShangService.getSaleInfo(x), request);
    }


    @PostMapping("/groupamt")
    @ApiOperation("集团消费")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> groupamt(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> wuShangService.groupamt(x), request);
    }


    @PostMapping("/getCardScheduleConfig")
    @ApiOperation("获取卡集升降级配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ScheduleConfigResponse> getCardScheduleConfig(@RequestBody IdRequest request) {
        return getResult(x -> wuShangService.getCardScheduleConfig(x), request);
    }

    @PostMapping("/changeWSBonusChange")
    public BizResult<Boolean> changeWSBonusChange(@RequestBody StatusRequest request) {
        return getResult(x -> wuShangService.changeWSBonusChange(x), request);
    }

    @PostMapping("/CouponChange_angjie")
    public BizResult<CouponChangeResponse> CouponChange_angjie(@RequestBody CouponChangeRequest request) {
        return getResult(x -> wuShangService.CouponChange_angjie(x), request);
    }

    @PostMapping("/AJQueryCar")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<AJQueryCarResponse> AJQueryCar(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> wuShangService.AJQueryCar(x), request);
    }

    @PostMapping("/AJUpdateCar")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<AJUpdateCarResponse> AJUpdateCar(@RequestBody AJUpdateCarRequest request) {
        return getResult(x -> wuShangService.AJUpdateCar(x), request);
    }

}
