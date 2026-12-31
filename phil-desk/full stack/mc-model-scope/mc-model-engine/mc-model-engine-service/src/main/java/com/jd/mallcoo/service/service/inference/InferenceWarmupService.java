package com.jd.mallcoo.service.service.inference;

import com.jd.mallcoo.common.enums.model.CapabilityEnum;
import com.jd.mallcoo.common.utils.AsyncUtil;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.service.repository.ModelEnginePlanRepository;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.router.PlanRoutingCacheService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.context.event.ApplicationReadyEvent;
import org.springframework.context.event.EventListener;
import org.springframework.stereotype.Component;

import java.util.Arrays;
import java.util.List;
import java.util.concurrent.Executor;

/**
 * 识别服务启动预热：预填能力域与方案路由缓存，消化首请求 Mongo 回源。
 *
 * <p>预热在 {@link ApplicationReadyEvent} 后异步执行（不阻塞启动），全程容错：
 * 单项失败（如能力域未配置、方案路由为空）不影响其他项与整体启动。</p>
 *
 * @author mallcoo
 */
@Component
public class InferenceWarmupService {
    private static final Logger logger = LoggerFactory.getLogger(InferenceWarmupService.class);

    /** 全部识别能力域 code（由 CapabilityEnum 枚举统一维护，新增能力域自动纳入预热） */
    private static final List<String> CAPABILITY_CODES = Arrays.stream(CapabilityEnum.values())
            .map(CapabilityEnum::getCode).toList();

    @Autowired
    private CapabilityIdResolver capabilityIdResolver;
    @Autowired
    private ModelEnginePlanRepository planRepository;
    @Autowired
    private PlanRoutingCacheService planRoutingCacheService;
    @Autowired
    @Qualifier("lightweightExecutor")
    private Executor lightweightExecutor;

    /**
     * 应用就绪后异步预热缓存（不阻塞启动）。
     */
    @EventListener(ApplicationReadyEvent.class)
    public void warmup() {
        AsyncUtil.run(this::doWarmup, lightweightExecutor);
    }

    /**
     * 预热主流程：1. 能力域缓存 2. 在线方案路由缓存。
     */
    private void doWarmup() {
        long start = System.currentTimeMillis();
        int capCount = warmupCapabilities();
        int routeCount = warmupPlanRoutings();
        logger.info("识别服务预热完成 capability={} planRouting={} cost={}ms",
                capCount, routeCount, System.currentTimeMillis() - start);
    }

    /**
     * 预热能力域 code→id 缓存（回源 Mongo + 回填 Redis）。
     * 未配置/停用的能力域 resolveId 抛 BizException，静默跳过。
     *
     * @return 成功预热的能力域数量
     */
    private int warmupCapabilities() {
        int count = 0;
        for (String code : CAPABILITY_CODES) {
            Boolean ok = TryUtil.supplyQuietly(() -> {
                capabilityIdResolver.resolveId(code);
                return Boolean.TRUE;
            }, Boolean.FALSE);
            if (Boolean.TRUE.equals(ok)) {
                count++;
            }
        }
        return count;
    }

    /**
     * 预热在线方案路由缓存（回源 Mongo 三表组装 + 回填 Redis）。
     * 单个方案路由为空/组装失败静默跳过。
     *
     * @return 成功预热的方案路由数量
     */
    private int warmupPlanRoutings() {
        List<Long> planIds = TryUtil.supplyQuietly(planRepository::getOnlinePlanIds, List.of());
        int count = 0;
        for (Long planId : planIds) {
            Boolean ok = TryUtil.supplyQuietly(() -> {
                planRoutingCacheService.resolvePlanRouting(planId);
                return Boolean.TRUE;
            }, Boolean.FALSE);
            if (Boolean.TRUE.equals(ok)) {
                count++;
            }
        }
        return count;
    }
}
