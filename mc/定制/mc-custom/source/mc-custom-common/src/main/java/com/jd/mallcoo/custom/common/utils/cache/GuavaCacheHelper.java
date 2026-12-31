package com.jd.mallcoo.custom.common.utils.cache;

import com.google.common.cache.Cache;
import com.google.common.cache.CacheBuilder;

import java.time.Duration;
import java.util.Optional;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.ConcurrentMap;
import java.util.concurrent.ExecutionException;
import java.util.function.Function;

/**
 * 基于 Guava {@link Cache} 的本地缓存通用 Helper（项目已引入 guava，复用即可，避免新增依赖）。
 * <p>
 * 设计要点：
 * <ul>
 *     <li>按 namespace（缓存名称）维度隔离多个独立缓存实例，避免不同业务相互污染。</li>
 *     <li>缓存值用 {@link Optional} 包装：Guava Cache 不允许缓存 null value，
 *         通过 Optional 包装可显式区分"未命中"与"命中但值为 null"，防止缓存穿透。</li>
 *     <li>提供 {@link #computeIfAbsent} 模式（最常用），也支持手动 get/put/evict。</li>
 *     <li>所有缓存按 namespace 缓存为单例，重复调用相同 namespace 会复用首次配置。</li>
 * </ul>
 *
 * <pre>{@code
 * String value = GuavaCacheHelper.computeIfAbsent(
 *         "extConfig",
 *         Duration.ofMinutes(5),
 *         2000,
 *         mallId + ":" + configKey,
 *         k -> remoteLoad(mallId, configKey)); // 加载函数返回 null 时也会被缓存
 * }</pre>
 *
 * @author joycode
 */
public final class GuavaCacheHelper {

    /** 默认过期时间：5 分钟 */
    public static final Duration DEFAULT_TTL = Duration.ofMinutes(5);

    /** 默认最大容量 */
    public static final long DEFAULT_MAX_SIZE = 10_000L;

    /**
     * namespace -> Guava 缓存实例。
     * value 为 {@code Cache<Object, Optional<Object>>}，统一以 Optional 包装实际值。
     */
    private static final ConcurrentMap<String, Cache<Object, Optional<Object>>> CACHE_REGISTRY
            = new ConcurrentHashMap<>();

    private GuavaCacheHelper() {
    }

    // -------------------- 缓存实例获取 --------------------

    /**
     * 获取或创建一个命名缓存（默认配置：TTL 5 分钟、最大 10000 项）。
     */
    public static Cache<Object, Optional<Object>> getCache(String namespace) {
        return getCache(namespace, DEFAULT_TTL, DEFAULT_MAX_SIZE);
    }

    /**
     * 获取或创建一个命名缓存。<br>
     * 注意：同一 namespace 仅以首次创建的配置为准，后续相同 namespace 的不同配置参数将被忽略。
     */
    public static Cache<Object, Optional<Object>> getCache(String namespace,
                                                           Duration expireAfterWrite,
                                                           long maxSize) {
        return CACHE_REGISTRY.computeIfAbsent(namespace, ns ->
                CacheBuilder.newBuilder()
                        .expireAfterWrite(expireAfterWrite.toMillis(), java.util.concurrent.TimeUnit.MILLISECONDS)
                        .maximumSize(maxSize)
                        .build());
    }

    // -------------------- 读写便捷方法 --------------------

