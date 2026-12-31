package com.jd.mallcoo.cardvoucher.mp.service.redis;

import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

/**
 * 券模板Redis
 * 对应 C#: CardVoucherRule_Redis (Mc.CardVoucher.MP.Service.Redis)
 */
@Service
public class CardVoucherRuleRedis {

    @Autowired
    private RedissonClient redissonClient;

    /**
     * 主键模板（{0}：GroupID/MallID/ShopID）
     */
    private static final String LOCKED_KEY_FORMAT = "Rule_No_%s";

    /**
     * 模板编辑/审核/删除锁（{0}：RuleNo）
     */
    private static final String MODIFY_LOCK_KEY_FORMAT = "Rule_Modify_%s";

    /**
     * 锁的过期时间（秒）
     */
    private static final long LOCK_EXPIRE_SECONDS = 10;

    /**
     * 锁定 指定主体在创建券模板时的券模板编号生成操作
     *
     * @param mainBodyID 主体ID（GroupID/MallID/ShopID）
     * @return 是否锁定成功
     */
    public boolean lockeTake(long mainBodyID) {
        String lockKey = getLockKey(mainBodyID);
        return tryAcquireLock(lockKey);
    }

    /**
     * 按 RuleNo 锁定模板编辑/审核/删除操作
     *
     * @param ruleNo 模板编号
     * @return 是否锁定成功
     */
    public boolean tryLockByRuleNo(String ruleNo) {
        String lockKey = String.format(MODIFY_LOCK_KEY_FORMAT, ruleNo);
        return tryAcquireLock(lockKey);
    }

    /**
     * 解除 指定主体在创建券模板时的券模板编号生成操作
     *
     * @param mainBodyID 主体ID（GroupID/MallID/ShopID）
     * @return 是否解锁成功
     */
    public boolean lockRelease(long mainBodyID) {
        String lockKey = getLockKey(mainBodyID);
        return releaseLock(lockKey);
    }

    /**
     * 按 RuleNo 释放模板编辑/审核/删除锁
     *
     * @param ruleNo 模板编号
     * @return 是否解锁成功
     */
    public boolean unlockByRuleNo(String ruleNo) {
        String lockKey = String.format(MODIFY_LOCK_KEY_FORMAT, ruleNo);
        return releaseLock(lockKey);
    }

    /**
     * 按完整 lockKey 尝试获取锁（供 AOP 使用）
     *
     * @param lockKey 完整锁键
     * @return 是否锁定成功
     */
    public boolean tryLockByRawKey(String lockKey) {
        return tryAcquireLock(lockKey);
    }

    /**
     * 按完整 lockKey 释放锁（供 AOP 使用）
     *
     * @param lockKey 完整锁键
     * @return 是否解锁成功
     */
    public boolean unlockByRawKey(String lockKey) {
        return releaseLock(lockKey);
    }

    /**
     * 尝试获取锁
     */
    private boolean tryAcquireLock(String lockKey) {
        RLock lock = redissonClient.getLock(lockKey);
        try {
            return lock.tryLock(0, LOCK_EXPIRE_SECONDS, TimeUnit.SECONDS);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return false;
        }
    }

    /**
     * 释放锁
     */
    private boolean releaseLock(String lockKey) {
        RLock lock = redissonClient.getLock(lockKey);
        try {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
                return true;
            }
            return false;
        } catch (Exception e) {
            return false;
        }
    }

    /**
     * 获取锁主键
     *
     * @param mainBodyID 主体ID（GroupID/MallID/ShopID）
     * @return 锁主键
     */
    private String getLockKey(long mainBodyID) {
        return String.format(LOCKED_KEY_FORMAT, mainBodyID);
    }
}