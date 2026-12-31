package com.jd.mallcoo.mp.common.cache;

import org.springframework.stereotype.Component;

import jakarta.annotation.Resource;
import java.time.Duration;

/**
 * 待办事项数量缓存
 * 对应 .NET: Mc.Mall.Cache.MpIndex.WaitTodoCountCache
 */
@Component
public class WaitTodoCountCache {

    @Resource
    private CacheBase cacheBase;
    
    private static final Duration DEFAULT_EXPIRY = Duration.ofMinutes(5);
    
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
     * 异步获取缓存 (long类型)
     */
    public Long getAsync(String key) {
        return cacheBase.getAsync(key, Long.class);
    }
    
    /**
     * 异步获取缓存 (String类型)
     */
    public String getStringAsync(String key) {
        return cacheBase.getAsync(key, String.class);
    }
    
    /**
     * 同步获取缓存 (long类型)
     */
    public Long get(String key) {
        return cacheBase.get(key, Long.class);
    }
}
