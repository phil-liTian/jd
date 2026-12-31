package com.jd.mallcoo.cardvoucher.ts.service.mpsend;

import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequest;
import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequestItem;
import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleResultItem;
import com.jd.mallcoo.cardvoucher.client.hangfire.TSPService;
import com.jd.mallcoo.cardvoucher.entity.task.MPSendRequestTask;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.MPSendRequestTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.service.util.LogUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 后台发券通用方法类
 * 对应 C#: MpSendCommon
 */
@Slf4j
@Component
public class MpSendCommon {

    private final MPSendRequestTaskRepository mpsrTaskRepository;
    private final LogUtil logUtil;

    @Value("${hangfire.appid.mpsendrequesttask:}")
    private String hangfireAppIdMPSendRequestTask;

    @Value("${hangfire.route.mpsendrequesttask:}")
    private String hangfireRouteMPSendRequestTask;

    @Autowired
    private TSPService hangfireApi;

    @Autowired
    public MpSendCommon(MPSendRequestTaskRepository mpsrTaskRepository, LogUtil logUtil) {
        this.mpsrTaskRepository = mpsrTaskRepository;
        this.logUtil = logUtil;
    }

    /**
     * 将待调用发券接口的任务写入hangfire中
     *
     * @param mpsrTaskList 任务列表
     */
    public void addToHangfire(List<MPSendRequestTask> mpsrTaskList) {


//        BatchStagingRequest request=new BatchStagingRequest();
//        request.setAppId(hangfireAppIdMPSendRequestTask);
//        request.setRouteUrl(hangfireRouteMPSendRequestTask);
//        List<BatchEnqueueInfoIn> data=new ArrayList<>();

        TaskScheduleRequest req=new TaskScheduleRequest();
        req.setAppId(hangfireAppIdMPSendRequestTask);
        req.setRouteUrl(hangfireRouteMPSendRequestTask);
        List<TaskScheduleRequestItem> items = mpsrTaskList.stream()
                .map(mpsrTask -> {
                    TaskScheduleRequestItem res = new TaskScheduleRequestItem();
                    res.setData(String.valueOf(mpsrTask.getId()));
                    res.setMallId(mpsrTask.getNodeID());
                    return res;
                })
                .collect(Collectors.toList());
        req.setData(items);

        ResultVO<List<TaskScheduleResultItem>> sendBatchResult = null;
        try {
            // 将任务批量写入hangfire中
            sendBatchResult = hangfireApi.batchEnqueueV3(req);

        } catch (Exception ex) {
            // 记录错误日志
            logUtil.logError("批量发送任务到 Hangfire 失败: " + ex.getMessage(), ex);
        }

        // 推送结果处理
        handlePushResult(mpsrTaskList, sendBatchResult);
    }

    /**
     * 推送结果处理
     *
     * @param mpsrTaskList     任务列表
     * @param sendBatchResult  批量发送结果
     */
    private void handlePushResult(List<MPSendRequestTask> mpsrTaskList,
                                  ResultVO<List<TaskScheduleResultItem>> sendBatchResult) {
        // 推送到hangfire中成功的任务处理
        if (sendBatchResult != null && sendBatchResult.code==1) {
            List<Long> successMPSRIds = mpsrTaskList.stream()
                    .map(MPSendRequestTask::getId)
                    .collect(Collectors.toList());
            mpsrTaskRepository.pushToHfSuccess(successMPSRIds);
        }

        // 推入hangfire失败的任务标记，之后由其它任务重新推入
        List<Long> failMPSRIds = null;
        // 如果没有推送结果返回值，则表示所有都推送失败了
        if (sendBatchResult == null) {
            failMPSRIds = mpsrTaskList.stream()
                    .map(MPSendRequestTask::getId)
                    .collect(Collectors.toList());
        } else {
            // 如果有失败的任务，需要处理
            if (sendBatchResult.data != null) {
                failMPSRIds = sendBatchResult.data.stream()
                        .map(t -> Long.valueOf(t.getData()))
                        .collect(Collectors.toList());
            }
        }

        if (failMPSRIds != null && !failMPSRIds.isEmpty()) {
            mpsrTaskRepository.pushToHfError(failMPSRIds);
        }
    }
}
