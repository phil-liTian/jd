package com.jd.mallcoo.cardvoucher.ts.service.couponusestate;

import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.clientcode.enums.ClientCodeOpenAPI;
import com.jd.mallcoo.cardvoucher.entity.task.SendOpenApiFailTask;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.SendOpenApiFailTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 状态通知开放平台失败重试service
 * 对应 C#: SendOpenApiFailRetryService
 */
@Service
public class SendOpenApiFailRetryService {

    /**
     * 券状态变更通知开放平台失败任务 - 仓储
     */
    @Autowired
    private SendOpenApiFailTaskRepository sendOpenApiFailTaskRep;

    @Autowired
    private UseStateNotifyCommon useStateNotifyCommon;

    /**
     * 每批次获取的待处理任务数量
     */
    private static final int TASK_WAIT_LIMIT = 100;

    private static final int MAX_COUNT = 3;

    /**
     * 通知失败任务重试
     *
     * @return 执行结果
     */
    public JobResponse<String> failRetry() {
        List<SendOpenApiFailTask> taskList = sendOpenApiFailTaskRep.getWaitList(MAX_COUNT, TASK_WAIT_LIMIT);
        if (taskList.isEmpty()) {
            return JobResponse.ok(null, "未获取到需处理任务");
        }

        List<SendOpenApiFailTask> successTaskList = new ArrayList<>();
        for (SendOpenApiFailTask task : taskList) {
            boolean handleResult = handleResult(task);
            if (handleResult) {
                successTaskList.add(task);
            }
        }

        // 将成功的任务置为结束
        if (!successTaskList.isEmpty()) {
            sendOpenApiFailTaskRep.batchFinish(
                    successTaskList.stream().map(SendOpenApiFailTask::getId).collect(Collectors.toList()));
        }

        return JobResponse.ok(null,
                String.format("本次共获取到 %d 条任务，实际执行成功 %d 条", taskList.size(), successTaskList.size()));
    }

    /**
     * 任务处理
     *
     * @param task 失败任务
     * @return 是否成功
     */
    private boolean handleResult(SendOpenApiFailTask task) {
        JobResponse<String> callResult = useStateNotifyCommon.callOpenApi(task.getNodeID(), task.getPriority(), task.getBizData());
        if (callResult.Code != ClientCodeOpenAPI.Success.getCode()) {
            sendOpenApiFailTaskRep.fail(task.getId(), callResult.Message);
            return false;
        }
        return true;
    }
}
