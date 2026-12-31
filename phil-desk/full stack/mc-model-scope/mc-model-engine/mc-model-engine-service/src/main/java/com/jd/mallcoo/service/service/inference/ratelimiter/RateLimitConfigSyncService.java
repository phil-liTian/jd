package com.jd.mallcoo.service.service.inference.ratelimiter;

import com.jd.mallcoo.common.constant.RedisKeyConstant;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

/**
 * 限流配额变更联动：删 Redis 令牌桶 key（重置状态）+ 重建本地 Guava 桶。
 *
 * <p>跨模块说明：mp 的 VersionService 与本服务属不同部署模块，mp 侧只负责删 Redis key，
 * 本地 Guava 桶靠下一次 acquire 重建或配额联动调用本方法刷新。</p>
 *
 * @author mallcoo
 */
@Service
public class RateLimitConfigSyncService {
    private static final Logger logger = LoggerFactory.getLogger(RateLimitConfigSyncService.class);

    @Autowired
    private RedisTemplate<String, Object> redisTemplate;
    @Autowired
    private ModelVersionRateLimiter modelVersionRateLimiter;

    /**
     * rate_limit 变更联动。
     *
     * @param versionId    模型版本ID
     * @param newRateLimit 新 QPS 配额，null 表示移除限流
     */
    public void sync(Long versionId, Integer newRateLimit) {
        // 1. 删 Redis 令牌桶 key（下次 acquire 时 trySetRate 重建）
        String key = RedisKeyConstant.buildRateLimitKey(versionId);
        redisTemplate.delete(key);
        // 2. 重建本地 Guava 桶（null 则移除），并重置该版本降级标记
        modelVersionRateLimiter.refreshLocalBucket(versionId, newRateLimit);
        logger.info("限流配额变更联动 versionId={}, newRateLimit={}", versionId, newRateLimit);
    }
}