    /**
     * 命中即返回，未命中调用 loader 加载并写入缓存。loader 返回 null 也会被缓存（防穿透）。
     *
     * @param namespace        缓存命名空间
     * @param expireAfterWrite TTL（仅在首次创建该 namespace 时生效）
     * @param maxSize          最大容量（仅在首次创建该 namespace 时生效）
     * @param key              缓存 key
     * @param loader           加载函数，参数为 key，可返回 null
     */
    @SuppressWarnings("unchecked")
    public static <K, V> V computeIfAbsent(String namespace,
                                           Duration expireAfterWrite,
                                           long maxSize,
                                           K key,
                                           Function<K, V> loader) {
        Cache<Object, Optional<Object>> cache = getCache(namespace, expireAfterWrite, maxSize);
        try {
            Optional<Object> wrapped = cache.get(key, () -> {
                V loaded = loader.apply(key);
                return Optional.ofNullable(loaded);
            });
            return (V) wrapped.orElse(null);
        } catch (ExecutionException e) {
            // loader 抛出受检异常时被 Guava 包装，这里向上抛出运行时异常
            Throwable cause = e.getCause();
            if (cause instanceof RuntimeException) {
                throw (RuntimeException) cause;
            }
            throw new RuntimeException(cause == null ? e : cause);
        }
    }

    /**
     * 使用默认配置加载（TTL 5 分钟，最大 10000 项）。
     */
    public static <K, V> V computeIfAbsent(String namespace, K key, Function<K, V> loader) {
        return computeIfAbsent(namespace, DEFAULT_TTL, DEFAULT_MAX_SIZE, key, loader);
    }

    /**
     * 仅查询缓存，不触发加载。未命中返回 null。
     * 注意：因为允许缓存 null，调用方无法仅凭返回值判断是否命中，必要时使用 {@link #getOptional}。
     */
    @SuppressWarnings("unchecked")
    public static <V> V getIfPresent(String namespace, Object key) {
        Cache<Object, Optional<Object>> cache = CACHE_REGISTRY.get(namespace);
        if (cache == null) {
            return null;
        }
        Optional<Object> wrapped = cache.getIfPresent(key);
        return wrapped == null ? null : (V) wrapped.orElse(null);
    }

    /**
     * 查询缓存并返回 Optional 包装：
     * <ul>
     *     <li>返回 null：未命中（key 不存在或已过期）</li>
     *     <li>返回 Optional.empty()：命中，但缓存值为 null</li>
     *     <li>返回 Optional.of(v)：命中且非 null</li>
     * </ul>
     */
    @SuppressWarnings("unchecked")
    public static <V> Optional<V> getOptional(String namespace, Object key) {
        Cache<Object, Optional<Object>> cache = CACHE_REGISTRY.get(namespace);
        if (cache == null) {
            return null;
        }
        Optional<Object> wrapped = cache.getIfPresent(key);
        return wrapped == null ? null : (Optional<V>) (Optional<?>) wrapped;
    }

    /**
     * 写入缓存（value 允许为 null）。
     */
    public static <V> void put(String namespace, Object key, V value) {
        getCache(namespace).put(key, Optional.ofNullable(value));
    }

    // -------------------- 失效 --------------------

    /** 移除指定 key */
    public static void evict(String namespace, Object key) {
        Cache<Object, Optional<Object>> cache = CACHE_REGISTRY.get(namespace);
        if (cache != null) {
            cache.invalidate(key);
        }
    }

    /** 清空指定 namespace 全部缓存 */
    public static void evictAll(String namespace) {
        Cache<Object, Optional<Object>> cache = CACHE_REGISTRY.get(namespace);
        if (cache != null) {
            cache.invalidateAll();
        }
    }

    /** 按 key 前缀清除（适用于结构化的字符串 key，如 "mallId:configKey"） */
    public static void evictByKeyPrefix(String namespace, String keyPrefix) {
        Cache<Object, Optional<Object>> cache = CACHE_REGISTRY.get(namespace);
        if (cache == null || keyPrefix == null) {
            return;
        }
        cache.asMap().keySet().removeIf(k -> k instanceof String && ((String) k).startsWith(keyPrefix));
    }

    /** 清空所有 namespace 全部缓存（慎用） */
    public static void evictAll() {
        CACHE_REGISTRY.values().forEach(Cache::invalidateAll);
    }

    /** 估算容量（近似值） */
    public static long estimatedSize(String namespace) {
        Cache<Object, Optional<Object>> cache = CACHE_REGISTRY.get(namespace);
        return cache == null ? 0L : cache.size();
    }
}