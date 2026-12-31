package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.point.*;
import com.jd.mallcoo.custom.mp.contract.request.xinghePoint.*;
import com.jd.mallcoo.custom.mp.contract.response.xinghePoint.*;

import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRuleDto;
import com.jd.mallcoo.custom.mp.contract.request.xhj.*;
import com.jd.mallcoo.custom.mp.contract.response.xhj.UpdateIntegralDeductionRuleResponse;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.service.custom.XingHePointService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@RestController
@RequestMapping("/XingHe/Point")
@Api(tags = "星河集团积分抵现后台接口")
public class XingHePointController extends BaseController {
    @Autowired
    private MallClient mallServiceClient;
    @Autowired
    private XingHePointService xhjService;

    //region 星河 - 集团 -积分抵现 MP 接口

    @ApiOperation("获取集团积分抵现配置")
    @PostMapping(value = "/GetIntegralDeductionGroupRule")
    @CheckPermission(PermissionList.XH_PointDeductionGroupConfig)
    public BizResult<IntegralDeductionGroupRuleDto> getIntegralDeductionGroupRule(@RequestBody BaseGroupIDRequest request) {
        return getResult(x -> xhjService.getIntegralDeductionGroupRule(x), request);
    }

    @PostMapping(value = "/UpdateIntegralDeductionGroupRule")
    @ApiOperation("新增，编辑集团积分抵现规则")
    @CheckPermission(PermissionList.XH_PointDeductionGroupConfig_Edit)
    public BizResult<Boolean> updateIntegralDeductionGroupRule(@RequestBody SaveIntegralDeductionGroupRuleRequest request) {
        return getResult(x -> xhjService.updateIntegralDeductionGroupRule(x), request);
    }

    //endregion

    //region 星河 - 项目 - 积分抵现 MP 接口

    @ApiOperation("获取积分抵现活动列表")
    @PostMapping(value = "/GetIntegralDeductionMallRuleList")
    @CheckPermission(PermissionList.XH_PointDeductionRuleConfig)
    public BizResult<Pager<IntegralDeductionRuleDto>> getIntegralDeductionRuleList(@RequestBody IntegralDeductionRuleRequest request) {
        return getResult(x -> xhjService.getIntegralDeductionRuleList(x), request);
    }

    @ApiOperation("获取积分抵现活动详情")
    @PostMapping(value = "/GetIntegralDeductionMallRuleDetail")
    @CheckPermission(PermissionList.XH_PointDeductionRuleConfig)
    public BizResult<PointDeductionMallRuleDetail> getIntegralDeductionMallRuleDetail(@RequestBody BaseIdRequest request) {
        return getResult(x -> xhjService.getIntegralDeductionMallRuleDetail(x), request);
    }

    @PostMapping(value = "/UpdateIntegralDeductionMallRuleStatus")
    @ApiOperation("修改活动状态")
    @CheckPermission(PermissionList.XH_PointDeductionRuleConfig_Edit)
    public BizResult<UpdateIntegralDeductionRuleResponse> updateIntegralDeductionMallRuleStatus(@RequestBody UpdateStatusRequest request) {
        return getResult(x -> xhjService.updateIntegralDeductionMallRuleStatus(x), request);
    }

    @PostMapping(value = "/UpdateIntegralDeductionMallRule")
    @ApiOperation("新增，编辑积分抵现规则")
    @CheckPermission(PermissionList.XH_PointDeductionRuleConfig_Edit)
    public BizResult<UpdateIntegralDeductionRuleResponse> updateIntegralDeductionMallRule(@RequestBody @Valid SaveIntegralDeductionMallRuleRequest request) {
        return getResult(x -> xhjService.updateIntegralDeductionMallRule(x), request);
    }


    @ApiOperation("获取积分抵现记录列表(项目/集团)")
    @PostMapping(value = "/GetIntegralDeductionRecordList")
    @CheckPermission(PermissionList.XH_PointDeductionRecord)
    public BizResult<Pager<PointDeductionRecordDto>> getIntegralDeductionRecordList(@RequestBody @Valid PointDeductionRecordRequest request) {
        return getResult(x -> xhjService.getIntegralDeductionRecordList(x), request);
    }

