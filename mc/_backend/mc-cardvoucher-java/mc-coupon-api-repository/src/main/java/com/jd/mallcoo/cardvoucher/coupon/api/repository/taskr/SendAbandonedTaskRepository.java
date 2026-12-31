package com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr;

import com.jd.mallcoo.cardvoucher.entity.task.SendAbandonedTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 已发券删除任务 仓储
 * 对应 C#: SendAbandonedTaskRepositoryAsync (Mc.Coupon.API.Repository.TaskR)
 */
@Repository
public class SendAbandonedTaskRepository extends ExtCardVoucherBaseRepository<SendAbandonedTask, Long> {

    /**
     * 新增一条数据
     *
     * @param entity 任务实体
     */
    public void add(SendAbandonedTask entity) {
        insert(entity);
    }
}
