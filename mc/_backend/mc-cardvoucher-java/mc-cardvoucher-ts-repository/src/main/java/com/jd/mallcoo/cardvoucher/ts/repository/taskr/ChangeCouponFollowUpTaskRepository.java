package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.ChangeCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 核销接口后续流程补全任务 - 仓储
 * 对应 C#: ChangeCouponFollowUpTaskRepositoryAsync
 */
@Repository
public class ChangeCouponFollowUpTaskRepository extends ExtCardVoucherBaseRepository<ChangeCouponFollowUpTask, Long> {

    /**
     * 获取一批待执行的任务
     *
     * @param limit 每批次获取的数量
     * @return 任务列表
     */
    public List<ChangeCouponFollowUpTask> getWait(int limit) {
        QueryWrapper<ChangeCouponFollowUpTask> qw = new QueryWrapper<>();
        qw.eq("IsPressIn", false);
        qw.last("LIMIT " + limit);
        return getList(qw);
    }

    /**
     * 标记已压入队列任务
     *
     * @param ids 任务主键ID集合
     */
    public void pressIn(List<Long> ids) {
        UpdateWrapper<ChangeCouponFollowUpTask> uw = new UpdateWrapper<>();
        uw.in("id", ids).set("IsPressIn", true);
        updateMany(uw);
    }

    /**
     * 获取指定待处理的任务
     *
     * @param id 任务ID
     * @return 任务实体
     */
    public ChangeCouponFollowUpTask getByLock(Long id) {
        QueryWrapper<ChangeCouponFollowUpTask> qw = new QueryWrapper<>();
        qw.eq("id", id);

        UpdateWrapper<ChangeCouponFollowUpTask> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .and(w -> w.eq("IsLock", false)
                        .or().le("LockTime", LocalDateTime.now().minusSeconds(30)))
                .set("IsLock", true)
                .set("LockTime", LocalDateTime.now());

        return findOneAndUpdate(qw, uw);
    }

    /**
     * 完成任务
     *
     * @param id 任务主键ID
     */
    public void finish(Long id) {
        QueryWrapper<ChangeCouponFollowUpTask> qw = new QueryWrapper<>();
        qw.eq("id", id);
        delete(qw);
    }

    /**
     * 根据ID验证对应任务是否还存在
     *
     * @param id 主键ID
     * @return 是否存在
     */
    public boolean existsById(Long id) {
        QueryWrapper<ChangeCouponFollowUpTask> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return count(qw) > 0;
    }
}
