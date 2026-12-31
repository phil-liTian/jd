package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjactivity.*;
import com.jd.mallcoo.custom.contract.dto.hjactivity.QueueInfoRecordDTO;
import com.jd.mallcoo.custom.contract.response.hjactivity.GetQueueConfigResponse;
import com.jd.mallcoo.custom.contract.response.hjactivity.QueueActivityResponse;
import com.jd.mallcoo.custom.core.service.custom.HJActivityOAService;
import com.jd.mallcoo.custom.core.service.custom.HJActivityService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/HJActivity")
@Api(tags = "荟聚活动服务")
public class HJActivityController extends BaseContoller{

    @Autowired
    private HJActivityService hjActivityService;

    @Autowired
    private HJActivityOAService hjActivityOAService;

    //region OA API
    @RequestMapping(value = "/OA/GetQueueConfig", method = RequestMethod.POST)
    @ApiOperation("查询排队配置")
    public BizResult<GetQueueConfigResponse> GetQueueConfig(@RequestBody GetQueueConfigRequest request) {
        return  getResult(()->hjActivityOAService.GetQueueConfig(request));
    }

    @RequestMapping(value = "/OA/ChangeQueueConfigStatus", method = RequestMethod.POST)
    @ApiOperation("修改排队配置状态")
    public BizResult<Boolean> ChangeQueueConfigStatus(@RequestBody ChangeQueueConfigStatusRequest request) {
        return  getResult(()->hjActivityOAService.ChangeQueueConfigStatus(request));
    }


    @RequestMapping(value = "/OA/UpdateQueueConfig", method = RequestMethod.POST)
    @ApiOperation("更新排队配置")
    public BizResult<Boolean> UpdateQueueConfig(@RequestBody UpdateQueueConfigRequest request) {
        return  getResult(()->hjActivityOAService.UpdateQueueConfig(request));
    }

    @RequestMapping(value = "/OA/GetQueueList", method = RequestMethod.POST)
    @ApiOperation("查询排队列表")
    public BizResult<Pager<QueueInfoRecordDTO>> GetQueueList(@RequestBody BasePageRequest request) {
        return  getResult(()->hjActivityOAService.GetQueueList(request));
    }


    @RequestMapping(value = "/OA/ChangeQueueStatus", method = RequestMethod.POST)
    @ApiOperation("修改用户排号状态-过号入场等")
    public BizResult<Boolean> ChangeQueueStatus(@RequestBody ChangeQueueStatusRequest request) {
        return  getResult(()->hjActivityOAService.ChangeQueueStatus(request));
    }


    @RequestMapping(value = "/OA/OfflineQueue", method = RequestMethod.POST)
    @ApiOperation("线下取号")
    public BizResult<Boolean> OfflineQueue(@RequestBody OfflineQueueRequest request) {
        return  getResult(()->hjActivityOAService.OfflineQueue(request));
    }

    //endregion oa api


    //region service api

    /**
     * 查询荟聚活动详情
     * @param request 请求参数，包含商场ID
     * @return 荟聚活动详情
     */
    @ApiOperation("查询荟聚活动")
    @RequestMapping(value = "/GetQueueActivityDetail", method = RequestMethod.POST)
    public BizResult<QueueActivityResponse> getQueueActivityDetail(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> hjActivityService.getQueueActivityDetail(x), request);
    }

    /**
     * todo：已停止
     */
    @RequestMapping(value = "/QueueRecordExpire", method = RequestMethod.POST)
    @ApiOperation("超时取消")
    public BizResult<Boolean> queueRecordExpire() {

        return getResult(()-> hjActivityService.queueRecordExpire());
    }

    /**
     * 0 点 执行
     * 1、黑名单 释放
     * 2、还原个场次剩余名额
     */
    @RequestMapping(value = "/BlacklistRelease", method = RequestMethod.POST)
    @ApiOperation("0 点 执行")
    public BizResult<Boolean> BlacklistRelease() {

        return getResult(()-> hjActivityService.blacklistRelease());
    }

    /**
     * 每秒执行
     * 1、历史场次 未完结 订单处理；
     * 2、新场次 信息 同步
     */
    @RequestMapping(value = "/SyncSessionInfo", method = RequestMethod.POST)
    @ApiOperation("每秒执行")
    public BizResult<Boolean> SyncSessionInfo() {

        return getResult(()-> hjActivityService.syncSessionInfo());
    }

    /**
     * 每1分钟执行
     * 1、未开启的场子，在营业时间自动开启
     */
    @RequestMapping(value = "/SyncStartActivity", method = RequestMethod.POST)
    @ApiOperation("每1分钟执行")
    public BizResult<Boolean> SyncStartActivity() {

        return getResult(()-> hjActivityService.syncStartActivity());
    }


    //endregion


}
