package com.jd.mallcoo.mp.common.cache;

import org.springframework.stereotype.Component;

import jakarta.annotation.Resource;
import java.time.Duration;

/**
 * 维保数据缓存
 * 对应 .NET: Mc.Mall.Cache.MpIndex.MainTenanceCache
 */
@Component
public class MainTenanceCache {

    @Resource
    private CacheBase cacheBase;
    
    private static final Duration DEFAULT_EXPIRY = Duration.ofHours(4);
    
    /**
     * 异步设置缓存
     */
    public Boolean setAsync(String key, Object value) {
        return cacheBase.setAsync(key, value, DEFAULT_EXPIRY);
    }
    
    /**
     * 同步设置缓存
     */
    public Boolean set(String key, Object value) {
        return cacheBase.set(key, value, DEFAULT_EXPIRY);
    }
    
    /**
     * 异步获取缓存
     */
    public Long getAsync(String key) {
        return cacheBase.getAsync(key, Long.class);
    }
    
    /**
     * 同步获取缓存
     */
    public Long get(String key) {
        return cacheBase.get(key, Long.class);
    }
    
    /**
     * 清除缓存
     */
    public Boolean remove(String key) {
        return cacheBase.remove(key);
    }
}
