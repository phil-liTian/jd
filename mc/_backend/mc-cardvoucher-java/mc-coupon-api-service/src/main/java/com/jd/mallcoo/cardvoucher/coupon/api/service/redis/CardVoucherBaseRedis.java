package com.jd.mallcoo.cardvoucher.coupon.api.service.redis;

import org.redisson.api.RBucket;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.concurrent.TimeUnit;

/**
 * 卡券Redis基类
 * 对应 C#: Mc.Coupon.API.Service.Redis.CardVoucherBase_Redis
 *
 * 提供Redis基础操作封装，使用RedissonClient实现
 */
@Component
public class CardVoucherBaseRedis {

    protected static final String CONNECTION_NAME = "RedisDB_Coupon";

    @Autowired(required = false)
    protected RedissonClient redissonClient;

    /**
     * 获取RedissonClient实例
     *
     * @return RedissonClient
     */
    protected RedissonClient getRedissonClient() {
        return redissonClient;
    }

    /**
     * 设置键值对（带过期时间）
     *
     * @param key     键
     * @param value   值
     * @param timeout 过期时间
     * @param unit    时间单位
     */
    protected void set(String key, Object value, long timeout, TimeUnit unit) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        bucket.set(value, timeout, unit);
    }

    /**
     * 设置键值对
     *
     * @param key   键
     * @param value 值
     */
    protected void set(String key, Object value) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        bucket.set(value);
    }

    /**
     * 获取值
     *
     * @param key 键
     * @return 值
     */
    protected Object get(String key) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        return bucket.get();
    }

    /**
     * 删除键
     *
     * @param key 键
     * @return 是否成功
     */
    protected boolean delete(String key) {
        return redissonClient.getBucket(key).delete();
    }

    /**
     * 判断key是否存在
     *
     * @param key 键
     * @return true:存在 false:不存在
     */
    protected boolean hasKey(String key) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        return bucket.isExists();
    }

    /**
     * 设置过期时间
     *
     * @param key     键
     * @param timeout 过期时间
     * @param unit    时间单位
     * @return true:设置成功 false:设置失败
     */
    protected boolean expire(String key, long timeout, TimeUnit unit) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        return bucket.expire(timeout, unit);
    }

    /**
     * 获取分布式锁
     *
     * @param lockKey   锁键
     * @param waitTime  等待获取锁的时间
     * @param leaseTime 锁自动释放时间
     * @param unit      时间单位
     * @return 是否获取成功
     */
    protected boolean tryLock(String lockKey, long waitTime, long leaseTime, TimeUnit unit) {
        RLock lock = redissonClient.getLock(lockKey);
        try {
            return lock.tryLock(waitTime, leaseTime, unit);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return false;
        }
    }

    /**
     * 释放分布式锁
     *
     * @param lockKey 锁键
     * @return 是否释放成功
     */
    protected boolean releaseLock(String lockKey) {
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
}
