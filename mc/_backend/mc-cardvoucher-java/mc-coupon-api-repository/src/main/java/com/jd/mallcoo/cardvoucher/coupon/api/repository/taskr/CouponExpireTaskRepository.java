package com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr;

import com.jd.mallcoo.cardvoucher.entity.task.CouponExpireTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 卡券过期任务仓储
 * 对应 C#: CouponExpireTaskRepository (Mc.Coupon.API.Repository.TaskR)
 * 数据库: Coupon_Ext
 */
@Repository
public class CouponExpireTaskRepository extends ExtCardVoucherBaseRepository<CouponExpireTask, Long> {

    /**
     * 批量新增
     *
     * @param couponExpireTasks 过期任务集合
     */
    public void addBatch(List<CouponExpireTask> couponExpireTasks) {
        insertBatch(couponExpireTasks);
    }
}
