package com.jd.mallcoo.cardvoucher.mp.service.redis;

import org.redisson.api.RBucket;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

/**
 * Redis缓存客户端基类
 * 对应 C#: Mc.CardVoucher.MP.Service.Redis.CardVoucherBase_Redis
 *
 * 注意：Java中使用RedissonClient替代C#中的Raven.CacheClient
 */
@Service
public class CardVoucherBaseRedis {

    protected static final String CONNECTION_NAME = "RedisDB_Coupon";

    @Autowired(required = false)
    private RedissonClient redissonClient;

    /**
     * 设置缓存
     *
     * @param key   键
     * @param value 值
     */
    public void set(String key, Object value) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        bucket.set(value);
    }

    /**
     * 设置缓存（带过期时间）
     *
     * @param key     键
     * @param value   值
     * @param timeout 过期时间（秒）
     */
    public void set(String key, Object value, long timeout) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        bucket.set(value, timeout, TimeUnit.SECONDS);
    }

    /**
     * 获取缓存
     *
     * @param key 键
     * @return 值
     */
    public Object get(String key) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        return bucket.get();
    }

    /**
     * 删除缓存
     *
     * @param key 键
     */
    public void delete(String key) {
        redissonClient.getBucket(key).delete();
    }

    /**
     * 判断key是否存在
     *
     * @param key 键
     * @return true:存在 false:不存在
     */
    public boolean hasKey(String key) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        return bucket.isExists();
    }

    /**
     * 设置过期时间
     *
     * @param key     键
     * @param timeout 过期时间（秒）
     * @return true:设置成功 false:设置失败
     */
    public boolean expire(String key, long timeout) {
        RBucket<Object> bucket = redissonClient.getBucket(key);
        return bucket.expire(timeout, TimeUnit.SECONDS);
    }
}
