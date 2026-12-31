package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.zhonghai.GetMemberCodeResponse;
import com.jd.mallcoo.custom.contract.request.tgl.GetShopListByIDsRequest;
import com.jd.mallcoo.custom.contract.request.tgl.GetTagsInfoByTGLRequest;
import com.jd.mallcoo.custom.contract.request.tgl.OpenDoorByIDRequest;
import com.jd.mallcoo.custom.contract.request.tgl.vic.*;
import com.jd.mallcoo.custom.contract.response.tgl.DoorConfigByIDRes;
import com.jd.mallcoo.custom.contract.response.tgl.vic.*;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopListByIDsResponse;
import com.jd.mallcoo.custom.core.service.custom.TGLService;
import com.jd.mallcoo.custom.core.service.custom.VicReservationService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/13, 0007 16:03
 */
@RestController
@Api(tags = "太古里")
@RequestMapping("TaikooLi")
public class TGLController extends BaseController {

    @Autowired
    private TGLService tglService;

    @Autowired
    private VicReservationService vicReservationService;

    @RequestMapping(value = "/GetShopListByIDs", method = RequestMethod.POST)
    @ApiOperation("获取商户信息")
    public BizResult<List<GetShopListByIDsResponse.GetShopListByIDs>> getShopListByIDs(
            @RequestBody GetShopListByIDsRequest request) {
        return tglService.getShopListByIDs(request);
    }

    @RequestMapping(value = "/GetTagsInfoByTGL", method = RequestMethod.POST)
    @ApiOperation("获取商户信息")
    public BizResult<List<String>> GetTagsInfoByTGL(
            @RequestBody GetTagsInfoByTGLRequest request) {
        return getResult(x->tglService.GetTagsInfoByTGL(x),request);
    }



    @RequestMapping(value = "/DoorConfigByID", method = RequestMethod.POST)
    @ApiOperation("门配置")
    public BizResult<DoorConfigByIDRes> DoorConfigByID(
            @RequestBody OpenDoorByIDRequest request) {
        return getResult(x->tglService.DoorConfigByID(x),request);
    }




    @RequestMapping(value = "/OpenDoorByID", method = RequestMethod.POST)
    @ApiOperation("开门")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> OpenDoorByID(
            @RequestBody OpenDoorByIDRequest request) {
        return getResult(x->tglService.OpenDoorByID(x),request);
    }

    // ==================== VIC预约业务员接口 ====================

    /**
     * 查询预约配置
     * @param request
     * @return
     */
    @RequestMapping(value = "/vic/GetReservationConfig", method = RequestMethod.POST)
    @ApiOperation("查询预约配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetVicReservationConfigResponse> getVicReservationConfig(
            @RequestBody BaseMallIDRequest request) {
        return vicReservationService.getVicReservationConfig(request);
    }

    /**
     * 查询预约信息
     * @param request
     * @return
     */
    @RequestMapping(value = "/vic/GetReservationInfo", method = RequestMethod.POST)
    @ApiOperation("查询预约信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetVicReservationInfoResponse> getVicReservationInfo(
            @RequestBody GetVicReservationInfoRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return vicReservationService.getVicReservationInfo(request);
    }

    /**
     * 查询预约场次
     * @param request
     * @return
     */
    @RequestMapping(value = "/vic/GetAvailableSessions", method = RequestMethod.POST)
    @ApiOperation("查询预约场次")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<AvailableSessionModel>> GetAvailableSessions(
            @RequestBody CheckAvailableReservationRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return vicReservationService.getAvailableSessions(request);
    }

    /**
     * 查询下午茶
     * @param request
     * @return
     */
    @RequestMapping(value = "/vic/GetAfternoonTea", method = RequestMethod.POST)
    @ApiOperation("查询下午茶")
    public BizResult<List<GetVicReservationInfoResponse.AfternoonTeaPackageInfoDto>> getAfternoonTea(
            @RequestBody GetAfternoonTeaRequest request) {
        return vicReservationService.getAfternoonTea(request);
    }

    /**
     * 查询用户的免费预约次数
     * @param request
     * @return
     */
    @RequestMapping(value = "/vic/GetUserFreeReservationCount", method = RequestMethod.POST)
    @ApiOperation("查询用户的免费预约次数")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetUserFreeReservationCountResponse> getUserFreeReservationCount(
            @RequestBody GetUserFreeReservationCountRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return vicReservationService.getUserFreeReservationCount(request);
    }

    /**
     * Vic预约
     * @param request
     * @return
     */
    @PostMapping("/VIC/Reservation")
    @ApiOperation("Vic预约")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Long> vicReservation(@RequestBody VicReservationRequest request) {
        request.setReservationType(1);
        request.setUserId(LoginUtil.getUserId());
        return getResult(x -> vicReservationService.vicReservation(x), request);
    }

    /**
     * Vic取消预约
     * @param request
     * @return
     */
    @PostMapping("/VIC/CancelReservation")
    @ApiOperation("Vic预约取消")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> cancelVicReservation(@RequestBody VicCancelReservationRequest request) {
        request.setCancelType(1);
        request.setUserId(LoginUtil.getUserId());
        return getResult(x -> vicReservationService.cancelVicReservation(x), request);
    }

    /**
     * 预约详情
     * @param request
     * @return
     */
    @RequestMapping(value = "/vic/GetReservationDetail", method = RequestMethod.POST)
    @ApiOperation("预约详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetReservationDetailModel> getReservationDetail(
            @RequestBody GetReservationDetailRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return vicReservationService.getReservationDetail(request);
    }


    /**
     * 预约列表
     * @param request
     * @return
     */
    @RequestMapping(value = "/vic/GetReservationRecord", method = RequestMethod.POST)
    @ApiOperation("预约列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<GetReservationDetailModel>> getReservationRecord(
            @RequestBody GetReservationRecordRequest request) {
        return vicReservationService.getReservationRecord(request);
    }

    /**
     * 查询VIC会员动态码
     * @param request
     * @return
     */
    @RequestMapping(value = "/vic/GetMemberCode", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetMemberCodeResponse> GetMemberCode(@RequestBody BaseUserIdRequest request)
    {
        return getResult(x->vicReservationService.GetMemberCode(x),request);
    }
}
