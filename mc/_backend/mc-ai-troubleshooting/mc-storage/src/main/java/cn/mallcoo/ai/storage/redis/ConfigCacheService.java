package cn.mallcoo.ai.storage.redis;

import cn.mallcoo.ai.storage.document.BusinessConfig;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Component;

import java.time.Duration;
import java.util.List;
import java.util.Optional;

/**
 * 业务配置本地缓存（Redis）。
 * mc-config 写入，mc-tools/mc-agent 读取，避免每次请求查 MongoDB。
 */
@Slf4j
@Component
@RequiredArgsConstructor
public class ConfigCacheService {

    private static final String PREFIX_ALL = "mc:config:all";
    private static final String PREFIX_CODE = "mc:config:code:";
    private static final Duration TTL = Duration.ofMinutes(10);

    private final StringRedisTemplate redisTemplate;
    private final ObjectMapper objectMapper;

    public void cacheAll(List<BusinessConfig> configs) {
        try {
            String json = objectMapper.writeValueAsString(configs);
            redisTemplate.opsForValue().set(PREFIX_ALL, json, TTL);
        } catch (Exception e) {
            log.warn("Failed to cache business configs", e);
        }
    }

    public Optional<List<BusinessConfig>> getAllCached() {
        try {
            String json = redisTemplate.opsForValue().get(PREFIX_ALL);
            if (json == null) return Optional.empty();
            return Optional.of(objectMapper.readValue(json, new TypeReference<>() {}));
        } catch (Exception e) {
            log.warn("Failed to read cached business configs", e);
            return Optional.empty();
        }
    }

    public void cacheOne(BusinessConfig config) {
        try {
            String json = objectMapper.writeValueAsString(config);
            redisTemplate.opsForValue().set(PREFIX_CODE + config.getBusinessCode(), json, TTL);
        } catch (Exception e) {
            log.warn("Failed to cache business config {}", config.getBusinessCode(), e);
        }
    }

    public Optional<BusinessConfig> getOneCached(String businessCode) {
        try {
            String json = redisTemplate.opsForValue().get(PREFIX_CODE + businessCode);
            if (json == null) return Optional.empty();
            return Optional.of(objectMapper.readValue(json, BusinessConfig.class));
        } catch (Exception e) {
            log.warn("Failed to read cached config for {}", businessCode, e);
            return Optional.empty();
        }
    }

    public void evict(String businessCode) {
        redisTemplate.delete(PREFIX_CODE + businessCode);
        redisTemplate.delete(PREFIX_ALL);
    }
}
