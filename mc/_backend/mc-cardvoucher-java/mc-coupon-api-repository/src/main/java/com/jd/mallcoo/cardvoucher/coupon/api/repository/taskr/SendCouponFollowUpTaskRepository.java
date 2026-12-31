package com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr;

import com.jd.mallcoo.cardvoucher.entity.task.SendCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 发券接口后续流程补全任务 - 仓储
 * 对应 C#: SendCouponFollowUpTaskRepositoryAsync (Mc.Coupon.API.Repository.TaskR)
 */
@Repository
public class SendCouponFollowUpTaskRepository extends ExtCardVoucherBaseRepository<SendCouponFollowUpTask, Long> {

    /**
     * 添加一条任务
     *
     * @param entity 任务实体
     */
    public void add(SendCouponFollowUpTask entity) {
        insert(entity);
    }
}
