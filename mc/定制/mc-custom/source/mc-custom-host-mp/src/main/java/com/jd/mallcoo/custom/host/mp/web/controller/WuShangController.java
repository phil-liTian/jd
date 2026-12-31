package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.base.StatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.wushang.*;
import com.jd.mallcoo.custom.mpcore.service.custom.WuShangService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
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
@RequestMapping("WuShang")
@Api(tags = "武商定制接口")
public class WuShangController extends BaseController {
    @Autowired
    private WuShangService wuShangService;


    @RequestMapping(value = "/misCouponRecordList", method = RequestMethod.POST)
    @ApiOperation("MIS券领取记录")
    @CheckPermission(PermissionList.WS_couponMapping)
    public BizResult<Pager<MisCouponRecordListResponse>> misCouponRecordList(@RequestBody MisCouponRecordListRequest request) {
        return getResult(x -> wuShangService.misCouponRecordList(x), request);
    }
    @RequestMapping(value = "/retryMisCoupon", method = RequestMethod.POST)
    @ApiOperation("重试")
    @CheckPermission(PermissionList.WS_couponMapping)
    public BizResult<Boolean> retryMisCoupon(@RequestBody IdRequest request) {
        return getResult(x -> wuShangService.retryMisCoupon(x), request);
    }



    @RequestMapping(value = "/couponMappingList", method = RequestMethod.POST)
    @ApiOperation("猫酷券映射MIS券列表")
    @CheckPermission(PermissionList.WS_couponMapping)
    public BizResult<Pager<CouponMappingListResponse>> couponMappingList(@RequestBody CouponMappingListRequest request) {
        return getResult(x -> wuShangService.couponMappingList(x), request);
    }

    @RequestMapping(value = "/saveCouponMapping", method = RequestMethod.POST)
    @ApiOperation("保存映射")
    @CheckPermission(PermissionList.WS_couponMapping)
    public BizResult<Boolean> saveCouponMapping(@RequestBody SaveCouponMappingRequest request) {
        return getResult(x -> wuShangService.saveCouponMapping(x), request);
    }

    @RequestMapping(value = "/delCouponMapping", method = RequestMethod.POST)
    @ApiOperation("删除映射")
    @CheckPermission(PermissionList.WS_couponMapping)
    public BizResult<Boolean> delCouponMapping(@RequestBody IdRequest request) {
        return getResult(x -> wuShangService.delCouponMapping(x), request);
    }

    @RequestMapping(value = "/getMisCouponCategory", method = RequestMethod.POST)
    @ApiOperation("获取MIS券列表")
    @CheckPermission(PermissionList.WS_couponMapping)
    public BizResult<List<MISCouponResponse.CouponResponse>> getMisCouponCategory(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> wuShangService.getMisCouponCategory(x), request);
    }

    @RequestMapping(value = "/getcardScheduleConfig", method = RequestMethod.POST)
    @ApiOperation("武商卡等级升降级配置")
    @CheckPermission(PermissionList.CardScheduleConfig)
    public BizResult<CardScheduleConfigResponse> getcardScheduleConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> wuShangService.getcardScheduleConfig(x), request);
    }

    @RequestMapping(value = "/savecardScheduleConfig", method = RequestMethod.POST)
    @ApiOperation("保存武商卡等级升降级配置")
    @CheckPermission(PermissionList.CardScheduleConfig)
    public BizResult<Boolean> savecardScheduleConfig(@RequestBody SaceCardScheduleConfigRequest request) {
        return getResult(x -> wuShangService.savecardScheduleConfig(x), request);
    }


    @RequestMapping(value = "/activityCodeList", method = RequestMethod.POST)
    @ApiOperation("武商活动编码列表")
    @CheckPermission(PermissionList.WS_ActivityCode)
    public BizResult<Pager<ActivityCodeListResponse>> activityCodeList(@RequestBody ActivityCodeListRequest request) {
        return getResult(x -> wuShangService.activityCodeList(x), request);
    }


    @RequestMapping(value = "/saveActivityCode", method = RequestMethod.POST)
    @ApiOperation("保存武商活动编码")
    @CheckPermission(PermissionList.WS_ActivityCode)
    public BizResult<Boolean> saveActivityCode(@RequestBody SaveActivityCodeRequest request) {
        return getResult(x -> wuShangService.saveActivityCode(x), request);
    }

    @RequestMapping(value = "/upActivityCodeStatus", method = RequestMethod.POST)
    @ApiOperation("更新武商活动编码状态")
    @CheckPermission(PermissionList.WS_ActivityCode)
    public BizResult<Boolean> upActivityCodeStatus(@RequestBody StatusRequest request) {
        return getResult(x -> wuShangService.upActivityCodeStatus(x), request);
    }

    @RequestMapping(value = "/delActivityCode", method = RequestMethod.POST)
    @ApiOperation("删除武商活动编码状态")
    @CheckPermission(PermissionList.WS_ActivityCode)
    public BizResult<Boolean> delActivityCode(@RequestBody IdRequest request) {
        return getResult(x -> wuShangService.delActivityCode(x), request);
    }
    @RequestMapping(value = "/getActinfo", method = RequestMethod.POST)
    @ApiOperation("获取CRM活动编码")
    @CheckPermission(PermissionList.WS_ActivityCode)
    public BizResult<ActinfoResponse> getActinfo(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> wuShangService.getActinfo(x), request);
    }

}