    @ApiOperation("获取月度积分抵现记录列表(项目/集团)")
    @PostMapping(value = "/GetMonthIntegralDeductionRecordList")
    @CheckPermission(PermissionList.XH_PointDeductionRecord)
    public BizResult<Pager<MonthIntegralDeductionRecordDto>> getMonthIntegralDeductionRecordList(@RequestBody @Valid MonthIntegralDeductionRecordRequest request) {
        return getResult(x -> xhjService.getMonthIntegralDeductionRecordList(x), request);
    }

    @PostMapping(value = "/UpdateMonthRecordRemark")
    @ApiOperation("月度抵扣记录添加备注")
    @CheckPermission(PermissionList.XH_PointDeductionRecord_Edit)
    public BizResult<Boolean> updateMonthRecordRemark(@RequestBody SaveMonthRecordRemarkRequest request) {
        return getResult(x -> xhjService.updateMonthRecordRemark(x), request);
    }

    @PostMapping(value = "/GetIntegralDeductionRecordLogs")
    @ApiOperation("查询抵扣记录操作日志")
    @CheckPermission(PermissionList.XH_PointDeductionRecord)
    public BizResult<List<OperateLogDto>> getIntegralDeductionRecordLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> xhjService.getIntegralDeductionRecordLogs(x), request);
    }

    @ApiOperation("管理员发起撤销操作回滚积分")
    @RequestMapping(value = "/RollbackIntegralByAdmin", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_PointDeductionRecord_Revoke)
    public BizResult<Boolean> rollbackIntegralByAdmin(@RequestBody RollbackIntegralByAdminRequest request){
        return getResult(x -> xhjService.rollbackIntegralByAdmin(x), request);
    }


    @ApiOperation("积分抵现记录导出")
    @CheckPermission(PermissionList.XH_PointDeductionRecord_Export)
    @RequestMapping(value = "/downloadOffRecord", method = RequestMethod.GET)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadOffRecord(
            PointDeductionRecordRequest request) throws Exception {

        request.setPageIndex(0);
        var data = xhjService.getIntegralDeductionRecordList(request).getData();
        String fileName = "积分抵现记录列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";

        if (request.getGroupID() != 0) {
             fileName = "集团积分抵现记录列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        }
        return easyExcelExport(data, PointDeductionRecordDto.class, fileName);
    }



    @ApiOperation("月度积分抵现记录导出")
    @CheckPermission(PermissionList.XH_PointDeductionRecord_Export)
    @RequestMapping(value = "/downloadMonthRecord", method = RequestMethod.GET)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadMonthRecord(
            MonthIntegralDeductionRecordRequest request) throws Exception {

        request.setPageIndex(0);
        var data = xhjService.getMonthIntegralDeductionRecordList(request).getData();
        String fileName = "月度积分抵现记录列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        if (request.getGroupID() != 0) {
            fileName = "集团月度积分抵现记录列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        }
        return easyExcelExport(data, MonthIntegralDeductionRecordDto.class, fileName);
    }


    //endregion  MP 接口

    //region 手动处理
    /**
     * 首次全量处理
     */
    @ApiOperation("首次生成月度报表")
    @RequestMapping(value = "/MonthRecordByAdmin", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_PointDeductionRecord_Revoke)
    public BizResult<Boolean> monthRecordByAdmin(@RequestBody BaseGroupIDRequest request){
        return getResult(x -> xhjService.monthRecordByAdmin(x), request);
    }

    @ApiOperation("设置历史数据 GroupID")
    @RequestMapping(value = "/UpdateGroupIDByMallID", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_PointDeductionRecord_Revoke)
    public BizResult<Boolean> updateGroupIDByMallID(@RequestBody BaseIdRequest request){
        return getResult(x -> xhjService.updateGroupIDByMallID(x), request);
    }


    /**
     * 按月处理
     */
    @ApiOperation("按月生成月度报表")
    @RequestMapping(value = "/MonthRecordByMonth", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_PointDeductionRecord_Revoke)
    public BizResult<Boolean> monthRecordByMonth(@RequestBody MonthRecordByMonthRequest request){
        return getResult(x -> xhjService.monthRecordByMonth(x), request);
    }


    //endregion


}
