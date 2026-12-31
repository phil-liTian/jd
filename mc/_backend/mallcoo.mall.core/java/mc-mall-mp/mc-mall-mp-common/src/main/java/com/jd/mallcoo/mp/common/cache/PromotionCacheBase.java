package com.jd.mallcoo.mp.common.cache;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.data.redis.core.ValueOperations;
import org.springframework.data.redis.serializer.GenericJackson2JsonRedisSerializer;
import org.springframework.data.redis.serializer.StringRedisSerializer;
import org.springframework.stereotype.Component;

import jakarta.annotation.PostConstruct;
import jakarta.annotation.Resource;
import java.time.Duration;

/**
 * 活动缓存基础类
 * 对应 .NET: Mc.Mall.Cache.PromotionCacheBase
 */
@Component
public class PromotionCacheBase {

    @Resource
    private RedisTemplate<String, Object> redisTemplatePromotion;
    
    @Value("${cache.promotion.database:0}")
    private int database;
    
    private ValueOperations<String, Object> valueOps;
    
    @PostConstruct
    public void init() {
        // 配置序列化器 - 使用 JSON 序列化
        redisTemplatePromotion.setKeySerializer(new StringRedisSerializer());
        redisTemplatePromotion.setValueSerializer(new GenericJackson2JsonRedisSerializer());
        redisTemplatePromotion.setHashKeySerializer(new StringRedisSerializer());
        redisTemplatePromotion.setHashValueSerializer(new GenericJackson2JsonRedisSerializer());
        redisTemplatePromotion.afterPropertiesSet();
        
        valueOps = redisTemplatePromotion.opsForValue();
    }
    
    /**
     * 获取 Redis 操作对象
     */
    public ValueOperations<String, Object> opsForValue() {
        return valueOps;
    }
    
    /**
     * 获取原始 RedisTemplate 操作
     */
    public RedisTemplate<String, Object> getRedisTemplate() {
        return redisTemplatePromotion;
    }
    
    /**
     * 异步设置缓存
     */
    public <T> Boolean setAsync(String key, T value, Duration duration) {
        try {
            valueOps.set(key, value, duration);
            return true;
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * 同步设置缓存
     */
    public <T> Boolean set(String key, T value, Duration duration) {
        try {
            valueOps.set(key, value, duration);
            return true;
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * 异步获取缓存
     */
    @SuppressWarnings("unchecked")
    public <T> T getAsync(String key, Class<T> clazz) {
        try {
            Object value = valueOps.get(key);
            if (value == null) {
                return null;
            }
            if (clazz.isInstance(value)) {
                return (T) value;
            }
            return null;
        } catch (Exception e) {
            return null;
        }
    }
    
    /**
     * 同步获取缓存
     */
    @SuppressWarnings("unchecked")
    public <T> T get(String key, Class<T> clazz) {
        try {
            Object value = valueOps.get(key);
            if (value == null) {
                return null;
            }
            if (clazz.isInstance(value)) {
                return (T) value;
            }
            return null;
        } catch (Exception e) {
            return null;
        }
    }
    
    /**
     * 删除缓存
     */
    public Boolean remove(String key) {
        try {
            return redisTemplatePromotion.delete(key);
        } catch (Exception e) {
            return false;
        }
    }
}
