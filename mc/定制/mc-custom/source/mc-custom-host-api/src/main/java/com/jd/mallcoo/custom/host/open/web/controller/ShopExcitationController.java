package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.*;
import com.jd.mallcoo.custom.core.service.custom.ShopExcitationService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@Api(tags = "商户激励系统")
@RequestMapping("ShopExcitation")
public class ShopExcitationController extends BaseControllerV2 {


    @Autowired
    private ShopExcitationService shopExcitationService;


    @RequestMapping(value = "/login", method = RequestMethod.POST)
    @ApiOperation("微信登录")
    public BizResult<GetWeCharCodeResponse> login(@RequestBody GetWeCharCodeRequest request) {
        return getResult(x -> shopExcitationService.getWeCharCode(x), request);
    }


    @RequestMapping(value = "/dropDownMall", method = RequestMethod.POST)
    @ApiOperation("商场选择下拉")
    public BizResult<List<DropDownMallResponse>> dropDownMall(@RequestBody ShopExcitationBase request) {
        return getResult(x -> shopExcitationService.dropDownMall(), request);
    }
    @RequestMapping(value = "/updateUserData", method = RequestMethod.POST)
    @ApiOperation("保存用户信息")
    public BizResult<Boolean> updateUserData(@RequestBody UpdateUserDataRequest request) {
        return getResult(x -> shopExcitationService.updateUserData(x), request);
    }

    @RequestMapping(value = "/userIsValid", method = RequestMethod.POST)
    @ApiOperation("是否是有效用户")
    public BizResult<Boolean> userIsValid(@RequestBody ShopExcitationBase request) {
        return getResult(x -> shopExcitationService.userIsValid(x), request);
    }

    @RequestMapping(value = "/saveUserPhone", method = RequestMethod.POST)
    @ApiOperation("获取用户手机号")
    public BizResult<Boolean> saveUserPhone(@RequestBody SaveUserMobile request) {
        return getResult(x -> shopExcitationService.saveUserPhone(x), request);
    }

    @RequestMapping(value = "/taskList", method = RequestMethod.POST)
    @ApiOperation("任务列表")
    public BizResult<Pager<TaskListResponse>> taskList(@RequestBody TaskListRequest request) {
        return getResult(x -> shopExcitationService.taskList(x), request);
    }

    @RequestMapping(value = "/taskDetail", method = RequestMethod.POST)
    @ApiOperation("任务详情")
    public BizResult<TaskDetailResponse> taskDetail(@RequestBody ShopexcitationIdRequest request) {
        return getResult(x -> shopExcitationService.taskDetail(x), request);
    }

    @RequestMapping(value = "/revenueList", method = RequestMethod.POST)
    @ApiOperation("收益列表")
    public BizResult<List<RevenueListResponse>> revenueList(@RequestBody RevenueListRequest request) {
        return getResult(x -> shopExcitationService.revenueList(x), request);
    }


    @RequestMapping(value = "/settledList", method = RequestMethod.POST)
    @ApiOperation("已结算收益")
    public BizResult<Pager<SettledListResponse>> settledList(@RequestBody RevenueListRequest request) {
        return getResult(x -> shopExcitationService.settledList(x), request);
    }

    @RequestMapping(value = "/getSettlEdexplain", method = RequestMethod.POST)
    @ApiOperation("提现说明")
    public BizResult<String> getSettlEdexplain(@RequestBody ShopExcitationBase request) {
        return getResult(x -> shopExcitationService.getSettlEdexplain(x), request);
    }

    @RequestMapping(value = "/settledDetail", method = RequestMethod.POST)
    @ApiOperation("已结算收益明细")
    public BizResult<List<RevenueListResponse>> settledDetail(@RequestBody SettledDetailRequest request) {
        return getResult(x -> shopExcitationService.settledDetail(x), request);
    }

    @RequestMapping(value = "/revenueTotal", method = RequestMethod.POST)
    @ApiOperation("待审核金币、已结算金币")
    public BizResult<RevenueTotalResponse> revenueTotal(@RequestBody ShopExcitationBase request) {
        return getResult(x -> shopExcitationService.revenueTotal(x), request);
    }

    @RequestMapping(value = "/settlementMonth", method = RequestMethod.POST)
    @ApiOperation("结算月份")
    public BizResult<List<SettlementMonthResponse>> settlementMonth(@RequestBody ShopExcitationBase request) {
        return getResult(x -> shopExcitationService.settlementMonth(x), request);
    }


    @RequestMapping(value = "/getUserInfo", method = RequestMethod.POST)
    @ApiOperation("用户信息")
    public BizResult<GetUserInfoResponse> getUserInfo(@RequestBody ShopExcitationBase request) {
        return getResult(x -> shopExcitationService.getUserInfo(x), request);
    }

    @RequestMapping(value = "/logOut", method = RequestMethod.POST)
    @ApiOperation("退出登录")
    public BizResult<Boolean> logOut(@RequestBody ShopExcitationBase request) {
        return getResult(x -> shopExcitationService.logOut(x), request);
    }


    @RequestMapping(value = "/changeShowData", method = RequestMethod.POST)
    @ApiOperation("update")
    public BizResult<Boolean> changeShowData(@RequestBody ChangeShowDataRequest request) {
        return getResult(x -> shopExcitationService.changeShowData(x), request);
    }




}
