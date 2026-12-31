package com.jd.mallcoo.mp.common.cache;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.data.redis.core.ValueOperations;
import org.springframework.data.redis.serializer.GenericJackson2JsonRedisSerializer;
import org.springframework.data.redis.serializer.StringRedisSerializer;
import org.springframework.stereotype.Component;

import jakarta.annotation.PostConstruct;
import jakarta.annotation.Resource;
import java.time.Duration;
import java.util.concurrent.TimeUnit;

/**
 * 缓存基础类
 * 对应 .NET: Mc.Mall.Cache.CacheBase
 */
@Component
public class CacheBase {

    @Resource
    private RedisTemplate<String, Object> redisTemplate;
    
    @Value("${cache.home.database:0}")
    private int database;
    
    private ValueOperations<String, Object> valueOps;
    
    @PostConstruct
    public void init() {
        // 配置序列化器
        redisTemplate.setKeySerializer(new StringRedisSerializer());
        redisTemplate.setValueSerializer(new GenericJackson2JsonRedisSerializer());
        redisTemplate.setHashKeySerializer(new StringRedisSerializer());
        redisTemplate.setHashValueSerializer(new GenericJackson2JsonRedisSerializer());
        redisTemplate.afterPropertiesSet();
        
        valueOps = redisTemplate.opsForValue();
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
            // 尝试反序列化
            ObjectMapper mapper = new ObjectMapper();
            mapper.registerModule(new JavaTimeModule());
            return mapper.convertValue(value, clazz);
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
            // 尝试反序列化
            ObjectMapper mapper = new ObjectMapper();
            mapper.registerModule(new JavaTimeModule());
            return mapper.convertValue(value, clazz);
        } catch (Exception e) {
            return null;
        }
    }
    
    /**
     * 删除缓存
     */
    public Boolean remove(String key) {
        try {
            return redisTemplate.delete(key);
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * 获取原始 RedisTemplate 操作
     */
    public RedisTemplate<String, Object> getRedisTemplate() {
        return redisTemplate;
    }
}
