package com.jd.mallcoo.cardvoucher.ts.service.changecouponsync;

import com.jd.mallcoo.cardvoucher.entity.task.ChangeCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.ChangeCouponFollowUpTaskRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 券变更（核销、口令核销、核销回滚、作废）接口补全任务推送到hangfire service
 * 对应 C#: ChangeCouponSyncService
 */
@Slf4j
@Service
public class ChangeCouponSyncService {

    @Autowired
    private ChangeCouponFollowUpTaskRepository changeCouponFollowUpTaskRepository;

    @Autowired
    private ChangeSyncToHangfireFactory changeSyncToHangfireFactory;

    /**
     * 券变更接口后续流程塞入Hangfire的周期性任务 每批次获取的任务数据条数
     */
    private static final int CHANGE_COUPON_SYNC_HANGFIRE_LIMIT = 500;

    /**
     * 券变更接口后续流程塞入Hangfire的周期性任务
     * 包含：核销/口令核销、核销回滚、作废
     *
     * @return 处理结果
     */
    public JobResponse<String> changeCouponSyncHangfire() {
        // 获取一批待执行的任务
        List<ChangeCouponFollowUpTask> taskList = changeCouponFollowUpTaskRepository.getWait(CHANGE_COUPON_SYNC_HANGFIRE_LIMIT);
        if (taskList == null || taskList.isEmpty()) {
            return JobResponse.ok(null, "暂无待处理任务");
        }

        // 处理任务
        List<ChangeCouponFollowUpTask> successTaskList = callHandle(taskList);

        // 标记已处理的任务数据
        if (!successTaskList.isEmpty()) {
            List<Long> successIds = successTaskList.stream()
                    .map(ChangeCouponFollowUpTask::getId)
                    .collect(Collectors.toList());
            changeCouponFollowUpTaskRepository.pressIn(successIds);
        }

        return JobResponse.ok(null, String.format("任务处理完成，本次共处理%d条", successTaskList.size()));
    }

    /**
     * 将任务压入hangfire
     *
     * @param taskList 待处理任务集合
     * @return 成功推入hangfire的任务集合
     */
    private List<ChangeCouponFollowUpTask> callHandle(List<ChangeCouponFollowUpTask> taskList) {
        // 推入hangfire成功的任务集合
        List<ChangeCouponFollowUpTask> successTaskList = new ArrayList<>(taskList.size());

        // 将任务推入hangfire
        for (ChangeCouponFollowUpTask task : taskList) {
            IChangeSyncToHangfire handler = changeSyncToHangfireFactory.get(CommonEnum.getEnum(task.getChangeType(), CouponChangeType.class));
            if (handler != null) {
                boolean result = handler.syncToHangfire(task);
                if (result) {
                    successTaskList.add(task);
                }
            } else {
                log.warn("未找到变更类型 {} 对应的处理器", task.getChangeType());
            }
        }

        return successTaskList;
    }
}
