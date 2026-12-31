package com.jd.mallcoo.service.service.capability;

import cn.hutool.core.convert.Convert;
import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.CapabilityStatusEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.service.repository.ModelEngineCapabilityRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

/**
 * 能力域 code → id 解析（Redis 5min 缓存 + MongoDB 回源，Controller 持有 code 常量）
 *
 * @author mallcoo
 */
@Service
public class CapabilityIdResolver {
    private static final Logger logger = LoggerFactory.getLogger(CapabilityIdResolver.class);
    private static final long CACHE_TTL_SECONDS = 300L;


    @Autowired
    private RedisTemplate<String, Object> redisTemplate;
    @Autowired
    private ModelEngineCapabilityRepository capabilityRepository;

    /**
     * 按能力域 code 解析 capabilityId
     */
    public Long resolveId(String capabilityCode) {
        // 1. Redis 缓存命中
        String key = RedisKeyConstant.buildCapabilityKey(capabilityCode);
        Object cached = redisTemplate.opsForValue().get(key);
        if (cached != null) {
            logger.debug("capability 缓存命中 code={}, id={}", capabilityCode, cached);
            return Convert.toLong(cached);
        }
        // 2. 回源查询（停用守卫）
        ModelEngineCapability capability = capabilityRepository.getByCode(capabilityCode);
        if (capability == null
                || capability.getStatus() == null
                || capability.getStatus() != CapabilityStatusEnum.ENABLED.getCode()) {
            logger.warn("capability 不存在或已停用 code={}", capabilityCode);
            throw new BizException(CodeEnum.MODEL_CAPABILITY_NOT_FOUND);
        }
        // 3. 回填缓存（失败不阻断）
        final Long id = capability.getId();
        TryUtil.runQuietly(() -> redisTemplate.opsForValue()
                .set(key, id, CACHE_TTL_SECONDS, TimeUnit.SECONDS));
        logger.info("capability 回源 code={}, id={}", capabilityCode, id);
        return id;
    }
}
