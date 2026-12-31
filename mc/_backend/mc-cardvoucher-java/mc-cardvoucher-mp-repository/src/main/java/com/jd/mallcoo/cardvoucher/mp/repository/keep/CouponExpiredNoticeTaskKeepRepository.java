package com.jd.mallcoo.cardvoucher.mp.repository.keep;

import com.jd.mallcoo.cardvoucher.entity.keep.CouponExpiredNoticeTaskKeep;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 券过期后通知相关业务系统任务 - 留存 - 异步仓储
 * 对应 C#: CouponExpiredNoticeTask_KeepRepositoryAsync
 */
@Repository
public class CouponExpiredNoticeTaskKeepRepository extends ExtCardVoucherBaseRepository<CouponExpiredNoticeTaskKeep, Long> {
}
