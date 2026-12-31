package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.request.hjactivity.*;
import com.jd.mallcoo.custom.mp.contract.request.huiju.UpdateQueueActivityRequest;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.GetShoppingCardOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.BlacklistConfigResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.BlacklistRecordDTO;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.GetQueueConfigResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.QueueActivityResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.QueueInfoRecordDTO;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardOrderResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.HuiJuActivityService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@RestController
@RequestMapping("/HJActivity")
@Api(tags = "荟聚活动接口")
public class HuiJuActivityController extends BaseController{

    @Autowired
    private HuiJuActivityService huiJuService;

    //region 活动配置
    @ApiOperation("查询荟聚活动配置列表")
    @RequestMapping(value = "/GetQueueActivityList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_CONFIG)
    public BizResult<Pager<QueueActivityResponse>> GetQueueActivityList(@RequestBody BaseMallIDRequest request){
        return getResult(x -> huiJuService.getQueueActivityList(x), request);
    }

    @ApiOperation("查询荟聚活动配置")
    @RequestMapping(value = "/GetQueueActivityDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_CONFIG)
    public BizResult<QueueActivityResponse> GetQueueActivityDetail(@RequestBody BaseMallIDRequest request){
        return getResult(x -> huiJuService.getQueueActivityDetail(x), request);
    }

    @ApiOperation("更新荟聚活动配置")
    @RequestMapping(value = "/UpdateQueueActivity", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_CONFIG)
    public BizResult<Boolean> UpdateQueueActivity(@RequestBody UpdateQueueActivityRequest request){
        return getResult(x -> huiJuService.updateQueueActivity(x), request);
    }


    @ApiOperation("删除场次信息")
    @RequestMapping(value = "/DeleteSessionInfo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_CONFIG)
    public BizResult<Boolean> DeleteSessionInfo(@RequestBody IdRequest request) {
        return getResult(x -> huiJuService.deleteSessionInfo(x), request);
    }

    @ApiOperation("修改场次库存")
    @RequestMapping(value = "/UpdateSessionQuota", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_CONFIG)
    public BizResult<Boolean> UpdateSessionQuota(@RequestBody UpdateSessionQuotaRequest request) {
        return getResult(x -> huiJuService.updateSessionQuota(x), request);
    }
    //endregion


    //region 员工 排号 后台 和 猫管家 接口
    @RequestMapping(value = "/GetQueueConfig", method = RequestMethod.POST)
    @ApiOperation("查询排队配置")
    @CheckPermission(PermissionList.HJ_ACTIVITY_QUEUE)
    public BizResult<GetQueueConfigResponse> GetQueueConfig(@RequestBody GetQueueConfigRequest request) {
        return getResult(x ->huiJuService.GetQueueConfig(x),request);
    }


    @RequestMapping(value = "/ChangeQueueConfigStatus", method = RequestMethod.POST)
    @ApiOperation("修改排队配置状态")
    @CheckPermission(PermissionList.HJ_ACTIVITY_QUEUE)
    public BizResult<Boolean> ChangeQueueConfigStatus(@RequestBody ChangeQueueConfigStatusRequest request) {
        return getResult(x ->huiJuService.ChangeQueueConfigStatus(x),request);
    }


    @RequestMapping(value = "/UpdateQueueConfig", method = RequestMethod.POST)
    @ApiOperation("更新排队配置")
    @CheckPermission(PermissionList.HJ_ACTIVITY_QUEUE)
    @Deprecated
    public BizResult<Boolean> UpdateQueueConfig(@RequestBody UpdateQueueConfigRequest request) {
        return getResult(x ->huiJuService.UpdateQueueConfig(x),request);
    }

    @RequestMapping(value = "/UpdateQueueConfigV2", method = RequestMethod.POST)
    @ApiOperation("更新当日排队设置-初始化当前排队库存")
    @CheckPermission(PermissionList.HJ_ACTIVITY_QUEUE)
    public BizResult<Boolean> UpdateQueueConfigV2(@RequestBody UpdateQueueConfigRequest request) {
        return getResult(x ->huiJuService.UpdateQueueConfig(x),request);
    }


    @RequestMapping(value = "/GetQueueList", method = RequestMethod.POST)
    @ApiOperation("查询排队列表")
        @CheckPermission(PermissionList.HJ_ACTIVITY_QUEUE)
    public BizResult<Pager<QueueInfoRecordDTO>> GetQueueList(@RequestBody QueueInfoRecordRequest request) {
        return getResult(x ->huiJuService.GetQueueList(x),request);
    }

    @RequestMapping(value = "/GetQueueListV2", method = RequestMethod.POST)
    @ApiOperation("查询历史排队列表V2")
    @CheckPermission(PermissionList.HJ_ACTIVITY_QUEUE)
    public BizResult<Pager<QueueInfoRecordDTO>> GetQueueListV2(@RequestBody QueueInfoRecordRequest request) {
        return getResult(x ->huiJuService.GetQueueListV2(x),request);
    }

    @ApiOperation("获取排队日志")
    @RequestMapping(value = "/GetQueueLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_QUEUE)
    public BizResult<List<OperateLogDto>> getQueueLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> huiJuService.getQueueLogs(x), request);
    }

    @RequestMapping(value = "/ChangeQueueStatus", method = RequestMethod.POST)
    @ApiOperation("修改用户排号状态-过号入场等")
        @CheckPermission(PermissionList.HJ_ACTIVITY_QUEUE)
    public BizResult<Boolean> ChangeQueueStatus(@RequestBody ChangeQueueStatusRequest request) {
        return getResult(x ->huiJuService.ChangeQueueStatus(x),request);

    }

    @RequestMapping(value = "/OfflineQueue", method = RequestMethod.POST)
    @ApiOperation("线下取号")
        @CheckPermission(PermissionList.HJ_ACTIVITY_QUEUE)
    public BizResult<Boolean> OfflineQueue(@RequestBody OfflineQueueRequest request) {
        return getResult(x ->huiJuService.OfflineQueue(x),request);
    }

    //endregion


    //region 黑名单管理
    @ApiOperation("查询黑名单规则")
    @RequestMapping(value = "/GetBlacklistConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_BLACKLIST)
    public BizResult<BlacklistConfigResponse> GetBlacklistConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> huiJuService.getBlacklistConfig(x), request);
    }

    @ApiOperation("更新黑名单规则")
    @RequestMapping(value = "/UpdateBlacklistConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_BLACKLIST)
    public BizResult<Boolean> UpdateBlacklistConfig(@RequestBody BlacklistConfigRequest request) {
        return getResult(x -> huiJuService.updateBlacklistConfig(x), request);
    }

    @ApiOperation("添加黑名单")
    @RequestMapping(value = "/AddBlacklist", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_BLACKLIST)
    public BizResult<Boolean> AddBlacklist(@RequestBody AddBlacklistRequest request) {
        return getResult(x -> huiJuService.addBlacklist(x), request);
    }

    @ApiOperation("移除黑名单")
    @RequestMapping(value = "/RemoveBlacklist", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_BLACKLIST)
    public BizResult<Boolean> RemoveBlacklist(@RequestBody IdRequest request) {
        return getResult(x -> huiJuService.removeBlacklist(x), request);
    }

    @ApiOperation("分页查询黑名单列表")
    @RequestMapping(value = "/GetBlacklistPage", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_BLACKLIST)
    public BizResult<Pager<BlacklistRecordDTO>> GetBlacklistPage(@RequestBody BlacklistQueryRequest request) {
        return getResult(x -> huiJuService.getBlacklistPage(x), request);
    }

    @ApiOperation("导出订单列表")
    @GetMapping("/ExportBlacklist")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.XH_StoreCardOrderExport)
    public ResponseEntity<byte[]> exportBlacklist(BlacklistQueryRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getBlacklistPage(request).getData();
        String fileName = "黑名单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, BlacklistRecordDTO.class, fileName);
    }
    @ApiOperation("获取日志")
    @RequestMapping(value = "/GetLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_ACTIVITY_BLACKLIST)
    public BizResult<List<OperateLogDto>> GetLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> huiJuService.getLogs(x), request);
    }

    //endregion
}
