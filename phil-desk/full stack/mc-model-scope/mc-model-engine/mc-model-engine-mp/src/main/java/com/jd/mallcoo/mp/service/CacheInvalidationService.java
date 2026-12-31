package com.jd.mallcoo.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.mp.repository.PlanRepository;
import com.jd.mallcoo.mp.repository.RouteRepository;
import com.jd.mallcoo.mp.utils.RedisUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 缓存清理服务
 *
 * @author mallcoo
 */
@Service
public class CacheInvalidationService {
    private static final Logger logger = LoggerFactory.getLogger(CacheInvalidationService.class);

    @Autowired
    private RedisUtils redisUtils;
    @Autowired
    private RouteRepository routeRepository;
    @Autowired
    private PlanRepository planRepository;

    /** 清理商场-方案映射缓存 */
    public void evictMallPlan(Long mallId) {
        TryUtil.runQuietly(() -> {
            String key = RedisKeyConstant.buildMallPlanKey(mallId);
            redisUtils.remove(key);
            logger.info("缓存清理 mall_plan key={}", key);
        });
    }

    /** 清理方案-路由映射缓存 */
    public void evictPlanRouting(Long planId) {
        TryUtil.runQuietly(() -> {
            String key = RedisKeyConstant.buildPlanRoutingKey(planId);
            redisUtils.remove(key);
            logger.info("缓存清理 plan_routing key={}", key);
        });
    }

    /** 路由变更 → 反查引用该 route 的所有 plan，逐个 delete plan_routing */
    public void evictPlansByRouteId(Long routeId) {
        TryUtil.runQuietly(() -> {
            List<ModelEnginePlan> plans = planRepository.getPlansReferencingRoute(routeId);
            if (CollUtil.isEmpty(plans)) { return; }
            plans.forEach(p -> {
                String key = RedisKeyConstant.buildPlanRoutingKey(p.getId());
                redisUtils.remove(key);
            });
            logger.info("缓存清理 routeId={} 关联 plan count={}", routeId, plans.size());
        });
    }

    /** 版本变更 → version→route→plan 全链路反查，逐个 delete */
    public void evictPlansByVersionId(Long versionId) {
        TryUtil.runQuietly(() -> {
            List<ModelEngineRoute> routes = routeRepository.getRoutesReferencingVersion(versionId);
            if (CollUtil.isEmpty(routes)) { return; }
            // 收集所有受影响的 plan（去重）
            Set<Long> affectedPlanIds = routes.stream()
                    .flatMap(r -> planRepository.getPlansReferencingRoute(r.getId()).stream())
                    .map(ModelEnginePlan::getId)
                    .collect(Collectors.toSet());
            affectedPlanIds.forEach(pid -> {
                String key = RedisKeyConstant.buildPlanRoutingKey(pid);
                redisUtils.remove(key);
            });
            logger.info("缓存清理 versionId={} 关联 plan count={}", versionId, affectedPlanIds.size());
        });
    }

    /** 字段变更 → field→route→plan 全链路反查，逐个 delete plan_routing */
    public void evictPlansByFieldCode(Integer fieldCode) {
        TryUtil.runQuietly(() -> {
            List<ModelEngineRoute> routes = routeRepository.getRoutesReferencingFieldCode(fieldCode);
            if (CollUtil.isEmpty(routes)) { return; }
            // 收集所有受影响的 plan（去重）
            Set<Long> affectedPlanIds = routes.stream()
                    .flatMap(r -> planRepository.getPlansReferencingRoute(r.getId()).stream())
                    .map(ModelEnginePlan::getId)
                    .collect(Collectors.toSet());
            affectedPlanIds.forEach(pid -> {
                String key = RedisKeyConstant.buildPlanRoutingKey(pid);
                redisUtils.remove(key);
            });
            logger.info("缓存清理 fieldCode={} 关联 plan count={}", fieldCode, affectedPlanIds.size());
        });
    }

    /** 能力域变更 → 清理 model:capability:{code} 缓存 */
    public void evictCapability(String code) {
        TryUtil.runQuietly(() -> {
            String key = RedisKeyConstant.buildCapabilityKey(code);
            redisUtils.remove(key);
            logger.info("缓存清理 capability key={}", key);
        });
    }

    /** 限流配额变更 → 清理 Redis 令牌桶状态 key（service 侧 RRateLimiter 下次 acquire 时 trySetRate 重建） */
    public void evictRateLimitState(Long versionId) {
        TryUtil.runQuietly(() -> {
            String key = RedisKeyConstant.buildRateLimitKey(versionId);
            redisUtils.remove(key);
            logger.info("限流状态清理 rate_limit key={}", key);
        });
    }
}
