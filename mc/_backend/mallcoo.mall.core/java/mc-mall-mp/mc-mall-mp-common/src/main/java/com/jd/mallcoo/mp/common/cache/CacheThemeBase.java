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
 * 主题缓存基础类
 * 对应 .NET: Mc.Mall.Cache.CacheThemeBase
 */
@Component
public class CacheThemeBase {

    @Resource
    private RedisTemplate<String, Object> redisTemplateTheme;
    
    @Value("${cache.theme.database:0}")
    private int database;
    
    private ValueOperations<String, Object> valueOps;
    
    @PostConstruct
    public void init() {
        // 配置序列化器 - 使用 MessagePack 风格的二进制序列化
        redisTemplateTheme.setKeySerializer(new StringRedisSerializer());
        redisTemplateTheme.setValueSerializer(new GenericJackson2JsonRedisSerializer());
        redisTemplateTheme.setHashKeySerializer(new StringRedisSerializer());
        redisTemplateTheme.setHashValueSerializer(new GenericJackson2JsonRedisSerializer());
        redisTemplateTheme.afterPropertiesSet();
        
        valueOps = redisTemplateTheme.opsForValue();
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
            return redisTemplateTheme.delete(key);
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * 获取原始 RedisTemplate 操作
     */
    public RedisTemplate<String, Object> getRedisTemplate() {
        return redisTemplateTheme;
    }
}
