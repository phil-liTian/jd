package com.jd.mallcoo.mp.common.cache;

import org.springframework.data.redis.core.ValueOperations;
import org.springframework.stereotype.Component;

import jakarta.annotation.Resource;
import java.time.Duration;
import java.util.concurrent.TimeUnit;

/**
 * 老的页面主题缓存（使用 CacheThemeBase）
 * 对应 .NET: Mc.Mall.Cache.PageThemeCache.PageThemeOldCache
 */
@Component
public class PageThemeOldCache {

    @Resource
    private CacheThemeBase cacheThemeBase;
    
    private static final Duration DEFAULT_EXPIRY = Duration.ofHours(24 * 1);
    
    /**
     * 异步设置缓存
     */
    public <T> Boolean setAsync(String key, T value) {
        return cacheThemeBase.setAsync(key, value, DEFAULT_EXPIRY);
    }
    
    /**
     * 同步设置缓存
     */
    public <T> Boolean set(String key, T value) {
        return cacheThemeBase.set(key, value, DEFAULT_EXPIRY);
    }
    
    /**
     * 获取默认过期时间
     */
    public Duration getDefaultExpiry() {
        return DEFAULT_EXPIRY;
    }
}
