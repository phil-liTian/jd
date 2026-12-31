package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.request.energy.ExportPreClearEnergyRequest;
import com.jd.mallcoo.custom.mp.contract.request.energy.ReCalculatePreClearEnergyRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.*;
import com.jd.mallcoo.custom.mpcore.service.custom.HuiJuEnergyDataService;
import com.jd.mallcoo.custom.mpcore.service.custom.PreClearEnergyService;
import com.jd.mallcoo.custom.mp.contract.request.energy.PreClearEnergyRequest;
import com.jd.mallcoo.custom.mp.contract.response.energy.PreClearEnergyResponse;
import com.jd.mallcoo.custom.mp.contract.response.energy.PreClearEnergyProgressResponse;
import com.jd.mallcoo.custom.mp.contract.response.energy.PreClearEnergyExportResponse;
import com.jd.mallcoo.custom.mp.contract.response.energy.ReCalculatePreClearEnergyResponse;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data.EXTHJCertificateRecord;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;

@RestController
@RequestMapping("/HJEnergyData")
@Api(tags = "荟聚绿能数据接口")
public class HuiJuEnergyDataController extends BaseController{

    @Autowired
    private HuiJuEnergyDataService huiJuService;

    @Autowired
    private PreClearEnergyService preClearEnergyService;

    //region 导入Excel表
    @RequestMapping(value = "/ImportUpdateData", method = RequestMethod.POST)
    @ApiOperation("导入绿能数据文件")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<Boolean> ImportUpdateData(@RequestBody ImportEnergyDataReq request){
        return huiJuService.importUpdateData(request);
    }
    //endregion

    //region 处理数据
    @RequestMapping(value = "/UpdateData", method = RequestMethod.POST)
    @ApiOperation("导入一期绿能数据")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<Boolean> UpdateData(@RequestBody ImportEnergyDataReq request){
        return huiJuService.updateData(request);
    }
    //endregion

    //region 检查数据
    @RequestMapping(value = "/TestCheckData", method = RequestMethod.POST)
    @ApiOperation("检查绿能证书数据")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<EXTHJCertificateRecord> testCheckData(@RequestBody ImportEnergyDataReq request){
        return huiJuService.checkData(request);
    }
    //endregion

    //region 处理 车牌绑定数据
    @RequestMapping(value = "/UpdateCarData", method = RequestMethod.POST)
    @ApiOperation("处理历史车牌绑定数据")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<Boolean> UpdateCarData(@RequestBody BaseMallIDRequest request){
        return huiJuService.updateCarData(request);
    }
    //endregion 处理车牌绑定数据

    //region 处理 步行碳明细 数据
    @RequestMapping(value = "/UpdateWalkingCarbon", method = RequestMethod.POST)
    @ApiOperation("处理 步行碳明细 数据")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<Boolean> UpdateWalkingCarbon(@RequestBody BaseMallIDRequest request){
        return huiJuService.updateWalkingCarbon(request);
    }
    //endregion 处理 步行碳明细 数据


    //region 处理 审核异常 数据
    @RequestMapping(value = "/UpdateAuditStatusData", method = RequestMethod.POST)
    @ApiOperation("处理 审核异常 数据")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<Boolean> UpdateAuditStatusData(@RequestBody BaseMallIDRequest request){
        return huiJuService.updateAuditStatusData(request);
    }
    //endregion 处理 步行碳明细 数据

    //region 处理 用户账户 合并重复用户能量值
    @RequestMapping(value = "/UpdateUserEnergyData", method = RequestMethod.POST)
    @ApiOperation("处理 用户账户 数据")
    public BizResult<Boolean> UpdateUserEnergyData(@RequestBody IdRequest request){
        return huiJuService.updateUserEnergyData(request);
    }
    //endregion

    //region 绿能预清零
    @RequestMapping(value = "/StartPreClearTask", method = RequestMethod.POST)
    @ApiOperation("启动绿能预清零任务")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<PreClearEnergyResponse> startPreClearTask(@RequestBody PreClearEnergyRequest request) {
        return preClearEnergyService.startPreClearTask(request);
    }

    @RequestMapping(value = "/GetTaskProgress", method = RequestMethod.GET)
    @ApiOperation("查询预清零任务进度")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<PreClearEnergyProgressResponse> getTaskProgress(@RequestParam String taskId) {
        return preClearEnergyService.getTaskProgress(taskId);
    }

    @ApiOperation("导出预清零数据")
    @PostMapping("/ExportPreClearData")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<String> exportPreClearData(@RequestBody ExportPreClearEnergyRequest request) {
        return preClearEnergyService.exportPreClearData(request);
    }

    @RequestMapping(value = "/StopTask", method = RequestMethod.GET)
    @ApiOperation("停止预清零任务")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<Boolean> stopTask(@RequestParam String taskId) {
        return preClearEnergyService.stopTask(taskId);
    }
    //endregion

    //region 绿能重新计算预清零
    @RequestMapping(value = "/ReCalculatePreClearEnergy", method = RequestMethod.POST)
    @ApiOperation("重新【计算】预清零绿能值")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<ReCalculatePreClearEnergyResponse> reCalculatePreClearEnergy(@RequestBody ReCalculatePreClearEnergyRequest request) {
        request.setResetEnergy(false);
        return preClearEnergyService.reCalculatePreClearEnergy(request);
    }

    @RequestMapping(value = "/ReCalculateAndClearEnergy", method = RequestMethod.POST)
    @ApiOperation("重新【计算】加【清零】绿能值")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_REST_DATA)
    public BizResult<ReCalculatePreClearEnergyResponse> reCalculateAndClearEnergy(@RequestBody ReCalculatePreClearEnergyRequest request) {
        request.setResetEnergy(true);
        return preClearEnergyService.reCalculatePreClearEnergy(request);
    }

    @RequestMapping(value = "/GetReCalculateTaskProgress", method = RequestMethod.GET)
    @ApiOperation("查询重新计算预清零任务进度")
    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<PreClearEnergyProgressResponse> getReCalculateTaskProgress(@RequestParam String taskId) {
        return preClearEnergyService.getTaskProgress(taskId);
    }
    //endregion

    //region 更新TaskClassification为101的数据，将CreateTime的值赋值给CollectTime
    @RequestMapping(value = "/UpdateCollectTimeForTask101", method = RequestMethod.POST)
    @ApiOperation("更新TaskClassification为101的数据，将CreateTime的值赋值给CollectTime")
//    @CheckPermission(PermissionList.HJ_ENERGY_UPDATE_DATA)
    public BizResult<Boolean> updateCollectTimeForTask101(@RequestBody BaseMallIDRequest request){
        return huiJuService.updateCollectTimeForTask101(request);
    }
    //endregion

}
