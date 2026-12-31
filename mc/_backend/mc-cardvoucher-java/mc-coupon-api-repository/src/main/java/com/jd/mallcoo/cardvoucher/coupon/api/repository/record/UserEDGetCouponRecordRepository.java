package com.jd.mallcoo.cardvoucher.coupon.api.repository.record;

import com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper.UserEDGetCouponRecordMapper;
import com.jd.mallcoo.cardvoucher.entity.info.UserEDGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 每人每日领取记录仓储
 * 对应 C#: UserEDGetCouponRecordRepository (Mc.Coupon.API.Repository.Record)
 */
@Repository
public class UserEDGetCouponRecordRepository extends ExtCardVoucherBaseRepository<UserEDGetCouponRecord, Long> {

    private final UserEDGetCouponRecordMapper mapper;

    public UserEDGetCouponRecordRepository(UserEDGetCouponRecordMapper mapper) {
        this.mapper = mapper;
    }

    public UserEDGetCouponRecord addGetCount(long picmid, long uid, long day, int maxCount, boolean infinite) {
        mapper.insertIgnore(picmid, uid, day);
        if (mapper.increment(picmid, uid, day, maxCount, infinite) != 1) {
            return null;
        }
        return new UserEDGetCouponRecord().setPicmID(picmid).setUid(uid).setGetTimeCount(day);
    }

    /**
     * 重置每日统计数量(-1操作)
     */
    public void reduceGetCount(long picmid, long uid, long day, int count) {
        mapper.decrement(picmid, uid, day, Math.absExact(count));
    }
}
