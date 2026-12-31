package com.jd.mallcoo.service.service.inference.router;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.constant.RedisKeyConstant;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.common.utils.BaseNumberUtil;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.pojo.mongo.model.FieldDTO;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.pojo.mongo.model.PlanRoute;
import com.jd.mallcoo.pojo.mongo.model.RouteField;
import com.jd.mallcoo.service.repository.ModelEnginePlanRepository;
import com.jd.mallcoo.service.repository.ModelEngineRouteRepository;
import com.jd.mallcoo.service.repository.ModelEngineVersionRepository;
import com.github.benmanes.caffeine.cache.Cache;
import com.github.benmanes.caffeine.cache.Caffeine;
import jakarta.annotation.PostConstruct;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.TimeUnit;

/**
 * 方案-路由缓存解析（L1 进程内缓存 + L2 Redis 缓存 + MongoDB 回源组装）
 *
 * <p>L2 以纯 JSON 字符串存入，使用 StringRedisTemplate 避免 Jackson 序列化器二次包裹。</p>
 *
 * <p>L1 为 Caffeine 进程内缓存，短 TTL（默认 10s）。热路径命中 L1 直接返回，省掉 Redis RTT；
 * 一致性：mp 侧变更会 evict L2（Redis key），L1 在 TTL 内可能短暂陈旧——路由配置变更属低频
 * 运维操作，短 TTL 的最终一致可接受。L1 容量上限防止异常 planId 扩散导致内存膨胀。</p>
 *
 * @author mallcoo
 */
@Service
public class PlanRoutingCacheService {
    private static final Logger logger = LoggerFactory.getLogger(PlanRoutingCacheService.class);
    private static final long CACHE_TTL_SECONDS = 60 * 60 * 12L;

    @Autowired
    private StringRedisTemplate stringRedisTemplate;
    @Autowired
    private ModelEnginePlanRepository planRepository;
    @Autowired
    private ModelEngineRouteRepository routeRepository;
    @Autowired
    private ModelEngineVersionRepository versionRepository;

    /** L1 进程内缓存：planId → PlanRouting。短 TTL + 容量上限，热路径省 Redis RTT。 */
    @Value("${service.cache.plan-routing.l1-ttl-seconds:10}")
    private long l1TtlSeconds;
    @Value("${service.cache.plan-routing.l1-max-size:2000}")
    private long l1MaxSize;

    private Cache<Long, PlanRouting> l1Cache;

    @PostConstruct
    private void initL1() {
        this.l1Cache = Caffeine.newBuilder()
                .expireAfterWrite(l1TtlSeconds, TimeUnit.SECONDS)
                .maximumSize(l1MaxSize)
                .build();
    }

    /**
     * 按 planId 解析方案全量路由（L1 → L2 → Mongo，逐级回填）
     */
    public PlanRouting resolvePlanRouting(Long planId) {
        // 0. L1 进程内缓存命中（热路径零 RTT）
        PlanRouting l1 = l1Cache.getIfPresent(planId);
        if (l1 != null) {
            logger.debug("路由解析 L1 命中 planId={}", planId);
            return l1;
        }
        // 1. L2 Redis plan_routing 缓存命中
        String key = RedisKeyConstant.buildPlanRoutingKey(planId);
        String cached = stringRedisTemplate.opsForValue().get(key);
        if (cached != null) {
            PlanRouting planRouting = JsonUtil.string2Obj(cached, PlanRouting.class);
            if (planRouting != null) {
                logger.info("路由解析 L2 命中 planId={}", planId);
                l1Cache.put(planId, planRouting);
                return planRouting;
            }
        }
        // 2. 回源组装（失败抛 BizException，不回填缓存）
        PlanRouting routing = assembleFromMongo(planId);
        // 3. 回填 L2 + L1
        TryUtil.runQuietly(() -> stringRedisTemplate.opsForValue()
                .set(key, JsonUtil.obj2String(routing), CACHE_TTL_SECONDS, TimeUnit.SECONDS));
        l1Cache.put(planId, routing);
        logger.info("路由解析回源 planId={}", planId);
        return routing;
    }

