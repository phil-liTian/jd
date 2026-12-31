package com.jd.mallcoo.tuan.common.cache;

import com.alibaba.fastjson.JSON;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.HashOperations;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.data.redis.core.ValueOperations;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Component;

import java.time.Duration;
import java.util.Collections;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.TimeUnit;

@Component
public class RedisService {

    @Autowired
    private RedisTemplate<String, String> redisTemplate;

    private static final Logger logger = LoggerFactory.getLogger(RedisService.class);


    public void setCacheObject(final String key, final Object value) {
        try {
            redisTemplate.opsForValue().set(key, JSON.toJSONString(value));
        } catch (Exception e) {
            logger.error("key=" + key + "存储失败", e);
        }
    }

    /**
     * 在Hash结构中递减字段值
     *
     * @param key       Hash的键
     * @param hashField Hash中的字段
     * @param value     要递减的值
     * @return 递减后的值
     */
    public Long hashDecrement(String key, String hashField, long value) {
        return redisTemplate.opsForHash().increment(key, hashField, -value);
    }
    public Long hashIncrement(String key, String hashField, long value) {
        return redisTemplate.opsForHash().increment(key, hashField, value);
    }

    public <T> T hashGet(String key, String hashField, Class<T> clazz) {
        HashOperations<String, String, String> stringObjectObjectHashOperations = redisTemplate.opsForHash();
        String jsonString = stringObjectObjectHashOperations.get(key, hashField);
        if (jsonString == null) {
            return null;
        }
        return JSON.parseObject(jsonString, clazz);
    }

    public void hashSet(String key, String hashField, Object value) {
        redisTemplate.opsForHash().put(key, hashField, JSON.toJSONString(value));
    }


    public Long incrementValue(String key, long value) {
        ValueOperations<String, String> valueOps = redisTemplate.opsForValue();
        return valueOps.increment(key, value);
    }

    public Long decrementValue(String key, long value) {
        ValueOperations<String, String> valueOps = redisTemplate.opsForValue();
        return valueOps.decrement(key, value);
    }

    public Long incrementValue(String key, long timeout, TimeUnit timeUnit) {
        boolean hasKey = hasKey(key);
        ValueOperations<String, String> valueOps = redisTemplate.opsForValue();
        Long value = valueOps.increment(key, 1);
        if (!hasKey) {
            redisTemplate.expire(key, timeout, timeUnit);
        }
        return value;
    }

    public Long decrementValue(String key, long timeout, TimeUnit timeUnit) {
        boolean hasKey = hasKey(key);
        ValueOperations<String, String> valueOps = redisTemplate.opsForValue();
        Long value = valueOps.increment(key, -1);
        if (!hasKey) {
            redisTemplate.expire(key, timeout, timeUnit);
        }
        return value;
    }

    public long getUnCheckNum(String key) {
        String count = redisTemplate.opsForValue().get(key);
        return Long.parseLong(count);
    }

    public boolean hasKey(String key) {
        if (key == null) {
            return false;
        }
        return Boolean.TRUE.equals(redisTemplate.hasKey(key));
    }

    @Async
    public void delCacheObject(final String key) {
        try {
            redisTemplate.delete(key);
        } catch (Exception e) {
            logger.error("key=" + key + "删除失败", e);
        }
    }

    public void setCacheObject(final String key, final Object value, final Long timeout, final TimeUnit timeUnit) {
        try {
            redisTemplate.opsForValue().set(key, JSON.toJSONString(value), timeout, timeUnit);
        } catch (Exception e) {
            logger.error("key=" + key + "存储失败", e);
        }
    }

    public void setCacheObject(final String key, final Object value, final Duration timeout) {
        try {
            redisTemplate.opsForValue().set(key, JSON.toJSONString(value), timeout);
        } catch (Exception e) {
            logger.error("key=" + key + "存储失败", e);
        }
    }

    public <T> T getCacheObject(final String key, Class<T> clazz) {
        try {
            ValueOperations<String, String> operation = redisTemplate.opsForValue();
            String jsonString = operation.get(key);
            return JSON.parseObject(jsonString, clazz);
        } catch (Exception exception) {
            logger.error("未找到key " + key, exception);
        }
        return null;
    }

    public <T> List<T> getCacheList(final String key, Class<T> clazz) {
        try {
            ValueOperations<String, String> operation = redisTemplate.opsForValue();
            String jsonString = operation.get(key);
            return JSON.parseArray(jsonString, clazz);
        } catch (Exception exception) {
            logger.error("未找到key " + key, exception);
        }
        return Collections.emptyList();
    }

    public boolean lock(String lockKey, String lockValue, long lockExpireTime, TimeUnit timeUnit) {
        Boolean success = redisTemplate.opsForValue().setIfAbsent(lockKey, lockValue, lockExpireTime, timeUnit);
        return Boolean.TRUE.equals(success);
    }

    public void unlock(String lockKey, String value) {
        // 释放锁
        String currentValue = redisTemplate.opsForValue().get(lockKey);
        if (Objects.equals(value, currentValue)) {
            redisTemplate.delete(lockKey);
        }
    }
}
