package com.jd.mallcoo.custom.host.open.web.controller;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.ifc.StafferCardDto;
import com.jd.mallcoo.custom.contract.request.ifc.ConfirmVenueRequest;
import com.jd.mallcoo.custom.contract.request.ifc.GetVenueOrderRequest;
import com.jd.mallcoo.custom.contract.response.ifc.VenueDetailModelResponse;
import com.jd.mallcoo.custom.contract.response.ifc.VenueModelResponse;
import com.jd.mallcoo.custom.contract.response.ifc.VenueOrderModelResponse;
import com.jd.mallcoo.custom.core.service.custom.IFCService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@Api(tags = "IFC-API接口")
@RequestMapping("/IFC")
public class IFCController  extends BaseController {
    @Autowired
    private IFCService ifcService;

    @ApiOperation("场馆列表")
    @RequestMapping(value = "/GetVenueList",method = RequestMethod.POST)
    public BizResult<Pager<VenueModelResponse>> getVenueList(@RequestBody BasePageRequest request){
        return getResult(x->ifcService.getVenueList(x),request);
    }

    @ApiOperation("场馆详情")
    @RequestMapping(value = "/GetVenueDetail", method = RequestMethod.POST)
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<VenueDetailModelResponse> getVenueDetail(@RequestBody IdRequest request)
    {
        return getResult(x->ifcService.getVenueDetail(x), request);
    }

    @ApiOperation("订单列表")
    @RequestMapping(value = "/GetVenueOrderList",method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<VenueOrderModelResponse>> getVenueOrderPage(@RequestBody GetVenueOrderRequest request){
        return getResult(x->ifcService.getVenueOrderPage(x),request);
    }

    @ApiOperation("预约场馆")
    @RequestMapping(value = "/ConfirmVenue", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> confirmVenue(@RequestBody ConfirmVenueRequest request)
    {
        return getResult(x->ifcService.confirmVenue(x), request);
    }


    @ApiOperation("取消预约")
    @RequestMapping(value = "/CancelVenue", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> cancelVenue(@RequestBody IdRequest request)
    {
        return getResult(x->ifcService.cancelVenue(x), request);
    }

    /**
     * 获取联名卡
     *
     * @return
     */
    @ApiOperation("获取联名卡")
    @RequestMapping(value = "/GetStafferCard", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<StafferCardDto> getStafferCard(@RequestBody BaseMallIDRequest request) {
        return ifcService.getStafferCard(request);
    }

    /**
     *员工认证
     * @return
     */
    @ApiOperation("认证")
    @RequestMapping(value = "/StafferAuth", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult stafferAuth(@RequestBody BaseMallIDRequest request){
        return ifcService.stafferAuth(request);
    }

    /**
     *员工认证
     * @return
     */
    @ApiOperation("认证刷新")
    @RequestMapping(value = "/StafferRefresh", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult stafferRefresh(@RequestBody BaseMallIDRequest request) throws JsonProcessingException {
        return ifcService.stafferRefresh(request);
    }
    /**
     * 员工刷新
     * @return
     */
    @ApiOperation("员工刷新")
    @RequestMapping(value = "/BatchStafferRefresh", method = RequestMethod.GET)
    public BizResult batchStafferRefresh() {
        return ifcService.batchStafferRefresh();
    }
}
