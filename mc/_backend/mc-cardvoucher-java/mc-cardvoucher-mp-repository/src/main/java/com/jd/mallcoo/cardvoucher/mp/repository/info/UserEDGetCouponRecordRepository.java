package com.jd.mallcoo.cardvoucher.mp.repository.info;

import com.jd.mallcoo.cardvoucher.entity.info.UserEDGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 每人每日领取记录 - 异步仓储
 * 对应 C#: UserEDGetCouponRecordRepository
 */
@Repository
public class UserEDGetCouponRecordRepository extends ExtCardVoucherBaseRepository<UserEDGetCouponRecord, Long> {
}
