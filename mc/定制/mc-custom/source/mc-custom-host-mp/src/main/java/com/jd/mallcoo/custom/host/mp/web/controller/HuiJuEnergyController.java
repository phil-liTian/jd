package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.*;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.*;
import com.jd.mallcoo.custom.mpcore.service.custom.HuiJuEnergyService;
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
import java.util.Map;

@RestController
@RequestMapping("/HJEnergy")
@Api(tags = "荟聚绿能MP相关定制接口")
public class HuiJuEnergyController extends BaseController{

    @Autowired
    private HuiJuEnergyService huiJuService;


    //region 分类相关
    @ApiOperation("查询任务分类")
    @RequestMapping(value = "/GetTaskClassification", method = RequestMethod.POST)
    public BizResult<Map<Integer, String>> GetTaskClassification(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> huiJuService.getTaskClassification(x), request);
    }

    @ApiOperation("查询任务形式")
    @RequestMapping(value = "/GetTaskType", method = RequestMethod.POST)
    public BizResult<Map<Integer, String>> GetTaskType(@RequestBody @Valid GetTaskTypeRequest request){
        return getResult(x -> huiJuService.getTaskType(x), request);
    }

    //endregion

    //region 基础配置
    @ApiOperation("查询基础配置")
    @RequestMapping(value = "/GetGreenEnergyConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG)
    public BizResult<GetGreenEnergyConfigResponse> GetGreenEnergyConfig(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> huiJuService.getGreenEnergyConfig(x), request);
    }

    @ApiOperation("更新推广配置")
    @RequestMapping(value = "/UpdateExtendConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG_EDIT)
    public BizResult<Boolean> UpdateExtendConfig(@RequestBody @Valid UpdateExtendConfigRequest request){
        return getResult(x -> huiJuService.updateExtendConfig(x), request);
    }

    @ApiOperation("更新皮肤配置")
    @RequestMapping(value = "/UpdateSkinConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG_EDIT)
    public BizResult<Boolean> UpdateSkinConfig(@RequestBody @Valid UpdateSkinTypeRequest request){
        return getResult(x -> huiJuService.updateSkinConfig(x), request);
    }

    @ApiOperation("查询绿能清零规则")
    @RequestMapping(value = "/GetClearRule", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG)
    public BizResult<GetClearRuleResponse> GetClearRule(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> huiJuService.getClearRule(x), request);
    }

    @ApiOperation("保存绿能清零规则")
    @RequestMapping(value = "/SaveClearRule", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG_EDIT)
    public BizResult<Boolean> SaveClearRule(@RequestBody @Valid UpdateClearRuleRequest request){
        return getResult(x -> huiJuService.saveClearRule(x), request);
    }

    @ApiOperation("更新分享配置")
    @RequestMapping(value = "/UpdateShareConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG_EDIT)
    public BizResult<Boolean> UpdateShareConfig(@RequestBody @Valid UpdateShareConfigRequest request){
        return getResult(x -> huiJuService.updateShareConfig(x), request);
    }

    @ApiOperation("更新活动攻略")
    @RequestMapping(value = "/UpdateActivityGuide", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG_EDIT)
    public BizResult<Boolean> UpdateActivityGuide(@RequestBody @Valid UpdateActivityGuideRequest request){
        return getResult(x -> huiJuService.updateActivityGuide(x), request);
    }


    @ApiOperation("更新基础规则")
    @RequestMapping(value = "/UpdateBaseConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG_EDIT)
    public BizResult<Boolean> UpdateBaseConfig(@RequestBody @Valid UpdateBaseConfigRequest request){
        return getResult(x -> huiJuService.updateBaseConfig(x), request);
    }

    @ApiOperation("更新联盟商户")
    @RequestMapping(value = "/UpdateEnergyShop", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG_EDIT)
    public BizResult<Boolean> UpdateEnergyShop(@RequestBody @Valid UpdateEnergyShopRequest request){
        return getResult(x -> huiJuService.updateEnergyShop(x), request);
    }

    @ApiOperation("更新GPS半径管理")
    @RequestMapping(value = "/UpdateGPSConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG_EDIT)
    public BizResult<Boolean> UpdateGPSConfig(@RequestBody @Valid UpdateGPSConfigRequest request){
        return getResult(x -> huiJuService.updateGPSConfig(x), request);
    }


    @ApiOperation("更新树苗配置")
    @RequestMapping(value = "/UpdateSaplingConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_BASE_CONFIG_EDIT)
    public BizResult<Boolean> UpdateSaplingConfig(@RequestBody @Valid UpdateSaplingRequest request){
        return getResult(x -> huiJuService.updateSaplingConfig(x), request);
    }

    //endregion

    //region 任务配置
    @ApiOperation("查询绿能任务列表")
    @RequestMapping(value = "/GetTaskList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_CONFIG_LIST)
    public BizResult<Pager<TaskConfigResponse>> GetTaskList(@RequestBody @Valid GetTaskListRequest request){
        return getResult(x -> huiJuService.getTaskList(x), request);
    }

    @ApiOperation("查询绿能任务")
    @RequestMapping(value = "/GetTaskDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_CONFIG_DETAIL)
    public BizResult<TaskConfigResponse> GetTaskDetail(@RequestBody @Valid IdRequest request){
        return getResult(x -> huiJuService.getTaskDetail(x), request);
    }


    @ApiOperation("更新扫码任务打卡点时间戳")
    @RequestMapping(value = "/UpdateTaskCheckInPoint", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_CONFIG_EDIT)
    public BizResult<Boolean> UpdateTaskCheckInPoint(@RequestBody @Valid IdRequest request){
        return getResult(x -> huiJuService.updateTaskCheckInPoint(x), request);
    }

    @ApiOperation("修改任务状态")
    @RequestMapping(value = "/ChangeTaskStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_CONFIG_CHANGE_STATUS)
    public BizResult<Boolean> ChangeTaskStatus(@RequestBody ChangeTaskStatusRequest request) {
        return getResult(x ->huiJuService.changeTaskStatus(x),request);
    }

    @ApiOperation("修改任务权重")
    @RequestMapping(value = "/ChangeTaskRank", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_CONFIG_EDIT)
    public BizResult<Boolean> ChangeTaskRank(@RequestBody ChangeTaskRankRequest request) {
        return getResult(x ->huiJuService.changeTaskRank(x),request);
    }


    @ApiOperation("保存/更新任务详情")
    @RequestMapping(value = "/UpdateTaskDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_CONFIG_EDIT)
    public BizResult<Boolean> UpdateTaskDetail(@RequestBody UpdateTaskDetailRequest request){
        return getResult(x -> huiJuService.updateTaskDetail(x), request);
    }

    //endregion

    //region 任务进度
    @ApiOperation("查询任务进度列表")
    @RequestMapping(value = "/GetTaskProgressList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_PROGRESS_LIST)
    public BizResult<Pager<TaskProgressResponse>> GetTaskProgressList(@RequestBody @Valid GetTaskProgressListRequest request){
        return getResult(x -> huiJuService.getTaskProgressList(x), request);
    }

    @ApiOperation("查询审核任务列表")
    @RequestMapping(value = "/GetTaskAuditList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_PROGRESS_LIST)
    public BizResult<Pager<TaskProgressResponse>> GetTaskAuditList(@RequestBody @Valid GetTaskAuditListRequest request){
        return getResult(x -> huiJuService.getTaskAuditList(x), request);
    }

    @ApiOperation("导出审核列表")
    @GetMapping("/ExportTaskAuditList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_PROGRESS_LIST_EXPORT)
    public ResponseEntity<byte[]> exportTaskAuditList(GetTaskAuditListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getTaskAuditList(request).getData();
        String fileName = "审核任务列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, TaskProgressResponse.class, fileName);
    }

    @ApiOperation("查询任务进度明细")
    @RequestMapping(value = "/GetTaskProgressDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_PROGRESS_LIST)
    public BizResult<TaskProgressDetailResponse> GetTaskProgressDetail(@RequestBody @Valid IdRequest request){
        return getResult(x -> huiJuService.getTaskProgressDetail(x), request);
    }

    @ApiOperation("审核任务")
    @RequestMapping(value = "/AuditTaskProgress", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_AUDIT_STATUS)
    public BizResult<Boolean> AuditTaskProgress(@RequestBody @Valid AuditTaskProgressRequest request){
        return getResult(x -> huiJuService.auditTaskProgress(x), request);
    }
    //endregion

    //region 兑换订单
    @ApiOperation("兑换订单列表")
    @RequestMapping(value = "/GetExchangeOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_EXCHANGE_LIST)
    public BizResult<Pager<ExchangeOrderResponse>> GetExchangeOrderList(@RequestBody @Valid GetExchangeOrderListRequest request){
        return getResult(x -> huiJuService.getExchangeOrderList(x), request);
    }

    @ApiOperation("导出兑换订单列表")
    @GetMapping("/ExportExchangeOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_EXCHANGE_LIST_EXPORT)
    public ResponseEntity<byte[]> exportExchangeOrderList(GetExchangeOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getExchangeOrderList(request).getData();
        String fileName = "兑换订单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, ExchangeOrderResponse.class, fileName);
    }

    //endregion

    //region 绿能明细
    @ApiOperation("绿能明细列表")
    @RequestMapping(value = "/GetEnergyList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_ENERGY_DETAIL_LIST)
    public BizResult<Pager<EnergyDetailResponse>> GetEnergyList(@RequestBody @Valid GetEnergyDetailListRequest request){
        return getResult(x -> huiJuService.getEnergyDetailList(x), request);
    }

    @ApiOperation("导出绿能明细列表")
    @GetMapping("/ExportEnergyList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_ENERGY_DETAIL_LIST_EXPORT)
    public ResponseEntity<byte[]> exportEnergyList(GetEnergyDetailListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getEnergyDetailList(request).getData();
        String fileName = "绿能明细列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, EnergyDetailResponse.class, fileName);
    }

    //endregion

    //region 碳明细
    @ApiOperation("碳明细列表")
    @RequestMapping(value = "/GetCarbonList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_CARBON_LIST)
    public BizResult<Pager<CarbonDetailResponse>> GetCarbonList(@RequestBody @Valid GetCarbonListRequest request){
        return getResult(x -> huiJuService.getCarbonList(x), request);
    }

    @ApiOperation("导出碳明细列表")
    @GetMapping("/ExportCarbonList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_CARBON_LIST_EXPORT)
    public ResponseEntity<byte[]> exportCarbonList(GetCarbonListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getCarbonList(request).getData();
        String fileName = "碳明细列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, CarbonDetailResponse.class, fileName);
    }

    @ApiOperation("发碳重试")
    @RequestMapping(value = "/CarbonRetry", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_CARBON_RETRY)
    public BizResult<Boolean> CarbonRetry(@RequestBody @Valid IdRequest request){
        return getResult(x -> huiJuService.carbonRetry(x), request);
    }

    //endregion

    //region 绿能账户
    @ApiOperation("绿能账户列表")
    @RequestMapping(value = "/GetUserEnergyList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_USER_ENERGY)
    public BizResult<Pager<UserEnergyResponse>> GetUserEnergyList(@RequestBody @Valid GetUserEnergyListRequest request){
        return getResult(x -> huiJuService.getUserEnergyList(x), request);
    }

    @ApiOperation("导出绿能账户列表")
    @GetMapping("/ExportUserEnergyList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_USER_ENERGY_EXPORT)
    public ResponseEntity<byte[]> exportUserEnergyList(GetUserEnergyListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getUserEnergyList(request).getData();
        String fileName = "绿能账户列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, UserEnergyResponse.class, fileName);
    }

    @ApiOperation("导出绿能账户列表")
    @PostMapping("/ExportUserEnergyListV2")
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_USER_ENERGY_EXPORT)
    public BizResult<String> exportUserEnergyListV2(@RequestBody GetUserEnergyListRequest request) {
        return huiJuService.exportUserEnergyListV2(request);
    }



    @ApiOperation("管理员手动调整绿能")
    @RequestMapping(value = "/ModifyEnergyByID", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ENERGY_TASK_USER_ENERGY_MODIFY)
    public BizResult<Boolean> ModifyEnergyByID(@RequestBody @Valid ModifyEnergyByIDRequest request){
        return getResult(x -> huiJuService.modifyEnergyByID(x), request);
    }

    //endregion
}
