package cn.mallcoo.ai.storage.redis;

import lombok.RequiredArgsConstructor;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Component;

import java.time.Duration;

/**
 * 幂等去重：相同 requestId 的问题直接复用上次结论，不重复触发 Loop。
 */
@Component
@RequiredArgsConstructor
public class IdempotencyService {

    private static final String PREFIX = "mc:idempotent:";
    private static final Duration TTL = Duration.ofHours(24);

    private final StringRedisTemplate redisTemplate;

    /** 首次调用返回 true（新请求），已存在返回 false（重复） */
    public boolean markIfAbsent(String requestId) {
        Boolean set = redisTemplate.opsForValue()
                .setIfAbsent(PREFIX + requestId, "1", TTL);
        return Boolean.TRUE.equals(set);
    }

    public boolean exists(String requestId) {
        return Boolean.TRUE.equals(redisTemplate.hasKey(PREFIX + requestId));
    }
}
