package com.jd.mallcoo.task.core.service;


import com.jd.mallcoo.common.apidto.hangfire.request.JobRequestString;
import com.jd.mallcoo.common.apidto.hangfire.request.StagingRequestString;
import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.pojo.entity.SyncCoupon;
import com.jd.mallcoo.pojo.taskz.SendCouponSyncTask;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CouponDataSyncParam;
import com.jd.mallcoo.task.core.client.CouponApi;
import com.jd.mallcoo.task.core.client.HangfireApi;
import com.jd.mallcoo.task.core.repository.taskz.SendCouponSyncTaskRepository;
import com.jd.mallcoo.task.core.service.core.TSPConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 发券后的券信息同步service
 */
@Service
public class SendCouponSyncTaskService {

    /**
     * 每批次获取的条数
     */
    private static final int LIMIT = 100;

    /*/// <summary>
    /// 单次调用发券接口时要处理的券数量
    /// </summary>
    private const int ONE_SEND_LIMIT = 10;*/

    @Autowired
    private CouponApi couponApi;

    @Autowired
    private HangfireApi hangfireApi;

    @Autowired
    private TSPConfig tspConfig;

    @Autowired
    private SendCouponSyncTaskRepository sendCouponSyncTaskRep;

    /**
     * 将需要执行的发券同步任务压入hangfire中
     *
     * @return
     */
    public JobResponse<String> sendCouponSyncToHangfire() {
        // 获取一批待执行的任务
        List<SendCouponSyncTask> taskList = sendCouponSyncTaskRep.getBatchWait(LIMIT);
        if (taskList == null || taskList.isEmpty()) {
            return new JobResponse<>().ok("暂无待处理任务");
        }

        //处理任务
        List<SendCouponSyncTask> successTaskList = callHandle(taskList);

        //标记已处理的任务数据
        if (!successTaskList.isEmpty()) {
            sendCouponSyncTaskRep.pressIn(successTaskList.stream().map(SendCouponSyncTask::getId).collect(Collectors.toList()));
        }

        return new JobResponse<>().ok(String.format("任务处理完成，本次共处理%d条", successTaskList.size()));
    }

    /**
     * 将任务推入hangfire
     *
     * @param taskList
     * @return
     */
    private List<SendCouponSyncTask> callHandle(List<SendCouponSyncTask> taskList) {
        //推入hangfire成功的任务集合
        List<SendCouponSyncTask> successTaskList = new ArrayList<>(taskList.size());

        //将任务推入hangfire
        for (SendCouponSyncTask task : taskList) {
            StagingRequestString stagingRequest = new StagingRequestString();
            stagingRequest.setAppId(tspConfig.getSendCouponSyncAppID());
            stagingRequest.setRouteUrl(tspConfig.getSendCouponSyncRouteUrl());
            stagingRequest.setData(task.getId());
            stagingRequest.setSuffix(task.getPlatformType() + "");

            var sendResult = hangfireApi.enqueue(stagingRequest);
            if (sendResult.code == APIClientCode.Success.getCode()) {
                successTaskList.add(task);
            }
        }

        return successTaskList;
    }

    /**
     * 发券同步任务处理
     *
     * @param request
     * @return
     */
    public JobResponse<String> couponSync(JobRequestString request) {
        //获取对应任务数据
        SendCouponSyncTask task = sendCouponSyncTaskRep.lock(request.getData());
        if (task == null) {
            return taskExistsHandle(request.getData());
        }

        //调用接口进行券信息同步
        return callCouponDataUpdate(task);
    }

    /**
     * 调用券同步接口
     *
     * @param task
     * @return
     */
    private JobResponse<String> callCouponDataUpdate(SendCouponSyncTask task) {
        //或许需要去做同步的券ID，如果没有，则直接完成任务
        List<SyncCoupon> syncCouponList = task.getCouponList().stream()
                .filter(x -> !x.getSuccess()).collect(Collectors.toList());
        if (syncCouponList.isEmpty()) {
            sendCouponSyncTaskRep.finish(task, true);
            return new JobResponse<>().ok("任务对应券已经是全部同步成功的，直接完成");
        }

        //调用券信息同步接口
        CouponDataSyncParam syncRequest = new CouponDataSyncParam();
        syncRequest.setCouponIDList(syncCouponList.stream().map(SyncCoupon::getID).collect(Collectors.toList()));

        try {
            APIResponse syncResponse = couponApi.couponDataSync(syncRequest);

            //本批次任务是否执行成功
            boolean isSuccess = syncResponse.getCode() == APIClientCode.Success.getCode();
            task = taskAssemble(task, syncRequest, syncResponse, isSuccess);
            sendCouponSyncTaskRep.finish(task, isSuccess);

            if (isSuccess) {
                return new JobResponse<>().ok("任务对应券同步成功");
            }
        } catch (Exception ex) {
            task.setResponse("调用同步券数据接口报错" + ex.toString());
            sendCouponSyncTaskRep.finish(task, false);
        }

        return new JobResponse<>().bad("任务对应券同步失败");
    }

    /**
     * 任务执行结果装配
     *
     * @param task
     * @param syncRequest
     * @param syncResponse
     * @param isSuccess
     * @return
     */
    private SendCouponSyncTask taskAssemble(SendCouponSyncTask task, CouponDataSyncParam syncRequest, APIResponse syncResponse, boolean isSuccess) {
        // 假设有相应的JSON序列化工具
        task.setRequest(JsonUtil.obj2String(syncRequest));
        task.setResponse(JsonUtil.obj2String(syncResponse));
        task.setIsLock(false);
        task.setUpdateTime(LocalDateTime.now());

        if (isSuccess) {
            for (SyncCoupon couponSync : task.getCouponList()) {
                couponSync.setSuccess(true);
                couponSync.setMsg("成功");
            }
        }

        return task;
    }

    /**
     * 没有锁定到的任务返回结果处理
     *
     * @param taskID
     * @return
     */
    private JobResponse<String> taskExistsHandle(String taskID) {
        boolean taskExists = sendCouponSyncTaskRep.existsByID(taskID);
        if (taskExists) {
            //如果任务还存在，则表示已经被锁住了，本次无法执行
            return new JobResponse<>().bad("任务已锁住，本次无法执行");
        } else {
            return new JobResponse<>().ok("未找到对应任务，直接完成");
        }
    }
}