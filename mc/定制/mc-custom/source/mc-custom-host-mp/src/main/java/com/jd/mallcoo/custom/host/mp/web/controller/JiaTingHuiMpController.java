package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.request.jiatinghui.*;
import com.jd.mallcoo.custom.mp.contract.response.jiatinghui.*;


import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRuleDto;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.point.IntegralDeductionGroupRuleDto;

import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.RollbackIntegralByAdminRequest;
import com.jd.mallcoo.custom.mp.contract.request.xinghePoint.SaveIntegralDeductionGroupRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xinghePoint.SaveIntegralDeductionMallRuleRequest;
import com.jd.mallcoo.custom.mp.contract.response.xhj.UpdateIntegralDeductionRuleResponse;
import com.jd.mallcoo.custom.mp.contract.response.xinghePoint.PointDeductionMallRuleDetail;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.service.custom.JiaTingHuiMpService;
import com.jd.mallcoo.custom.mpcore.service.custom.XingHePointService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@RestController
@RequestMapping("/JiaTingHui/Coupon")
@Api(tags = "嘉亭荟停车券后台接口")
public class JiaTingHuiMpController extends BaseController {
    @Autowired
    private MallClient mallServiceClient;
    @Autowired
    private JiaTingHuiMpService jthService;

    //region MP 接口

    @ApiOperation("获取券映射配置列表")
    @PostMapping(value = "/GetCouponMappingList")
    @CheckPermission(PermissionList.JTH_CouponMappingInfo)
    public BizResult<Pager<GetCouponMappingInfoResponse>> getCouponMappingList(@RequestBody GetCouponMappingInfoRequest request) {
        return getResult(x -> jthService.getCouponMappingList(x), request);
    }

    @ApiOperation("获取券映射配置")
    @PostMapping(value = "/GetCouponMappingInfo")
    @CheckPermission(PermissionList.JTH_CouponMappingInfo)
    public BizResult<GetCouponMappingInfoResponse> getCouponMappingInfo(@RequestBody BaseIdRequest request) {
        return getResult(x -> jthService.getCouponMappingInfo(x), request);
    }

    @PostMapping(value = "/UpdateCouponMappingStatus")
    @ApiOperation("修改券映射状态")
    @CheckPermission(PermissionList.JTH_CouponMappingInfoEdit)
    public BizResult<Boolean> updateCouponMappingStatus(@RequestBody StatusRequest request) {
        return getResult(x -> jthService.updateCouponMappingStatus(x), request);
    }

    @PostMapping(value = "/SaveCouponMappingInfo")
    @ApiOperation("新增，编辑券映射信息")
    @CheckPermission(PermissionList.JTH_CouponMappingInfoEdit)
    public BizResult<Boolean> saveCouponMappingInfo(@RequestBody SaveCouponMappingInfoRequest request) {
        return getResult(x -> jthService.saveCouponMappingInfo(x), request);
    }

    @PostMapping(value = "/GetCouponMappingLogs")
    @ApiOperation("查询券配置操作日志")
    @CheckPermission(PermissionList.JTH_CouponMappingInfo)
    public BizResult<List<OperateLogDto>> getCouponMappingLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> jthService.getCouponMappingLogs(x), request);
    }


    @ApiOperation("获取券记录列表")
    @PostMapping(value = "/GetCouponRecordList")
    @CheckPermission(PermissionList.JTH_CouponRecord)
    public BizResult<Pager<GetCouponRecordResponse>> getCouponRecordList(@RequestBody GetCouponRecordRequest request) {
        return getResult(x -> jthService.getCouponRecordList(x), request);
    }


    @PostMapping(value = "/GetCouponRecordLogs")
    @ApiOperation("查询券记录操作日志")
    @CheckPermission(PermissionList.JTH_CouponRecord)
    public BizResult<List<OperateLogDto>> getCouponRecordLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> jthService.getCouponRecordLogs(x), request);
    }


    @ApiOperation("券记录导出")
    @CheckPermission(PermissionList.JTH_CouponRecordExport)
    @RequestMapping(value = "/downloadRecord", method = RequestMethod.GET)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadRecord(
            GetCouponRecordRequest request) throws Exception {

        request.setPageIndex(0);
        var data = jthService.getCouponRecordList(request).getData();
        String fileName = "券记录列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, GetCouponRecordResponse.class, fileName);
    }

    //endregion  MP 接口


}
