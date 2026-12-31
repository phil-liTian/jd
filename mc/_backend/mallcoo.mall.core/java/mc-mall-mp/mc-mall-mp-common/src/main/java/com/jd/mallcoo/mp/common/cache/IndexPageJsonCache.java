package com.jd.mallcoo.mp.common.cache;

import org.springframework.stereotype.Component;

import jakarta.annotation.Resource;
import java.time.Duration;

/**
 * 首页 JSON 缓存
 * 对应 .NET: Mc.Mall.Cache.IndexPageJsonCache
 */
@Component
public class IndexPageJsonCache {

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
     * 异步设置缓存（带指定key）
     */
    public <T> Boolean setAsync(String key, T value, Duration expiry) {
        return cacheBase.setAsync(key, value, expiry != null ? expiry : DEFAULT_EXPIRY);
    }
    
    /**
     * 获取商场列表 JSON
     */
    public String getMallListJson(String key) {
        return cacheBase.getAsync(key, String.class);
    }
    
    /**
     * 设置商场列表 JSON
     */
    public Boolean setMallListJson(String mallJson, String key) {
        return cacheBase.setAsync(key, mallJson, DEFAULT_EXPIRY);
    }
    
    /**
     * 设置商场主题色 JSON
     */
    public Boolean setMallThemeJson(String themeJson, String key, Duration effectSpan) {
        return cacheBase.setAsync(key, themeJson, effectSpan != null ? effectSpan : DEFAULT_EXPIRY);
    }
    
    /**
     * 获取主题（异步）
     */
    public String getThemeAsync(String key) {
        return cacheBase.getAsync(key, String.class);
    }
    
    /**
     * 获取默认过期时间
     */
    public Duration getDefaultExpiry() {
        return DEFAULT_EXPIRY;
    }
}
