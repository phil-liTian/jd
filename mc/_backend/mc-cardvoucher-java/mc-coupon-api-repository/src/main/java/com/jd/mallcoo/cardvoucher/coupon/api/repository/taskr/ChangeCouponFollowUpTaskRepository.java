package com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr;

import com.jd.mallcoo.cardvoucher.entity.task.ChangeCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 券变更后续流程补全任务仓储
 * 对应 C#: ChangeCouponFollowUpTaskRepositoryAsync (Mc.Coupon.API.Repository.TaskR)
 * 数据库: Coupon_Ext
 */
@Repository
public class ChangeCouponFollowUpTaskRepository extends ExtCardVoucherBaseRepository<ChangeCouponFollowUpTask, Long> {

    /**
     * 添加一条任务
     *
     * @param entity 任务实体
     */
    public void add(ChangeCouponFollowUpTask entity) {
        insert(entity);
    }
}
