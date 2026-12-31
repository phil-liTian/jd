package com.jd.mallcoo.cardvoucher.ts.service.taskr;

import com.jd.mallcoo.cardvoucher.entity.task.SendAbandonedTask;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
//import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoEsRepository;
//import com.jd.mallcoo.cardvoucher.ts.repository.dorisdb.CardVoucherInfoRepositoryDoris;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.SendAbandonedTaskRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 券全部成功时，只有部分成功的券数据废弃（从es中物理删除）
 * 对应 C#: SendAbandonedTaskService
 */
@Slf4j
@Service
public class SendAbandonedTaskService {

    @Autowired
    private SendAbandonedTaskRepository sendAbandonedTaskRepository;

//    @Autowired
//    private CardVoucherInfoEsRepository cardVoucherInfoEsRepository;

//    @Autowired
//    private CardVoucherInfoRepositoryDoris cardVoucherInfoRepositoryDoris;

    private static final int LIMIT = 100;

    /**
     * 废弃券（代码级别的废弃）
     *
     * @return 处理结果
     */
    public JobResponse<String> abandonedCoupon() {
        // 获取一批可用任务
        List<SendAbandonedTask> taskList = sendAbandonedTaskRepository.getBatchWait(LIMIT);
        if (taskList.isEmpty()) {
            return JobResponse.ok(null, "未找到需执行的任务");
        }

        // 执行任务
        for (SendAbandonedTask task : taskList) {
            handle(task);
        }

        // 将执行过的任务全部删除
        List<Long> ids = taskList.stream()
                .map(SendAbandonedTask::getId)
                .collect(Collectors.toList());
        sendAbandonedTaskRepository.finish(ids);

        return JobResponse.ok(null, String.format("本次共处理 %d 条任务", taskList.size()));
    }

    /**
     * 处理单个任务
     *
     * @param task 任务实体
     */
    private void handle(SendAbandonedTask task) {
        if (task.getCouponIDList() == null || task.getCouponIDList().isEmpty()) {
            return;
        }

        // 删除ES中的对应数据（暂时不使用es）
//        for (Long couponId : task.getCouponIDList()) {
//            cardVoucherInfoEsRepository.deleteById(couponId);
//        }

//        // 将Doris中的对应数据批量删除
//        cardVoucherInfoRepositoryDoris.deleteByIds(task.getCouponIDList());
    }
}
