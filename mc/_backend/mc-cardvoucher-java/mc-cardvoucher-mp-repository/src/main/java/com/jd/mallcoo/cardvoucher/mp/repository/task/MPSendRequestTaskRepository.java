package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.MPSendRequestTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 后台发券调用发券接口请求任务表 - 仓储
 * 对应 C#: MPSendRequestTaskRepositoryAsync
 */
@Repository
public class MPSendRequestTaskRepository extends ExtCardVoucherBaseRepository<MPSendRequestTask, Long> {

    /**
     * 批量新增后台发券任务
     *
     * @param sendTaskList 实体集合
     */
    public void addBatch(List<MPSendRequestTask> sendTaskList) {
        insertBatch(sendTaskList);
    }

    /**
     * 推送到hangfire中失败的任务批量处理
     *
     * @param ids 任务ID集合
     */
    public void pushToHFError(List<Long> ids) {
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
    public void pushToHFSuccess(List<Long> ids) {
        UpdateWrapper<MPSendRequestTask> uw = new UpdateWrapper<>();
        uw.in("id", ids).eq("IsHFError", true)
                .set("IsHFError", false)
                .setSql("PushHFCount = PushHFCount + 1");
        updateMany(uw);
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
