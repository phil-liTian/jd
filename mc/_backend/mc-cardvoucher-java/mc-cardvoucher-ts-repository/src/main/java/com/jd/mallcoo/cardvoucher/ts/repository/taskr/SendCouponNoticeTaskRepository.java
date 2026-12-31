package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.SendCouponNoticeTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 领取通知 任务-异步仓储
 * 对应 C#: SendCouponNoticeTaskRepositoryAsync
 */
@Repository
public class SendCouponNoticeTaskRepository extends ExtCardVoucherBaseRepository<SendCouponNoticeTask, Long> {

    /**
     * 批量新增数据
     *
     * @param entities 实体集合
     */
    public void addBatch(List<SendCouponNoticeTask> entities) {
        insertBatch(entities);
    }

    /**
     * 获取一批需要处理的任务
     *
     * @param executeCount 最大执行次数
     * @param limit        一次获取的任务条数
     * @return 任务列表
     */
    public List<SendCouponNoticeTask> getWait(int executeCount, int limit) {
        QueryWrapper<SendCouponNoticeTask> qw = new QueryWrapper<>();
        qw.eq("IsProcess", false)
                .lt("ExecuteCount", executeCount)
                .ge("CreateTime", LocalDateTime.now().minusDays(3));
        return getList(qw, limit);
    }

    /**
     * 更新一条任务执行信息
     *
     * @param entity 任务实体
     */
    public void updateTask(SendCouponNoticeTask entity) {
        UpdateWrapper<SendCouponNoticeTask> uw = new UpdateWrapper<>();
        uw.eq("id", entity.getId())
                .set("IsProcess", entity.getIsProcess())
                .setSql("ExecuteCount = ExecuteCount + 1")
                .set("Request", entity.getRequest())
                .set("Response", entity.getResponse())
                .set("IsLock", entity.getIsLock())
                .set("UpdateTime", entity.getUpdateTime());

        updateOne(uw);
    }

    /**
     * 删除一条指定任务（一般在任务执行完后，不用再次执行时操作）
     *
     * @param taskId 任务主键ID
     */
    public void deleteTask(Long taskId) {
        QueryWrapper<SendCouponNoticeTask> qw = new QueryWrapper<>();
        qw.eq("id", taskId);
        delete(qw);
    }

    /**
     * 根据ID列表删除任务
     *
     * @param ids 任务ID列表
     */
    public void deleteAllById(List<Long> ids) {
        QueryWrapper<SendCouponNoticeTask> qw = new QueryWrapper<>();
        qw.in("id", ids);
        delete(qw);
    }

    /**
     * 查找已处理或创建时间超过指定日期的任务
     *
     * @param isProcess  是否已处理
     * @param beforeTime 创建时间阈值
     * @return 任务列表
     */
    public List<SendCouponNoticeTask> findByIsProcessTrueOrCreateTimeBefore(boolean isProcess, LocalDateTime beforeTime) {
        QueryWrapper<SendCouponNoticeTask> qw = new QueryWrapper<>();
        qw.eq("IsProcess", true).le("CreateTime", beforeTime);
        return getList(qw, 20000);
    }
}
