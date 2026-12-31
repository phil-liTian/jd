package com.jd.mallcoo.cardvoucher.coupon.api.repository.record;

import com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper.UserGetCouponRecordMapper;
import com.jd.mallcoo.cardvoucher.entity.info.UserGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 用户领取券记录仓储
 * 对应 C#: UserGetCouponRecordRepositoryAsync (Mc.Coupon.API.Repository)
 */
@Repository
public class UserGetCouponRecordRepository extends ExtCardVoucherBaseRepository<UserGetCouponRecord, Long> {

    private final UserGetCouponRecordMapper mapper;

    public UserGetCouponRecordRepository(UserGetCouponRecordMapper mapper) {
        this.mapper = mapper;
    }

    public UserGetCouponRecord updateUserGetCount(long uid, long picmid, int maxCount, boolean infinite) {
        mapper.insertIgnore(picmid, uid);
        if (mapper.increment(picmid, uid, maxCount, infinite) != 1) {
            return null;
        }
        return new UserGetCouponRecord().setPicmID(picmid).setUid(uid);
    }

    /**
     * 重置每日统计数量(-1操作)
     */
    public void restoreCount(long picmid, long uid, int count) {
        mapper.decrement(picmid, uid, Math.absExact(count));
    }
}
