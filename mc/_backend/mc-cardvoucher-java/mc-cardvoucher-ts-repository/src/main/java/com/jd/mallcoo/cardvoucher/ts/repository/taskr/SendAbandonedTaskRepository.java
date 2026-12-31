package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.SendAbandonedTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 已发券删除任务仓储
 * 对应 C#: SendAbandonedTaskRepositoryAsync
 */
@Repository
public class SendAbandonedTaskRepository extends ExtCardVoucherBaseRepository<SendAbandonedTask, Long> {

    /**
     * 获取一批待处理任务
     *
     * @param limit 获取的数据条数
     * @return 任务列表
     */
    public List<SendAbandonedTask> getBatchWait(int limit) {
        QueryWrapper<SendAbandonedTask> qw = new QueryWrapper<>();
        return getList(qw, limit);
    }

    /**
     * 完成任务（删除一批指定ID的数据）
     *
     * @param ids 任务ID集合
     */
    public void finish(List<Long> ids) {
        QueryWrapper<SendAbandonedTask> qw = new QueryWrapper<>();
        qw.in("id", ids);
        delete(qw);
    }
}
