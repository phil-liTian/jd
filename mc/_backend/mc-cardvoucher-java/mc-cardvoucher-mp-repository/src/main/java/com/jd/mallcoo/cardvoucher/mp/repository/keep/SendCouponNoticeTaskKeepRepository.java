package com.jd.mallcoo.cardvoucher.mp.repository.keep;

import com.jd.mallcoo.cardvoucher.entity.keep.SendCouponNoticeTaskKeep;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 领券通知任务 - 留存 - 异步仓储
 * 对应 C#: SendCouponNoticeTask_KeepRepositoryAsync
 */
@Repository
public class SendCouponNoticeTaskKeepRepository extends ExtCardVoucherBaseRepository<SendCouponNoticeTaskKeep, Long> {
}
