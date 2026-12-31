package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.SendCouponNoticeTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 领取通知 任务-仓储
 * 对应 C#: SendCouponNoticeTaskRepositoryAsync (Mc.CardVoucher.MP.Repository.Task)
 */
@Repository
public class SendCouponNoticeTaskRepository extends ExtCardVoucherBaseRepository<SendCouponNoticeTask, Long> {

    /**
     * 获取一批需要处理的任务
     *
     * @param mallIdList   商场ID列表
     * @param executeCount 最大执行次数
     * @param limit        一次获取的任务条数
     * @return 任务列表
     */
    public List<SendCouponNoticeTask> getWait(List<Long> mallIdList, int executeCount, int limit) {
        QueryWrapper<SendCouponNoticeTask> qw = new QueryWrapper<>();
        qw.in("MallID", mallIdList)
                .eq("IsProcess", false)
                .lt("ExecuteCount", executeCount);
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
}
