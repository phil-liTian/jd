package com.jd.mallcoo.cardvoucher.ts.service.expirednotice;

import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.mp.business.ObjectFactory;
import com.jd.mallcoo.cardvoucher.ts.repository.basic.PutInChannelRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponExpiredNoticeTaskRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券过期通知相关业务系统Service
 * 对应 C#: CouponExpiredNoticeService
 */
@Slf4j
@Service
public class CouponExpiredNoticeService {

    @Autowired
    private CouponExpiredNoticeTaskRepository couponExpiredNoticeTaskRepository;

    @Autowired
    private PutInChannelRepository putInChannelRepository;

    @Autowired
    private ObjectFactory objectFactory;

    /**
     * 任务重试次数
     */
    private static final int EXECUTE_COUNT = 2;

    /**
     * 每批次获取的待执行任务条数
     */
    private static final int LIMIT = 2000;

    /**
     * 处理待执行任务
     *
     * @return 处理结果
     */
    public JobResponse<String> work() {
        // 获取所有可用的渠道信息
        List<PutInChannel> picList = putInChannelRepository.getList();

        int taskCount = workHandle(picList);
        return JobResponse.ok(null, String.format("处理完成，本批次共处理 %d 条任务", taskCount));
    }

    /**
     * 处理本批次待执行任务
     *
     * @param picList 渠道列表
     * @return 处理的任务数
     */
    private int workHandle(List<PutInChannel> picList) {
        // 获取待处理的任务
        List<CouponExpiredNoticeTask> taskList = couponExpiredNoticeTaskRepository.getWait(EXECUTE_COUNT, LIMIT);
        if (taskList == null || taskList.isEmpty()) {
            return 0;
        }

        // 通知相关业务
        for (CouponExpiredNoticeTask task : taskList) {
            PutInChannel pic = picList.stream()
                    .filter(p -> p.getId() == task.getPutInChannelID())
                    .findFirst()
                    .orElse(null);

            if (pic == null) {
                // 任务无需再执行时，直接删除该任务
                couponExpiredNoticeTaskRepository.deleteTask(task.getId());
                continue;
            }

            // 通知指定的所有业务系统
            List<IExpiredNotice> callList = objectFactory.getInsByInterface(IExpiredNotice.class);
            for (IExpiredNotice call : callList) {
                try {
                    call.callBusiness(task, pic);
                } catch (Exception ex) {
                    log.error("调用业务系统失败", ex);
                }
            }

            // 完成任务
            taskOverHandle(task);
        }

        return taskList.size();
    }

    /**
     * 任务执行完毕处理（所有相关业务系统都调用完毕后的任务处理）
     *
     * @param task 任务实体
     */
    private void taskOverHandle(CouponExpiredNoticeTask task) {
        task.setExecuteCount(task.getExecuteCount() + 1);
        task.setUpdateTime(LocalDateTime.now());
        task.setIsProcess(true);

        // 查看所有业务系统调用结果，如果全部调用成功，则将该条任务执行状态置为完成
        if (task.getRequestResult() != null && !task.getRequestResult().isEmpty()) {
            for (Boolean itemValue : task.getRequestResult().values()) {
                if (!itemValue) {
                    task.setIsProcess(false);
                    break;
                }
            }
        } else {
            if (task.getRequest() == null || task.getRequest().isEmpty()) {
                task.setRequest("此过期券没有需要通知的业务系统");
            }
            if (task.getResponse() == null || task.getResponse().isEmpty()) {
                task.setResponse("此过期券没有需要通知的业务系统");
            }
        }

        if (task.getIsProcess()) {
            // 任务无需再执行时，直接删除该任务
            couponExpiredNoticeTaskRepository.deleteTask(task.getId());
        } else {
            couponExpiredNoticeTaskRepository.finishTask(task);
        }
    }
}
