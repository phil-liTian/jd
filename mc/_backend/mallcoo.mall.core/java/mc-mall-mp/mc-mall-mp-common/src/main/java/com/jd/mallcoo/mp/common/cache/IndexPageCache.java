package com.jd.mallcoo.mp.common.cache;

import org.springframework.stereotype.Component;

import jakarta.annotation.Resource;
import java.time.Duration;

/**
 * 首页缓存
 * 对应 .NET: Mc.Mall.Cache.IndexPageCache
 */
@Component
public class IndexPageCache {

    @Resource
    private CacheBase cacheBase;
    
    private static final Duration DEFAULT_EXPIRY = Duration.ofHours(24 * 30);
    
    /**
     * 异步设置缓存
     */
    public <T> Boolean setAsync(String key, T value) {
        return cacheBase.setAsync(key, value, DEFAULT_EXPIRY);
    }
    
    /**
     * 同步设置缓存
     */
    public <T> Boolean set(String key, T value) {
        return cacheBase.set(key, value, DEFAULT_EXPIRY);
    }
    
    /**
     * 异步获取缓存
     */
    public <T> T getAsync(String key, Class<T> clazz) {
        return cacheBase.getAsync(key, clazz);
    }
    
    /**
     * 同步获取缓存
     */
    public <T> T get(String key, Class<T> clazz) {
        return cacheBase.get(key, clazz);
    }
    
    /**
     * 删除缓存
     */
    public Boolean delCache(String key) {
        try {
            return cacheBase.remove(key);
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * 获取默认过期时间
     */
    public Duration getDefaultExpiry() {
        return DEFAULT_EXPIRY;
    }
}
