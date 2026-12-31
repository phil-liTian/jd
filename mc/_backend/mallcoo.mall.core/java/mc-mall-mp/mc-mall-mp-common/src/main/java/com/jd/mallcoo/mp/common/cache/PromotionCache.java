package com.jd.mallcoo.mp.common.cache;

import org.springframework.data.redis.core.ValueOperations;
import org.springframework.stereotype.Component;

import jakarta.annotation.Resource;
import java.time.Duration;
import java.util.concurrent.TimeUnit;

/**
 * 活动缓存
 * 对应 .NET: Mc.Mall.Cache.PromotionCache
 */
@Component
public class PromotionCache {

    @Resource
    private PromotionCacheBase promotionCacheBase;
    
    /**
     * 通过 Key 获取存储的 value 值
     * @param key 【HD[YH]_PromotionID_SessionID】
     * @return 缓存值
     */
    public String get(String key) {
        try {
            ValueOperations<String, Object> ops = promotionCacheBase.opsForValue();
            Object value = ops.get(key);
            return value != null ? value.toString() : null;
        } catch (Exception e) {
            return null;
        }
    }
    
    /**
     * 判断 key 是否存在
     * @param key key
     * @return 是否存在
     */
    public Boolean isKeyExists(String key) {
        try {
            ValueOperations<String, Object> ops = promotionCacheBase.opsForValue();
            Object value = ops.get(key);
            return value != null;
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * 设置活动场次剩余数量
     * @param key key【HD[YH]_PromotionID_SessionID】
     * @param value 剩余数量
     * @param duration 有效时间
     * @return 是否成功
     */
    public Boolean set(String key, Long value, Duration duration) {
        try {
            ValueOperations<String, Object> ops = promotionCacheBase.opsForValue();
            ops.set(key, value, duration);
            return true;
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * 设置场次名额增减数量（原子操作）
     * @param key key【HD[YH]_PromotionID_SessionID】
     * @param value 增减名额
     * @return 是否成功
     */
    public Boolean increment(String key, Long value) {
        try {
            ValueOperations<String, Object> ops = promotionCacheBase.opsForValue();
            Long result = ops.increment(key, value);
            if (result != null && result < 0) {
                // 回滚
                ops.increment(key, -value);
                return false;
            }
            return true;
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * 删除 Key
     * @param key key
     * @return 是否成功
     */
    public Boolean keyDelete(String key) {
        return promotionCacheBase.getRedisTemplate().delete(key);
    }
    
    /**
     * key 如果不存在则设置，返回 false 则表示 Key 存在
     * @param key key
     * @param value 不存在时设置的库存
     * @param duration 有效时间
     * @return true 表示 key 不存在并成功设置，false 表示 key 已存在
     */
    public Boolean setIfAbsent(String key, Long value, Duration duration) {
        try {
            ValueOperations<String, Object> ops = promotionCacheBase.opsForValue();
            Boolean result = ops.setIfAbsent(key, value, duration);
            return result != null && result;
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * 原子化操作库存
     * @param key key
     * @param value 操作量
     * @return 是否成功
     */
    public Boolean setIncrement(String key, Long value) {
        return increment(key, value);
    }
}
