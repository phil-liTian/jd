package cn.mallcoo.ai.storage.redis;

import lombok.RequiredArgsConstructor;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Component;

import java.time.Duration;

/**
 * 会话锁：同一 sessionId 同一时刻只允许一个排障 Loop 执行。
 * 使用 SETNX + TTL 实现分布式互斥锁。
 */
@Component
@RequiredArgsConstructor
public class SessionLockService {

    private static final String PREFIX = "mc:session:lock:";
    private static final Duration DEFAULT_TTL = Duration.ofMinutes(10);

    private final StringRedisTemplate redisTemplate;

    public boolean tryLock(String sessionId, String requestId) {
        String key = PREFIX + sessionId;
        Boolean acquired = redisTemplate.opsForValue()
                .setIfAbsent(key, requestId, DEFAULT_TTL);
        return Boolean.TRUE.equals(acquired);
    }

    public void unlock(String sessionId, String requestId) {
        String key = PREFIX + sessionId;
        String current = redisTemplate.opsForValue().get(key);
        if (requestId.equals(current)) {
            redisTemplate.delete(key);
        }
    }

    public boolean isLocked(String sessionId) {
        return Boolean.TRUE.equals(redisTemplate.hasKey(PREFIX + sessionId));
    }
}
