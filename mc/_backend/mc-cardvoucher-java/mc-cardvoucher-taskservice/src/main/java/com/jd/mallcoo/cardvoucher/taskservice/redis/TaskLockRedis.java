package com.jd.mallcoo.cardvoucher.taskservice.redis;

import org.redisson.api.RLock;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import java.util.concurrent.TimeUnit;

@Component
public class TaskLockRedis extends CouponBaseRedis {

    private static final Logger logger = LoggerFactory.getLogger(TaskLockRedis.class);


    private static final String LOCK_KEY_FORMAT = "Coupon_Task_%s";

    private boolean lockTake(String name, int seconds) {
        String lockKey = getLockKey(name);
        RLock lock = redissonClient.getLock(lockKey);
        try {
            return lock.tryLock(0, seconds, TimeUnit.SECONDS);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return false;
        }
    }

    private boolean lockRelease(String name) {
        String lockKey = getLockKey(name);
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

    private String getLockKey(String name) {
        return String.format(LOCK_KEY_FORMAT, name);
    }

    public void jobLock(String name, int seconds, Runnable job) {
        boolean isLocked = lockTake(name, seconds);
        if (!isLocked) {
            logger.info("任务 {} 已被锁定，本次无法执行", name);
            return;
        }

        try {
            job.run();
        } catch (Exception ex) {
            logger.error("任务执行失败", ex);
        } finally {
            lockRelease(name);
        }
    }
}