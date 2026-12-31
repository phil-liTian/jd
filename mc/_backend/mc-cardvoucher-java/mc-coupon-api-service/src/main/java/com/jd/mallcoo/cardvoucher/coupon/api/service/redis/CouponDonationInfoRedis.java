package com.jd.mallcoo.cardvoucher.coupon.api.service.redis;

import org.springframework.stereotype.Component;

import java.util.concurrent.TimeUnit;

/**
 * 券转赠信息Redis锁
 * 对应 C#: Mc.Coupon.API.Service.Redis.CouponDonationInfo_Redis
 *
 * 提供券转赠操作的分布式锁功能
 */
@Component
public class CouponDonationInfoRedis extends CardVoucherBaseRedis {

    /**
     * 主键模板（{0}：UserID，{1}：CouponID）
     */
    private static final String LOCKED_KEY_FORMAT = "Coupon_Donation_%d_%d";

    /**
     * 主键过期时间（30秒）
     */
    private static final long EXPIRE_SECONDS = 30;

    /**
     * 获取锁键
     *
     * @param userID   用户ID
     * @param couponID 券ID
     * @return 锁键
     */
    private String getLockKey(long userID, long couponID) {
        return String.format(LOCKED_KEY_FORMAT, userID, couponID);
    }

    /**
     * 锁定用户对指定券的创建转赠操作
     *
     * @param userID   用户ID
     * @param couponID 券ID
     * @return 是否锁定成功
     */
    public boolean lockTake(long userID, long couponID) {
        String lockKey = getLockKey(userID, couponID);
        return tryLock(lockKey, 0, EXPIRE_SECONDS, TimeUnit.SECONDS);
    }

    /**
     * 解锁用户对指定券的创建转赠操作
     *
     * @param userID   用户ID
     * @param couponID 券ID
     * @return 是否解锁成功
     */
    public boolean lockRelease(long userID, long couponID) {
        String lockKey = getLockKey(userID, couponID);
        return releaseLock(lockKey);
    }
}
