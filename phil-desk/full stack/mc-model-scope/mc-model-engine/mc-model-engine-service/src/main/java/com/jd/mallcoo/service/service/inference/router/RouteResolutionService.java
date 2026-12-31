package com.jd.mallcoo.service.service.inference.router;

import cn.hutool.core.convert.Convert;
import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.PlanStatusEnum;
import com.jd.mallcoo.common.enums.model.SourceTypeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.common.utils.BaseNumberUtil;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.pojo.mongo.model.FieldDTO;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineSubscription;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.repository.ModelEnginePlanRepository;
import com.jd.mallcoo.service.repository.ModelEngineSubscriptionRepository;
import com.jd.mallcoo.service.repository.ModelEngineVersionRepository;
import com.jd.mallcoo.service.contract.InferenceRequest;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

/**
 * 商场-方案路由解析（Redis mall_plan 缓存 + 订阅回源 + 默认方案兜底）
 *
 * @author mallcoo
 */
@Service
public class RouteResolutionService {
    private static final Logger logger = LoggerFactory.getLogger(RouteResolutionService.class);
    private static final long CACHE_TTL_SECONDS = 60 * 60 * 12L;
    /**
     * 无方案空值缓存 TTL（短 TTL 防穿透，配置变更影响窗口≤该值）
     */
    private static final long NULL_CACHE_TTL_SECONDS = 30L;
    /**
     * 无方案哨兵值（写入 mall_plan 缓存表示该商场无生效方案，命中即抛不再穿透 Mongo）
     */
    private static final long NO_PLAN_SENTINEL = -1L;

    @Autowired
    private RedisTemplate<String, Object> redisTemplate;
    @Autowired
    private ModelEngineSubscriptionRepository subscriptionRepository;
    @Autowired
    private ModelEnginePlanRepository planRepository;
    @Autowired
    private ModelEngineVersionRepository versionRepository;
    @Autowired
    private PlanRoutingCacheService planRoutingCacheService;

    /**
     * 优先按请求指定方案解析；未指定时走商场订阅及默认方案链路
     */
    public Long resolvePlanId(Long mallId, Long specifiedPlanId) {
        if (specifiedPlanId == null) {
            return resolvePlanId(mallId);
        }
        ModelEnginePlan plan = planRepository.getById(specifiedPlanId);
        if (plan == null || !BaseNumberUtil.eq(plan.getStatus(), PlanStatusEnum.ONLINE.getCode())) {
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST.getCode(), "指定方案不存在或未上线");
        }
        return specifiedPlanId;
    }

    /**
     * 按 mallId 解析生效方案 planId
     */
    public Long resolvePlanId(Long mallId) {
        // 1. Redis mall_plan 缓存命中（含无方案哨兵：命中哨兵直接抛，不再穿透 Mongo）
        String key = RedisKeyConstant.buildMallPlanKey(mallId);
        Object cached = redisTemplate.opsForValue().get(key);
        if (cached != null) {
            Long cachedPlanId = Convert.toLong(cached);
            if (BaseNumberUtil.eq(cachedPlanId, NO_PLAN_SENTINEL)) {
                logger.warn("路由解析命中无方案哨兵 mallId={}", mallId);
                throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST.getCode(), "该商场无生效方案");
            }
            logger.info("路由解析 mall_plan 命中 mallId={}, planId={}", mallId, cachedPlanId);
            return cachedPlanId;
        }
        // 2. 查询生效订阅
        ModelEngineSubscription subscription = subscriptionRepository.getEffectiveByMallId(mallId);
        Long planId = null;
        if (subscription != null && subscription.getPlanId() != null) {
            planId = subscription.getPlanId();
        } else {
            // 3. 无订阅 → 正式+上线+默认方案兜底
            ModelEnginePlan defaultPlan = planRepository.getDefaultPlan();
            if (defaultPlan != null) {
                planId = defaultPlan.getId();
            }
        }
        if (planId == null) {
            // 3.1 无方案写哨兵短 TTL 缓存，防高频穿透两次 Mongo（订阅 + 默认方案）
            TryUtil.runQuietly(() -> redisTemplate.opsForValue()
                    .set(key, NO_PLAN_SENTINEL, NULL_CACHE_TTL_SECONDS, TimeUnit.SECONDS));
            logger.warn("路由解析无生效方案 mallId={}", mallId);
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST.getCode(), "该商场无生效方案");
        }
        // 4. 回填缓存（TryUtil.runQuietly：失败不阻断）
        final Long resolved = planId;
        TryUtil.runQuietly(() -> redisTemplate.opsForValue().set(key, resolved, CACHE_TTL_SECONDS, TimeUnit.SECONDS));
        logger.info("路由解析 mall_plan 回源 mallId={}, planId={}", mallId, planId);
        return planId;
    }

    /**
     * 根据 sourceType 分流路由解析：
     * sourceType=2/3：直接按 modelVersionId 查版本，构造单版本路由（评估场景）；
     * sourceType=1：走 mall_plan → plan_routing 两级缓存解析链。
     */
    public PlanRouting getPlanRouteBySource(InferenceRequest request, Long capabilityId) {
        if (SourceTypeEnum.BYPASS_ROUTING_SOURCE_TYPES.contains(request.getSourceType())) {
            // sourceType=2或者3：直接按 modelVersionId 查版本，构造单版本路由
            ModelEngineVersion version = versionRepository.getById(request.getModelVersionId());
            if (version == null) {
                throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST);
            }
            return buildSingleVersionPlanRouting(version, capabilityId);
        }
        // sourceType=1：走现有路由解析链
        Long planId = resolvePlanId(request.getMallId(), request.getPlanId());
        PlanRouting planRouting = planRoutingCacheService.resolvePlanRouting(planId);
        return planRoutingCacheService.filterByCapability(planRouting, capabilityId);
    }

    /**
     * 构造单版本路由（评估场景 sourceType=2 用，跳过路由解析链）。
     * planId=0 / routeId=0 表示无关联方案/路由。
     */
    private PlanRouting buildSingleVersionPlanRouting(ModelEngineVersion version, Long capabilityId) {
        PlanRouting routing = new PlanRouting();
        routing.setPlanId(0L);
        routing.setPlanVersion(null);

        RoutingDomain domain = new RoutingDomain();
        domain.setCapabilityId(capabilityId);
        domain.setRouteId(0L);
        domain.setRouteVersion(null);

        VersionSnapshot snapshot = VersionSnapshot.from(version);
        List<RoutingField> routingFields = version.getFieldCodes().stream().map(dto -> {
            RoutingField field = new RoutingField();
            field.setFieldCode(dto.getCode());
            field.setMappingField(dto.getMappingField());
            field.setOutField(dto.getOutField());
            field.setSaveOnly(Boolean.TRUE.equals(dto.getSaveOnly()));
            field.setSnapshot(snapshot);
            return field;
        }).collect(Collectors.toList());

        domain.setFields(routingFields);
        routing.setDomains(List.of(domain));
        return routing;
    }
}
