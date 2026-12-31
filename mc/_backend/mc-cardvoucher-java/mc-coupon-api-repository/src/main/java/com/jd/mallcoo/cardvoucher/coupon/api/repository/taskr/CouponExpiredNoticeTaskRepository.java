package com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr;

import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 卡券过期后通知任务仓储
 * 对应 C#: CouponExpiredNoticeTaskRepositoryAsync (Mc.Coupon.API.Repository.TaskR)
 * 数据库: Coupon_Ext
 */
@Repository
public class CouponExpiredNoticeTaskRepository extends ExtCardVoucherBaseRepository<CouponExpiredNoticeTask, Long> {
}
