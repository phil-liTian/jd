package com.jd.mallcoo.cardvoucher.ts.service.mpsend;

import com.jd.mallcoo.cardvoucher.entity.task.MPSendRequestTask;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.MPSendRequestTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 后台发券 - 推送到hangfire中去的失败任务重试
 * 对应 C#: MPSendRequestTaskRetryService
 */
@Service
public class MPSendRequestTaskRetryService {

    private final MPSendRequestTaskRepository mpsrTaskRepository;
    private final MpSendCommon mpSendCommon;

    @Autowired
    public MPSendRequestTaskRetryService(MPSendRequestTaskRepository mpsrTaskRepository, 
                                          MpSendCommon mpSendCommon) {
        this.mpsrTaskRepository = mpsrTaskRepository;
        this.mpSendCommon = mpSendCommon;
    }

    /**
     * 推送到hangfire中失败的任务重试
     *
     * @return 执行结果
     */
    public JobResponse<String> retry() {
        // 获取待处理任务
        List<MPSendRequestTask> taskList = mpsrTaskRepository.getListByHFError();
        if (taskList == null || taskList.isEmpty()) {
            return JobResponse.ok("暂无待处理任务");
        }

        // 将调用发券接口任务写入hangfire中
        mpSendCommon.addToHangfire(taskList);

        return JobResponse.ok(String.format("本次共处理 %d 条任务", taskList.size()));
    }
}
