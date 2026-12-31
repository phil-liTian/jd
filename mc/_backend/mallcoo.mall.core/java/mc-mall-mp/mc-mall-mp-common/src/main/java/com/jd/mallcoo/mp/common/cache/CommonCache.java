package com.jd.mallcoo.mp.common.cache;

import com.jd.mallcoo.mp.common.enums.CommonCacheEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.Duration;
import java.util.concurrent.CompletableFuture;

/**
 * 通用缓存类
 * 对应 .NET: Mc.Common.Cache.CommonCache
 */
@Component
public class CommonCache {

    private static CommonCache instance;

    @Autowired
    private CacheBase cacheBase;

    public CommonCache() {
        instance = this;
    }

    public static CommonCache getInstance() {
        if (instance == null) {
            throw new IllegalStateException("CommonCache not initialized");
        }
        return instance;
    }

    /**
     * 设置缓存
     * @param mallId 商场ID
     * @param cacheEnum 缓存枚举
     * @param value 缓存值
     */
    public CompletableFuture<Boolean> setAsync(Long mallId, CommonCacheEnum cacheEnum, String value) {
        return CompletableFuture.supplyAsync(() -> {
            String key = buildKey(mallId, cacheEnum);
            return cacheBase.set(key, value, Duration.ofHours(24));
        });
    }

    /**
     * 设置缓存
     * @param id ID
     * @param cacheEnum 缓存枚举
     * @param value 缓存值
     */
    public CompletableFuture<Boolean> setAsync(Object id, CommonCacheEnum cacheEnum, String value) {
        return CompletableFuture.supplyAsync(() -> {
            String key = buildKey(id, cacheEnum);
            return cacheBase.set(key, value, Duration.ofHours(24));
        });
    }

    /**
     * 获取缓存
     * @param mallId 商场ID
     * @param cacheEnum 缓存枚举
     */
    public CompletableFuture<String> getAsync(Long mallId, CommonCacheEnum cacheEnum) {
        return CompletableFuture.supplyAsync(() -> {
            String key = buildKey(mallId, cacheEnum);
            return cacheBase.get(key, String.class);
        });
    }

    /**
     * 删除缓存
     * @param mallId 商场ID
     * @param cacheEnum 缓存枚举
     */
    public CompletableFuture<Boolean> deleteAsync(Long mallId, CommonCacheEnum cacheEnum) {
        return CompletableFuture.supplyAsync(() -> {
            String key = buildKey(mallId, cacheEnum);
            return cacheBase.remove(key);
        });
    }

    /**
     * 同步获取缓存
     * 对应C#: Get
     * @param mallId 商场ID
     * @param cacheEnum 缓存枚举
     * @return 缓存值
     */
    public String get(Long mallId, CommonCacheEnum cacheEnum) {
        String key = buildKey(mallId, cacheEnum);
        return cacheBase.get(key, String.class);
    }

    /**
     * 同步设置缓存
     * 对应C#: Set
     * @param mallId 商场ID
     * @param cacheEnum 缓存枚举
     * @param value 缓存值
     * @return 是否成功
     */
    public boolean set(Long mallId, CommonCacheEnum cacheEnum, String value) {
        String key = buildKey(mallId, cacheEnum);
        return cacheBase.set(key, value, Duration.ofHours(24));
    }

    /**
     * 构建缓存Key
     */
    private String buildKey(Long mallId, CommonCacheEnum cacheEnum) {
        return String.format("CommonCache:%s:%s", mallId, cacheEnum.name());
    }

    /**
     * 构建缓存Key
     */
    private String buildKey(Object id, CommonCacheEnum cacheEnum) {
        return String.format("CommonCache:%s:%s", id, cacheEnum.name());
    }
}
