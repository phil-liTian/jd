package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.yishidan.GetMemberUsageRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.yishidan.SaveParkingBenefitConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.yishidan.MemberBenefitUsageRes;
import com.jd.mallcoo.custom.mp.contract.response.yishidan.ParkingBenefitConfigDTO;
import com.jd.mallcoo.custom.mpcore.service.custom.TianJinYiShiDanService;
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

@RestController
@RequestMapping("/TianJinYiShiDan")
@Api(tags = "天津伊势丹-定制后台")
public class TianJinYiShiDanController extends BaseController{

    @Autowired
    private TianJinYiShiDanService yiShiDanService;

    @ApiOperation("查询定制车场权益基础配置")
    @RequestMapping(value = "/GetParkPromotionConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.TJYSD_Promotion_Config)
    public BizResult<ParkingBenefitConfigDTO> GetParkPromotionConfig(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> yiShiDanService.getParkPromotionConfig(x), request);
    }


    @ApiOperation("更新定制车场权益基础配置")
    @RequestMapping(value = "/UpdateParkPromotionConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.TJYSD_Promotion_Config_Edit)
    public BizResult<Boolean> UpdateParkPromotionConfig(@RequestBody @Valid SaveParkingBenefitConfigRequest request){
        return getResult(x -> yiShiDanService.updateParkPromotionConfig(x), request);
    }

    @RequestMapping(value = "/GetMemberUsageRecordList", method = RequestMethod.POST)
    @ApiOperation("停车权益使用记录列表")
    @CheckPermission(PermissionList.TJYSD_Promotion_Usage_Record)
    public BizResult<Pager<MemberBenefitUsageRes>> GetMemberUsageRecordList(@RequestBody GetMemberUsageRecordRequest request) {
        return yiShiDanService.getMemberUsageRecordList(request, false);
    }

    @ApiOperation("导出记录列表")
    @GetMapping("/ExportMemberUsageRecordList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.TJYSD_Promotion_Usage_Record_Export)
    public ResponseEntity<byte[]> ExportMemberUsageRecordList(GetMemberUsageRecordRequest request) throws Exception {
        request.setPageIndex(0);
        var data = yiShiDanService.getMemberUsageRecordList(request, true).getData();
        String fileName = "权益使用记录列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data.getData(), MemberBenefitUsageRes.class, fileName);
    }

    @ApiOperation("导出使用记录列表")
    @PostMapping("/ExportMemberUsageRecordListV2")
    @CheckPermission(PermissionList.TJYSD_Promotion_Usage_Record_Export)
    public BizResult<String> ExportMemberUsageRecordListV2(@RequestBody GetMemberUsageRecordRequest request) {
        return yiShiDanService.exportMemberUsageRecordList(request);
    }

}
