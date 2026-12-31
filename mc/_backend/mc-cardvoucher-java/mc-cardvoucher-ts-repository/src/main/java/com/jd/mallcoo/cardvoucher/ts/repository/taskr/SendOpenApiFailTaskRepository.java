package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.SendOpenApiFailTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券状态变更通知开放平台失败任务 - 仓储
 * 对应 C#: SendOpenApiFailTaskRepository
 */
@Repository
public class SendOpenApiFailTaskRepository extends ExtCardVoucherBaseRepository<SendOpenApiFailTask, Long> {

    /**
     * 新增一条失败任务
     *
     * @param task 任务实体
     */
    public void add(SendOpenApiFailTask task) {
        insert(task);
    }

    /**
     * 获取待处理任务列表
     *
     * @param maxCount 最大执行次数（Count 小于该值才处理）
     * @param limit    获取数量
     * @return 待处理任务列表
     */
    public List<SendOpenApiFailTask> getWaitList(int maxCount, int limit) {
        QueryWrapper<SendOpenApiFailTask> qw = new QueryWrapper<>();
        qw.lt("`Count`", maxCount);
        qw.last("LIMIT " + limit);
        return getList(qw);
    }

    /**
     * 批量将任务置为结束（删除）
     *
     * @param idList 任务ID集合
     */
    public void batchFinish(List<Long> idList) {
        QueryWrapper<SendOpenApiFailTask> qw = new QueryWrapper<>();
        qw.in("id", idList);
        delete(qw);
    }

    /**
     * 将任务标记为失败，累加执行次数并记录描述
     *
     * @param id      任务ID
     * @param message 失败描述
     */
    public void fail(long id, String message) {
        UpdateWrapper<SendOpenApiFailTask> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .setSql("`Count` = `Count` + 1")
                .set("`Desc`", message)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }
}