    /**
     * MongoDB 回源组装 PlanRouting
     */
    private PlanRouting assembleFromMongo(Long planId) {
        // 1. 查方案
        ModelEnginePlan plan = planRepository.getById(planId);
        if (plan == null) {
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST.getCode(), "方案不存在");
        }
        if (CollUtil.isEmpty(plan.getRoutes())) {
            throw new BizException(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        // 2. 收集 routeId / versionId
        List<Long> routeIds = BaseEntityUtil.toList(plan.getRoutes(), PlanRoute::getRouteId);
        Map<Long, ModelEngineRoute> routeMap = BaseEntityUtil.toMap(routeRepository.getByIds(routeIds), ModelEngineRoute::getId);
        List<Long> versionIds = new ArrayList<>();
        for (ModelEngineRoute route : routeMap.values()) {
            if (route == null || CollUtil.isEmpty(route.getFields())) {
                continue;
            }
            for (RouteField rf : route.getFields()) {
                versionIds.add(rf.getModelVersionId());
            }
        }
        if (versionIds.isEmpty()) {
            throw new BizException(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        // 3. 批量查版本
        Map<Long, ModelEngineVersion> versionMap = BaseEntityUtil.toMap(versionRepository.getByIds(versionIds), ModelEngineVersion::getId);
        // 3.1 预建 version.fieldCodes → Map<code, FieldDTO>，避免内层逐字段 O(n²) 过滤
        Map<Long, Map<Integer, FieldDTO>> fieldCodeIndexByVersion = new HashMap<>();
        for (Map.Entry<Long, ModelEngineVersion> e : versionMap.entrySet()) {
            if (CollUtil.isEmpty(e.getValue().getFieldCodes())) {
                continue;
            }
            Map<Integer, FieldDTO> idx = new HashMap<>();
            for (FieldDTO f : e.getValue().getFieldCodes()) {
                idx.put(f.getCode(), f);
            }
            fieldCodeIndexByVersion.put(e.getKey(), idx);
        }
        // 4. 组装 domains
        PlanRouting routing = new PlanRouting();
        routing.setPlanId(plan.getId());
        routing.setPlanVersion(plan.getVersion());
        List<RoutingDomain> domains = new ArrayList<>();
        for (PlanRoute planRoute : plan.getRoutes()) {
            ModelEngineRoute route = routeMap.get(planRoute.getRouteId());
            if (route == null || CollUtil.isEmpty(route.getFields())) {
                continue;
            }
            RoutingDomain domain = new RoutingDomain();
            domain.setCapabilityId(route.getCapabilityId());
            domain.setRouteId(route.getId());
            domain.setRouteVersion(route.getVersion());
            List<RoutingField> fields = new ArrayList<>();
            for (RouteField rf : route.getFields()) {
                Map<Integer, FieldDTO> fieldCodeIndex = fieldCodeIndexByVersion.get(rf.getModelVersionId());
                if (fieldCodeIndex == null) {
                    continue;
                }
                // 按 code 从预建索引 O(1) 取 FieldDTO
                FieldDTO dto = fieldCodeIndex.get(rf.getFieldCode());
                if (dto == null) {
                    continue;
                }
                ModelEngineVersion version = versionMap.get(rf.getModelVersionId());
                RoutingField routingField = new RoutingField();
                routingField.setFieldCode(rf.getFieldCode());
                routingField.setMappingField(dto.getMappingField());
                routingField.setOutField(dto.getOutField());
                routingField.setSaveOnly(Boolean.TRUE.equals(dto.getSaveOnly()));
                routingField.setSnapshot(VersionSnapshot.from(version));
                fields.add(routingField);
            }
            domain.setFields(fields);
            domains.add(domain);
        }
        routing.setDomains(domains);
        return routing;
    }

    /**
     * 按能力域过滤路由结果；无该能力域路由 → MODEL_PLAN_ROUTING_EMPTY
     */
    public PlanRouting filterByCapability(PlanRouting planRouting, Long capabilityId) {
        List<RoutingDomain> filtered = BaseEntityUtil.toFilterList(planRouting.getDomains(),
                d -> d.getCapabilityId() != null && d.getCapabilityId().equals(capabilityId));
        if (CollUtil.isEmpty(filtered)) {
            throw new BizException(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        PlanRouting result = new PlanRouting();
        result.setPlanId(planRouting.getPlanId());
        result.setPlanVersion(planRouting.getPlanVersion());
        result.setDomains(filtered);
        return result;
    }
}
