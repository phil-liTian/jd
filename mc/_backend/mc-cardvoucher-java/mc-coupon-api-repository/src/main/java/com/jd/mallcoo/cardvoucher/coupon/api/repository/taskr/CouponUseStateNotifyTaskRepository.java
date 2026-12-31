package com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr;

import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券状态变更通知任务 - 仓储
 * 对应 C#: CouponUseStateNotifyTaskRepositoryAsync (Mc.Coupon.API.Repository.TaskR)
 */
@Repository
public class CouponUseStateNotifyTaskRepository extends ExtCardVoucherBaseRepository<CouponUseStateNotifyTask, Long> {

    /**
     * 批量新增
     *
     * @param couponUseStateNotifyTasks 券状态变更通知任务实体集合
     */
    public void addBatch(List<CouponUseStateNotifyTask> couponUseStateNotifyTasks) {
        insertBatch(couponUseStateNotifyTasks);
    }
}