package com.jd.mallcoo.service.service.inference.idempotent;

import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.RecognitionStatusEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.service.contract.InferenceResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

/**
 * orderNo 幂等去重：SETNX 占位 → 完成覆盖完整 InferenceResponse JSON；占位期重复请求返回 429。
 *
 * <p>序列化策略：占位值（PENDING 标记）与完成值（InferenceResponse JSON）统一以 String 存入。
 * 使用 StringRedisTemplate 避免通用 RedisTemplate 的 Jackson 序列化器对 String 二次包裹。</p>
 *
 * @author mallcoo
 */
@Service
public class IdempotentService {
    private static final Logger logger = LoggerFactory.getLogger(IdempotentService.class);
    /**
     * 缓存 TTL（秒）
     */
    private static final long TTL_SECONDS = 60L;
    /**
     * 占位期建议重试间隔（毫秒）
     */
    private static final long RETRY_AFTER_MS = 3000L;
    /**
     * 占位标记前缀
     */
    private static final String PLACEHOLDER_PREFIX = "PENDING";

    @Autowired
    private StringRedisTemplate stringRedisTemplate;

    /**
     * 幂等前置检查。
     *
     * @return 命中已完成结果返回 InferenceResponse；占位中或首次执行返回 null（继续主流程）
     */
    public InferenceResponse check(String orderNo, String capabilityCode) {
        String key = RedisKeyConstant.buildIdempotentKey(orderNo, capabilityCode);
        // 1. 首次 SETNX 占位（60s TTL）
        Boolean acquired = stringRedisTemplate.opsForValue()
                .setIfAbsent(key, PLACEHOLDER_PREFIX, TTL_SECONDS, TimeUnit.SECONDS);
        if (Boolean.TRUE.equals(acquired)) {
            return null;
        }
        // 2. SETNX 失败 → GET 判定状态
        String cachedStr = stringRedisTemplate.opsForValue().get(key);
        if (cachedStr == null) {
            // TTL 过期窗口，当作首次继续（幂等尽力而为）
            return null;
        }
        if (isPlaceholder(cachedStr)) {
            // 占位期（识别进行中）→ 429，Retry-After 信息走 msg 文本（GlobalExceptionHandler 不注入 data）
            throw new BizException(CodeEnum.MODEL_IDEMPOTENT_INFLIGHT.getCode(),
                    String.format("识别进行中,建议 %dms 后重试", RETRY_AFTER_MS));
        }
        // 3. 已完成 → 反序列化返回（不查 DB）
        InferenceResponse response = JsonUtil.string2Obj(cachedStr, InferenceResponse.class);
        logger.info("幂等命中 orderNo={}", orderNo);
        return response;
    }

    /**
     * 识别完成后的幂等收尾：
     * <ul>
     *   <li>SUCCESS → 覆盖占位为完整 InferenceResponse JSON（60s TTL），供后续重试直接返回缓存结果</li>
     *   <li>PARTIAL/FAILED → 删除占位 key，释放重试窗口（允许后续重试重新发起识别）</li>
     * </ul>
     */
    public void complete(String orderNo, String capabilityCode, InferenceResponse response) {
        String key = RedisKeyConstant.buildIdempotentKey(orderNo, capabilityCode);
        if (response != null && RecognitionStatusEnum.SUCCESS.getCode()
                .equals(response.getStatus())) {
            stringRedisTemplate.opsForValue()
                    .set(key, JsonUtil.obj2String(response), TTL_SECONDS, TimeUnit.SECONDS);
            logger.info("幂等完成(缓存) orderNo={} status={}", orderNo, response.getStatus());
            return;
        }
        Boolean deleted = stringRedisTemplate.delete(key);
        logger.info("幂等释放(非成功不缓存) orderNo={} status={} deleted={}",
                orderNo, response == null ? null : response.getStatus(), deleted);
    }

    private boolean isPlaceholder(String cachedStr) {
        return cachedStr != null && cachedStr.startsWith(PLACEHOLDER_PREFIX);
    }
}
