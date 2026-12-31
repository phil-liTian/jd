package com.jd.mallcoo.service.service.inference.ratelimiter;

import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.google.common.util.concurrent.RateLimiter;
import org.redisson.api.RRateLimiter;
import org.redisson.api.RateType;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.Duration;
import java.util.Objects;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.TimeUnit;

/**
 * 单版本双层令牌桶限流：主 Redisson RRateLimiter（Redis 共享配额）+ 兜底 Guava RateLimiter（本地实例）
 *
 * @author mallcoo
 */
@Component
public class ModelVersionRateLimiter {
    private static final Logger logger = LoggerFactory.getLogger(ModelVersionRateLimiter.class);
    /** 同步排队超时（毫秒） */
    private static final long ACQUIRE_TIMEOUT_MS = 3000L;
    /** Guava 本地桶实例缓存，按 version_id */
    private final ConcurrentHashMap<Long, RateLimiter> localBuckets = new ConcurrentHashMap<>();
    /**
     * Redis 降级标记，按 version_id 维度。
     * 单版本 Redisson 异常只标记该版本降级，不连累其他版本；配额联动时重置对应版本尝试恢复 Redisson。
     */
    private final ConcurrentHashMap<Long, Boolean> redisDegradedVersions = new ConcurrentHashMap<>();
    /**
     * 已 setRate 的版本配额记录，按 version_id → 已设置的 rateLimit。
     * 用于跳过重复 trySetRate（省一半限流 Redis 往返）：仅当配额值变化才重设。
     * 安全性：rate_limit 变更时 mp 会删 Redis 令牌桶 key 并 evict plan_routing 缓存，
     * service 侧下次拿到新 rateLimit 值 → 与本记录不等 → 重新 trySetRate 重建。
     */
    private final ConcurrentHashMap<Long, Integer> configuredRates = new ConcurrentHashMap<>();

    @Autowired
    private RedissonClient redissonClient;

    /**
     * 获取令牌：主 Redisson，Redis 异常降级 Guava。
     *
     * @param versionId 模型版本ID
     * @param rateLimit QPS 配额，null 或 <=0 不限流
     * @return true 获得令牌；false 排队超时（调用方抛 BizException）
     */
    public boolean acquire(Long versionId, Integer rateLimit) {
        if (rateLimit == null || rateLimit <= 0) {
            return true;
        }
        if (redisDegradedVersions.containsKey(versionId)) {
            return acquireGuava(versionId, rateLimit);
        }
        try {
            return acquireRedisson(versionId, rateLimit);
        } catch (Exception e) {
            logger.warn("Redisson 限流降级 Guava, versionId={}", versionId, e);
            redisDegradedVersions.put(versionId, Boolean.TRUE);
            // 清已配置记录：Redis 侧状态可能已丢失，恢复非降级后需重新 trySetRate
            configuredRates.remove(versionId);
            return acquireGuava(versionId, rateLimit);
        }
    }

    /**
     * 配额变更时重建本地 Guava 桶（rateLimit null 或 <=0 则移除实例）。
     * 同时重置该版本降级标记，下次 acquire 重新尝试 Redisson。
     */
    public void refreshLocalBucket(Long versionId, Integer rateLimit) {
        if (rateLimit == null || rateLimit <= 0) {
            localBuckets.remove(versionId);
        } else {
            localBuckets.put(versionId, RateLimiter.create(rateLimit));
        }
        redisDegradedVersions.remove(versionId);
        // 清已配置记录：下次 acquire 重新 trySetRate 应用新配额
        configuredRates.remove(versionId);
    }

    private boolean acquireRedisson(Long versionId, Integer rateLimit) {
        RRateLimiter rateLimiter = redissonClient.getRateLimiter(RedisKeyConstant.buildRateLimitKey(versionId));
        // OVERALL = 全实例共享配额；仅配额值变化时才 trySetRate（省重复 Redis 往返）。
        // 配额变更时 mp 删 key + evict plan_routing，service 拿到新值 → 不等 → 重设重建。
        if (!Objects.equals(configuredRates.get(versionId), rateLimit)) {
            rateLimiter.trySetRate(RateType.OVERALL, rateLimit, Duration.ofSeconds(1));
            configuredRates.put(versionId, rateLimit);
        }
        return rateLimiter.tryAcquire(Duration.ofMillis(ACQUIRE_TIMEOUT_MS));
    }

    private boolean acquireGuava(Long versionId, Integer rateLimit) {
        RateLimiter limiter = localBuckets.computeIfAbsent(versionId, k -> RateLimiter.create(rateLimit));
        return limiter.tryAcquire(ACQUIRE_TIMEOUT_MS, TimeUnit.MILLISECONDS);
    }
}
