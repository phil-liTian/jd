package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shjl.BatchExamineTaskReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryBaseConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskConfigPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskInfoDetailPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskInfoToPeoplePageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskStatisticsPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryUserManagerReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryUserMangerPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.SaveTaskConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateAwardInfoReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateBaseConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateTaskConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateTaskInfoByIdReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateUserManagerReq;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryAwardInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryAwardToPeopleRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryBaseConfigRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskConfigPageRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoDetailRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoToPeopleRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskStatisticsRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryUserManagerRes;
import com.jd.mallcoo.custom.mpcore.service.custom.SHJLService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;



@RestController
@RequestMapping("/SHJLMp")
@Api(tags = "商户激励相关后台接口")
public class SHJLMpController extends BaseController{

    @Autowired
    private SHJLService shjlService;

    @RequestMapping(value = "/qryBaseConfig", method = RequestMethod.POST)
    @ApiOperation("商户激励任务基础配置查询")
    public BizResult<QryBaseConfigRes> qryBaseConfig(@RequestBody QryBaseConfigReq req){
        return shjlService.qryBaseConfig(req);
    }

    @RequestMapping(value = "/updateBaseConfig", method = RequestMethod.POST)
    @ApiOperation("商户激励任务基础配置新增、修改")
    @CheckPermission(PermissionList.SHJL_BASECONFIG_EDIT)
    public BizResult<Boolean> updateBaseConfig(@RequestBody UpdateBaseConfigReq req){
        return shjlService.updateBaseConfig(req);
    }

    @RequestMapping(value = "/saveTaskConfig", method = RequestMethod.POST)
    @ApiOperation("商户激励新增配置")
    @CheckPermission(PermissionList.SHJL_TASKCONFIG_ADD)
    public BizResult<Boolean> saveTaskConfig(@RequestBody SaveTaskConfigReq req){
        return shjlService.saveTaskConfig(req);
    }

    @RequestMapping(value = "/qryTaskConfigPage", method = RequestMethod.POST)
    @ApiOperation("商户激励任务配置列表")
    @CheckPermission(PermissionList.SHJL_TASKCONFIG_LIST)
    public BizResult<Pager<QryTaskConfigPageRes>> qryTaskConfigPage(@RequestBody QryTaskConfigPageReq req){
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        return shjlService.qryTaskConfigPage(req);
    }

    @RequestMapping(value = "/qryTaskConfigDetail", method = RequestMethod.POST)
    @ApiOperation("商户激励任务配置详情")
    public BizResult<QryTaskConfigPageRes> qryTaskConfigDetail(@RequestBody QryTaskConfigReq req){
        if (req.getId() == null) {
            throw new BizException(-1, "ID不能为空");
        }
        return shjlService.qryTaskConfigDetail(req);
    }

    @RequestMapping(value = "/updateTaskConfig", method = RequestMethod.POST)
    @ApiOperation("商户激励任务配置修改")
    public BizResult<Boolean> updateTaskConfig(@RequestBody UpdateTaskConfigReq req){
        return shjlService.updateTaskConfig(req);
    }

    @RequestMapping(value = "/qryUserManagerPage", method = RequestMethod.POST)
    @ApiOperation("商户激励账号管理列表")
    @CheckPermission(PermissionList.SHJL_USERMANAGER_LIST)
    public BizResult<Pager<QryUserManagerRes>> qryUserManagerPage(@RequestBody QryUserMangerPageReq req){
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        return shjlService.qryUserManagerPage(req);
    }

