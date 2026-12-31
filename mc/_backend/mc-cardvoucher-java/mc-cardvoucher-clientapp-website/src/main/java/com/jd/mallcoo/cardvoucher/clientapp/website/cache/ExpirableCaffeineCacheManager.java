package com.jd.mallcoo.cardvoucher.clientapp.website.cache;

import com.github.benmanes.caffeine.cache.Caffeine;
import org.springframework.cache.Cache;
import org.springframework.cache.CacheManager;

import java.util.Collection;
import java.util.Collections;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.TimeUnit;

/**
 * 支持动态过期时间的Caffeine缓存管理器
 *
 * @author mallcoo
 */
public class ExpirableCaffeineCacheManager implements CacheManager {

    private final ConcurrentHashMap<String, Cache> cacheMap = new ConcurrentHashMap<>();
    private final Caffeine<Object, Object> caffeine;

    /**
     * 构造函数
     *
     * @param caffeine Caffeine配置
     */
    public ExpirableCaffeineCacheManager(Caffeine<Object, Object> caffeine) {
        this.caffeine = caffeine;
    }

    /**
     * 默认构造函数，使用默认的Caffeine配置
     */
    public ExpirableCaffeineCacheManager() {
        this.caffeine = Caffeine.newBuilder()
                .initialCapacity(100)
                .maximumSize(1000)
                .expireAfterWrite(5, TimeUnit.SECONDS);
    }

    @Override
    public Cache getCache(String name) {
        return cacheMap.computeIfAbsent(name, k -> new ExpirableCaffeineCache(name, caffeine));
    }

    @Override
    public Collection<String> getCacheNames() {
        return Collections.unmodifiableSet(cacheMap.keySet());
    }

    /**
     * 动态添加缓存
     *
     * @param name 缓存名称
     */
    public void registerCache(String name) {
        cacheMap.putIfAbsent(name, new ExpirableCaffeineCache(name, caffeine));
    }

    /**
     * 获取所有缓存
     *
     * @return 缓存Map
     */
    public Map<String, Cache> getCacheMap() {
        return Collections.unmodifiableMap(cacheMap);
    }
}