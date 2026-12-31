package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.MPSendRequestTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 后台发券调用发券接口请求任务表 异步仓储
 * 对应 C#: MPSendRequestTaskRepositoryAsync
 */
@Repository
public class MPSendRequestTaskRepository extends ExtCardVoucherBaseRepository<MPSendRequestTask, Long> {

    /**
     * 获取指定待处理的任务
     *
     * @param id 任务ID
     * @return 任务实体
     */
    public MPSendRequestTask getByLock(Long id) {
        QueryWrapper<MPSendRequestTask> qw = new QueryWrapper<>();
        qw.eq("id", id);

        UpdateWrapper<MPSendRequestTask> uw = new UpdateWrapper<>();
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
        QueryWrapper<MPSendRequestTask> qw = new QueryWrapper<>();
        qw.eq("id", id);
        delete(qw);
    }

    /**
     * 任务执行失败
     *
     * @param entity 任务实体
     */
    public void fail(MPSendRequestTask entity) {
        UpdateWrapper<MPSendRequestTask> uw = new UpdateWrapper<>();
        uw.eq("id", entity.getId())
                .set("IsLock", false)
                .set("IsSuccess", false)
                .set("CouponResponseJson", entity.getCouponResponseJson());
        updateOne(uw);
    }

    /**
     * 根据ID验证对应任务是否还存在
     *
     * @param id 主键ID
     * @return 是否存在
     */
    public boolean existsById(Long id) {
        QueryWrapper<MPSendRequestTask> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return count(qw) > 0;
    }

    /**
     * 推送到hangfire中失败的任务批量处理
     *
     * @param ids 任务ID集合
     */
    public void pushToHfError(List<Long> ids) {
        UpdateWrapper<MPSendRequestTask> uw = new UpdateWrapper<>();
        uw.in("id", ids)
                .set("IsHFError", true)
                .setSql("PushHFCount = PushHFCount + 1");
        updateMany(uw);
    }

    /**
     * 推送到hangfire中成功的任务批量处理（将失败的任务重新更新为成功）
     *
     * @param ids 任务ID集合
     */
    public void pushToHfSuccess(List<Long> ids) {
        UpdateWrapper<MPSendRequestTask> uw = new UpdateWrapper<>();
        uw.in("id", ids).eq("IsHFError", true)
                .set("IsHFError", false)
                .setSql("PushHFCount = PushHFCount + 1");
        updateMany(uw);
    }

    /**
     * 批量新增后台发券任务
     *
     * @param sendTaskList 实体集合
     */
    public void addBatch(List<MPSendRequestTask> sendTaskList) {
        insertBatch(sendTaskList);
    }

    /**
     * 获取推送到hangfire中失败的任务列表
     *
     * @return 任务列表
     */
    public List<MPSendRequestTask> getListByHFError() {
        QueryWrapper<MPSendRequestTask> qw = new QueryWrapper<>();
        qw.eq("IsHFError", true);
        return getList(qw, 300);
    }
}
