package com.jd.mallcoo.tuan.common.localcache;

import java.time.Duration;
import java.time.Instant;
import java.util.concurrent.ConcurrentHashMap;
import java.util.function.Supplier;

public class InMemDataCache<TData> implements IDataCache<TData> {
    private static final Duration DEFAULT_TTL = Duration.ofMinutes(5);

    private final Duration ttl;
    private final ConcurrentHashMap<String, CacheEntry<TData>> cache = new ConcurrentHashMap<>();

    public InMemDataCache() {
        this(DEFAULT_TTL);
    }

    public InMemDataCache(Duration ttl) {
        this.ttl = ttl;
    }

    @Override
    public Duration getTtl() {
        return ttl;
    }

    @Override
    public void set(String key, TData value) {
        set(key, value, ttl);
    }

    @Override
    public void set(String key, TData value, Duration ttl) {
        Instant expirationTime = ttl.isZero() || ttl.isNegative() ? Instant.MAX : Instant.now().plus(ttl);
        CacheEntry<TData> result = new CacheEntry<>(value, expirationTime);
        cache.put(key, result);
    }

    @Override
    public TData get(String key) {
        CacheEntry<TData> entry = cache.get(key);
        if (entry == null) {
            return null;
        }

        if (entry.expirationTime().equals(Instant.MAX) || Instant.now().isBefore(entry.expirationTime())) {
            return entry.value();
        }

        cache.remove(key);
        return null;
    }

    @Override
    public void purgeExpiredEntries() {
        for (String key : cache.keySet()) {
            get(key);
        }
    }

    public TData getCache(String key, Supplier<TData> func, double seconds, boolean useCache) {
        if (!useCache) {
            return func.get();
        }
        TData res = get(key);
        if (res != null) {
            return res;
        }
        TData result = func.get();
        if (result != null) {
            set(key, result, Duration.ofSeconds((long) seconds));
        }
        return result;
    }

    public TData getCache(String key, Supplier<TData> func) {
        return getCache(key, func, 300, true);
    }
}