    @ApiOperation("商户激励账号管理列表导出")
    @GetMapping("/downloadUserManager")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.SHJL_USERMANAGER_LIST)
    public ResponseEntity<byte[]> downloadUserManager(QryUserMangerPageReq req) throws Exception {
        req.setPageIndex(0);
        Pager<QryUserManagerRes> data = shjlService.qryUserManagerPage(req).getData();
        return export(data.getData(), QryUserManagerRes.class, "账号管理信息");
    }

    @RequestMapping(value = "/qryUserManagerDetail", method = RequestMethod.POST)
    @ApiOperation("商户激励账号管理详情")
    public BizResult<QryUserManagerRes> qryUserManagerDetail(@RequestBody QryUserManagerReq req){
        if (req.getId() == null) {
            throw new BizException(-1, "ID不能为空");
        }
        return shjlService.qryUserManagerDetail(req);
    }

    @RequestMapping(value = "/updateUserManager", method = RequestMethod.POST)
    @ApiOperation("商户激励账号管理修改")
    public BizResult<Boolean> updateUserManager(@RequestBody UpdateUserManagerReq req){
        return shjlService.updateUserManager(req);
    }

    @RequestMapping(value = "/qryTaskInfoPage", method = RequestMethod.POST)
    @ApiOperation("商户激励任务审核（最外层）列表")
    @CheckPermission(PermissionList.SHJL_TASKINFO_LIST)
    public BizResult<Pager<QryTaskInfoRes>> qryTaskInfoPage(@RequestBody QryTaskInfoPageReq req){
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        return shjlService.qryTaskInfoPage(req);
    }

    @ApiOperation("商户激励任务审核（最外层）列表导出")
    @GetMapping("/downloadTaskInfo")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.SHJL_TASKINFO_LIST)
    public ResponseEntity<byte[]> downloadTaskInfo(QryTaskInfoPageReq req) throws Exception {
        req.setPageIndex(0);
        Pager<QryTaskInfoRes> data = shjlService.qryTaskInfoPage(req).getData();
        return export(data.getData(), QryTaskInfoRes.class, "任务审核列表");
    }

    @RequestMapping(value = "/qryTaskInfoToPeoplePage", method = RequestMethod.POST)
    @ApiOperation("商户激励任务审核列表(人层面 第二层)")
    public BizResult<Pager<QryTaskInfoToPeopleRes>> qryTaskInfoToPeoplePage(@RequestBody QryTaskInfoToPeoplePageReq req){
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        return shjlService.qryTaskInfoToPeoplePage(req);
    }

    @ApiOperation("商户激励任务审核列表(人层面 第二层)导出")
    @GetMapping("/downloadTaskInfoToPeople")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadTaskInfoToPeople(QryTaskInfoToPeoplePageReq req) throws Exception {
        req.setPageIndex(0);
        Pager<QryTaskInfoToPeopleRes> data = shjlService.qryTaskInfoToPeoplePage(req).getData();
        return export(data.getData(), QryTaskInfoToPeopleRes.class, "任务审核");
    }

    @RequestMapping(value = "/batchExamineTask", method = RequestMethod.POST)
    @ApiOperation("商户激励任务审核列表(人层面 第二层)批量审核")
    public BizResult<Boolean> batchExamineTask(@RequestBody BatchExamineTaskReq req) throws InterruptedException {
        return shjlService.batchExamineTask(req);
    }

    @RequestMapping(value = "/qryTaskInfoDetailPage", method = RequestMethod.POST)
    @ApiOperation("商户激励任务审核详情列表")
    public BizResult<Pager<QryTaskInfoDetailRes>> qryTaskInfoDetailPage(@RequestBody QryTaskInfoDetailPageReq req){
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        return shjlService.qryTaskInfoDetailPage(req);
    }

    @RequestMapping(value = "/qryAwardInfoPage", method = RequestMethod.POST)
    @ApiOperation("商户激励奖励发放列表")
    @CheckPermission(PermissionList.SHJL_TASKAWARD_LIST)
    public BizResult<Pager<QryAwardInfoRes>> qryAwardInfoPage(@RequestBody QryTaskInfoPageReq req){
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        return shjlService.qryAwardInfoPage(req);
    }

    @ApiOperation("商户激励奖励发放列表导出")
    @GetMapping("/downloadAwardInfo")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.SHJL_TASKAWARD_LIST)
    public ResponseEntity<byte[]> downloadAwardInfo(QryTaskInfoPageReq req) throws Exception {
        req.setPageIndex(0);
        Pager<QryAwardInfoRes> data = shjlService.qryAwardInfoPage(req).getData();
        return export(data.getData(), QryAwardInfoRes.class, "奖励发放列表");
    }

    @RequestMapping(value = "/updateAwardInfo", method = RequestMethod.POST)
    @ApiOperation("商户激励奖励发放修改")
    public BizResult<Boolean> updateAwardInfo(@RequestBody UpdateAwardInfoReq req){
        return shjlService.updateAwardInfo(req);
    }

    @RequestMapping(value = "/qryAwardToPeoplePage", method = RequestMethod.POST)
    @ApiOperation("商户激励结算明细、任务统计详情列表")
    @CheckPermission(PermissionList.SHJL_TASKAWARD_LIST)
    public BizResult<Pager<QryAwardToPeopleRes>> qryAwardToPeoplePage(@RequestBody QryTaskInfoToPeoplePageReq req){
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        return shjlService.qryAwardToPeoplePage(req);
    }

    @ApiOperation("商户激励结算明细列表导出")
    @GetMapping("/downloadAwardToPeople")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadAwardToPeople(QryTaskInfoToPeoplePageReq req) throws Exception {
        req.setPageIndex(0);
        Pager<QryAwardToPeopleRes> data = shjlService.qryAwardToPeoplePage(req).getData();
        return export(data.getData(), QryAwardToPeopleRes.class, "结算明细列表");
    }

    @RequestMapping(value = "/qryTaskStatisticsPage", method = RequestMethod.POST)
    @ApiOperation("商户激励任务统计列表")
    @CheckPermission(PermissionList.SHJL_TASKSTATISTICS_List)
    public BizResult<Pager<QryTaskStatisticsRes>> qryTaskStatisticsPage(@RequestBody QryTaskStatisticsPageReq req){
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        return shjlService.qryTaskStatisticsPage(req);
    }

    @ApiOperation("商户激励任务统计列表导出")
    @GetMapping("/downloadTaskStatistics")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.SHJL_TASKSTATISTICS_List)
    public ResponseEntity<byte[]> downloadTaskStatistics(QryTaskStatisticsPageReq req) throws Exception {
        req.setPageIndex(0);
        Pager<QryTaskStatisticsRes> data = shjlService.qryTaskStatisticsPage(req).getData();
        return export(data.getData(), QryTaskStatisticsRes.class, "任务统计列表");
    }

    @RequestMapping(value = "/updateTaskInfoById", method = RequestMethod.POST)
    @ApiOperation("手动修改（任务审核 奖励发放最外层审核、结算状态）")
    public BizResult<Boolean> updateTaskInfoById(@RequestBody UpdateTaskInfoByIdReq req){
        return shjlService.updateTaskInfoById(req);
    }

    public void checkPageInfo(Integer pageIndex, Integer pageSize){
        if (pageIndex == null || pageSize == null) {
            throw new BizException(-1, "分页信息不能为空");
        }
        if (pageIndex == 0 || pageSize == 0) {
            throw new BizException(-1, "请传入正确的分页信息");
        }
    }
}
