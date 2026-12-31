package com.jd.mallcoo.common.constant;

import cn.hutool.core.convert.Convert;

/**
 * Redis Key 常量
 *
 * @author mallcoo
 */
public class RedisKeyConstant {

    /** 模型引擎根前缀 */
    public static final String MODEL_KEY_PREFIX = "model:";
    /** 商场-方案映射缓存前缀 */
    public static final String MODEL_MALL_PLAN_PREFIX = "model:mall_plan:";
    /** 方案-路由映射缓存前缀 */
    public static final String MODEL_PLAN_ROUTING_PREFIX = "model:plan_routing:";
    /** 能力域code-能力域ID缓存前缀 */
    public static final String MODEL_CAPABILITY_PREFIX = "model:capability:";
    /** 限流令牌桶前缀 */
    public static final String MODEL_RATE_LIMIT_PREFIX = "model:rate_limit:";
    /** 幂等去重前缀 */
    public static final String MODEL_IDEMPOTENT_PREFIX = "model:idempotent:";

    /**
     * 构建商场-方案映射缓存 key
     */
    public static String buildMallPlanKey(Long mallId) {
        return MODEL_MALL_PLAN_PREFIX + Convert.toStr(mallId);
    }

    /**
     * 构建方案-路由映射缓存 key
     */
    public static String buildPlanRoutingKey(Long planId) {
        return MODEL_PLAN_ROUTING_PREFIX + Convert.toStr(planId);
    }

    /**
     * 构建能力域code缓存 key
     */
    public static String buildCapabilityKey(String code) {
        return MODEL_CAPABILITY_PREFIX + Convert.toStr(code);
    }

    /**
     * 构建限流令牌桶 key
     */
    public static String buildRateLimitKey(Long versionId) {
        return MODEL_RATE_LIMIT_PREFIX + Convert.toStr(versionId);
    }

    /**
     * 构建幂等去重 key
     */
    public static String buildIdempotentKey(String orderNo, String capabilityCode) {
        return MODEL_IDEMPOTENT_PREFIX + orderNo + ":" +capabilityCode;
    }
}
