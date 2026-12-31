//package com.jd.mallcoo.cardvoucher.ts.service.redis;
//
//import com.jd.mallcoo.cardvoucher.taskservice.redis.CouponBaseRedis;
//import com.jd.mallcoo.cardvoucher.ts.service.core.Loger;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.data.redis.core.StringRedisTemplate;
//import org.springframework.stereotype.Component;
//
//import java.time.Duration;
//import java.util.concurrent.TimeUnit;
//import java.util.function.Supplier;
//
///**
// * 任务锁定
// * 对应 C#: Mc.CardVoucher.TaskService.Redis.TaskLockRedis
// */
//@Slf4j
//@Component
//public class TaskLockRedis extends CouponBaseRedis {
//
//    private static final Lazy<TaskLockRedis> LAZY = new Lazy<>(TaskLockRedis::new);
//
//    public static TaskLockRedis getInstance() {
//        return LAZY.get();
//    }
//
//    private TaskLockRedis() {
//    }
//
//    /**
//     * 锁定Key模板
//     */
//    private static final String LOCK_KEY_FORMAT = "Coupon_Task_{0}";
//
//    /**
//     * 锁固定值
//     */
//    private static final String LOCK_FIXED_VALUE = "1";
//
//    @Autowired
//    private StringRedisTemplate stringRedisTemplate;
//
//    @Autowired
//    private Loger loger;
//
//    /**
//     * 获取锁
//     *
//     * @param name    锁名称
//     * @param seconds 锁自动过期时间
//     * @return 是否获取成功
//     */
//    private boolean lockTake(String name, int seconds) {
//        String lockKey = getLockKey(name);
//        Boolean result = stringRedisTemplate.opsForValue()
//            .setIfAbsent(lockKey, LOCK_FIXED_VALUE, Duration.ofSeconds(seconds));
//        return Boolean.TRUE.equals(result);
//    }
//
//    /**
//     * 释放锁
//     *
//     * @param name 锁名称
//     * @return 是否释放成功
//     */
//    private boolean lockRelease(String name) {
//        String lockKey = getLockKey(name);
//        String currentValue = stringRedisTemplate.opsForValue().get(lockKey);
//        if (LOCK_FIXED_VALUE.equals(currentValue)) {
//            return Boolean.TRUE.equals(stringRedisTemplate.delete(lockKey));
//        }
//        return false;
//    }
//
//    /**
//     * 获取锁键
//     *
//     * @param name 锁名称
//     * @return 锁键
//     */
//    private String getLockKey(String name) {
//        return LOCK_KEY_FORMAT.replace("{0}", name);
//    }
//
//    /**
//     * 任务锁定执行
//     *
//     * @param name    锁名称
//     * @param seconds 锁超时时间（秒）
//     * @param job     要执行的任务
//     */
//    public void jobLock(String name, int seconds, Runnable job) {
//        boolean isLocked = lockTake(name, seconds);
//        if (!isLocked) {
//            loger.logInfo("任务 已被锁定，本次无法执行");
//            return;
//        }
//
//        try {
//            job.run();
//        } catch (Exception ex) {
//            loger.logError("任务执行失败", ex);
//        } finally {
//            lockRelease(name);
//        }
//    }
//
//    /**
//     * 延迟加载帮助类
//     */
//    private static class Lazy<T> {
//        private volatile T instance;
//        private final Supplier<T> supplier;
//
//        Lazy(Supplier<T> supplier) {
//            this.supplier = supplier;
//        }
//
//        T get() {
//            if (instance == null) {
//                synchronized (this) {
//                    if (instance == null) {
//                        instance = supplier.get();
//                    }
//                }
//            }
//            return instance;
//        }
//    }
//}
