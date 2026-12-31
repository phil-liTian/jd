package com.jd.mallcoo.cardvoucher.clientapp.website.cache;

import com.github.benmanes.caffeine.cache.Cache;
import com.github.benmanes.caffeine.cache.Caffeine;
import org.springframework.cache.support.SimpleValueWrapper;

import java.time.Duration;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.concurrent.Callable;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 支持动态过期时间的Caffeine缓存实现
 *
 * @author mallcoo
 */
public class ExpirableCaffeineCache implements org.springframework.cache.Cache {

    private final String name;
    private final Cache<Object, Object> cache;
    private final ConcurrentHashMap<Object, LocalDateTime> expireTimeMap;

    public ExpirableCaffeineCache(String name, Caffeine<Object, Object> caffeine) {
        this.name = name;
        this.cache = caffeine.build();
        this.expireTimeMap = new ConcurrentHashMap<>();
    }

    public ExpirableCaffeineCache(String name, Cache<Object, Object> cache) {
        this.name = name;
        this.cache = cache;
        this.expireTimeMap = new ConcurrentHashMap<>();
    }

    @Override
    public String getName() {
        return name;
    }

    @Override
    public Object getNativeCache() {
        return cache;
    }

    @Override
    public ValueWrapper get(Object key) {
        Object value = cache.getIfPresent(key);
        if (value == null) {
            return null;
        }

        // 检查是否过期
        LocalDateTime expireTime = expireTimeMap.get(key);
        if (expireTime != null && LocalDateTime.now().isAfter(expireTime)) {
            cache.invalidate(key);
            expireTimeMap.remove(key);
            return null;
        }

        return () -> value;
    }

    @Override
    public <T> T get(Object key, Class<T> type) {
        ValueWrapper wrapper = get(key);
        return wrapper != null ? (T) wrapper.get() : null;
    }

    @Override
    public <T> T get(Object key, Callable<T> valueLoader) {
        Object value = cache.get(key, k -> {
            try {
                return valueLoader.call();
            } catch (Exception e) {
                throw new ValueRetrievalException(key, valueLoader, e);
            }
        });

        // 检查是否过期
        LocalDateTime expireTime = expireTimeMap.get(key);
        if (expireTime != null && LocalDateTime.now().isAfter(expireTime)) {
            cache.invalidate(key);
            expireTimeMap.remove(key);
            try {
                return valueLoader.call();
            } catch (Exception e) {
                throw new ValueRetrievalException(key, valueLoader, e);
            }
        }

        return (T) value;
    }

    @Override
    public void put(Object key, Object value) {
        cache.put(key, value);
    }

    /**
     * 带过期时间的put方法
     *
     * @param key        缓存key
     * @param value      缓存value
     * @param expireTime 过期时间
     */
    public void put(Object key, Object value, LocalDateTime expireTime) {
        cache.put(key, value);
        if (expireTime != null) {
            expireTimeMap.put(key, expireTime);
        }
    }

    /**
     * 带过期时间的put方法
     *
     * @param key     缓存key
     * @param value   缓存value
     * @param seconds 过期秒数
     */
    public void put(Object key, Object value, long seconds) {
        cache.put(key, value);
        if (seconds > 0) {
            LocalDateTime expireTime = LocalDateTime.now().plusSeconds(seconds);
            expireTimeMap.put(key, expireTime);
        }
    }

    @Override
    public ValueWrapper putIfAbsent(Object key, Object value) {
        Object existing = cache.getIfPresent(key);
        if (existing == null) {
            cache.put(key, value);
            return null;
        }
        return new SimpleValueWrapper(existing);
    }

    /**
     * 带过期时间的putIfAbsent方法
     *
     * @param key        缓存key
     * @param value      缓存value
     * @param expireTime 过期时间
     * @return 如果key已存在，返回对应的ValueWrapper；否则返回null
     */
    public ValueWrapper putIfAbsent(Object key, Object value, LocalDateTime expireTime) {
        Object existing = cache.getIfPresent(key);
        if (existing == null) {
            cache.put(key, value);
            if (expireTime != null) {
                expireTimeMap.put(key, expireTime);
            }
            return null;
        }
        return new SimpleValueWrapper(existing);
    }

    @Override
    public void evict(Object key) {
        cache.invalidate(key);
        expireTimeMap.remove(key);
    }

    @Override
    public void clear() {
        cache.invalidateAll();
        expireTimeMap.clear();
    }
}