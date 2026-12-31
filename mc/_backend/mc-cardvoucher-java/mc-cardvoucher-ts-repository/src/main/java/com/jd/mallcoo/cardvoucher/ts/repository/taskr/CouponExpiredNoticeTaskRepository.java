package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券过期后通知相关业务系统任务 - 仓储
 * 对应 C#: CouponExpiredNoticeTaskRepositoryAsync
 */
@Repository
public class CouponExpiredNoticeTaskRepository extends ExtCardVoucherBaseRepository<CouponExpiredNoticeTask, Long> {

    /**
     * 分批次获取待处理的任务
     *
     * @param executeCount 最多重试次数
     * @param limit        每批次获取的任务数
     * @return 任务列表
     */
    public List<CouponExpiredNoticeTask> getWait(int executeCount, int limit) {
        LocalDateTime nowTime = LocalDateTime.now();
        int retryMinutes = 5;
        QueryWrapper<CouponExpiredNoticeTask> qw = new QueryWrapper<>();
        qw.eq("IsProcess", false)
                .lt("ExecuteCount", executeCount)
                .le("UpdateTime", nowTime.minusMinutes(retryMinutes));
        return getList(qw, limit);
    }

    /**
     * 批量新增待处理的任务
     *
     * @param list 待处理的任务实体集合
     */
    public void addBatch(List<CouponExpiredNoticeTask> list) {
        insertBatch(list);
    }

    /**
     * 完成指定任务
     *
     * @param task 任务实体
     */
    public void finishTask(CouponExpiredNoticeTask task) {
        UpdateWrapper<CouponExpiredNoticeTask> uw = new UpdateWrapper<>();
        uw.eq("id", task.getId())
                .set("ExecuteCount", task.getExecuteCount())
                .set("IsProcess", task.getIsProcess())
                .set("RequestResult", task.getRequestResult())
                .set("Request", task.getRequest())
                .set("Response", task.getResponse())
                .set("UpdateTime", task.getUpdateTime());
        updateOne(uw);
    }

    /**
     * 删除指定的一条任务（通常在任务执行完成且不会再次执行时）
     *
     * @param taskID 任务ID
     */
    public void deleteTask(Long taskID) {
        QueryWrapper<CouponExpiredNoticeTask> qw = new QueryWrapper<>();
        qw.eq("id", taskID);
        delete(qw);
    }

    /**
     * 根据ID列表删除任务
     *
     * @param ids 任务ID列表
     */
    public void deleteAllById(List<Long> ids) {
        QueryWrapper<CouponExpiredNoticeTask> qw = new QueryWrapper<>();
        qw.in("id", ids);
        delete(qw);
    }

    /**
     * 查找已处理或创建时间超过指定日期的任务
     *
     * @param isProcess 是否已处理
     * @param beforeTime 创建时间阈值
     * @return 任务列表
     */
    public List<CouponExpiredNoticeTask> findByIsProcessTrueOrCreateTimeBefore(boolean isProcess, LocalDateTime beforeTime) {
        QueryWrapper<CouponExpiredNoticeTask> qw = new QueryWrapper<>();
        qw.eq("IsProcess", true).le("CreateTime", beforeTime);
        return getList(qw, 20000);
    }
}
