package com.jd.mallcoo.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ChangeTypeEnum;
import com.jd.mallcoo.common.enums.model.EntityTypeEnum;
import com.jd.mallcoo.common.enums.model.PlanStatusEnum;
import com.jd.mallcoo.common.enums.model.PlanTypeEnum;
import com.jd.mallcoo.common.enums.model.RouteStatusEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.mp.contract.PlanPageListRequest;
import com.jd.mallcoo.mp.contract.PlanSaveRequest;
import com.jd.mallcoo.mp.contract.vo.PlanVo;
import com.jd.mallcoo.mp.objmapping.PlanMapping;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.pojo.mongo.model.PlanRoute;
import com.jd.mallcoo.mp.repository.PlanRepository;
import com.jd.mallcoo.mp.repository.RouteRepository;
import com.jd.mallcoo.mp.repository.SubscriptionRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 方案服务
 *
 * @author mallcoo
 */
@Service
public class PlanService {
    private static final Logger logger = LoggerFactory.getLogger(PlanService.class);

    @Autowired
    private PlanRepository planRepository;
    @Autowired
    private RouteRepository routeRepository;
    @Autowired
    private SubscriptionRepository subscriptionRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;

    /**
     * 分页查询方案列表
     */
    public Pager<PlanVo> getPageList(PlanPageListRequest request) {
        Pager<PlanVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        Pager<ModelEnginePlan> pager = planRepository.getPageList(
                request.getStatus(), request.getType(),
                request.getPageIndex(), request.getPageSize());
        if (pager.getTotalCount() > 0) {
            List<PlanVo> voList = PlanMapping.INSTANCE.toVoList(pager.getData());
            voPager.setData(voList);
            voPager.setTotalCount(pager.getTotalCount());
        }
        return voPager;
    }

    /**
     * 保存方案（新增或更新），含 routes 引用校验 + 变更日志
     */
    public void save(PlanSaveRequest request) {
        // 1. 校验 routes[].routeId 存在
        if (CollUtil.isNotEmpty(request.getRoutes())) {
            for (PlanRoute pr : request.getRoutes()) {
                if (routeRepository.getById(pr.getRouteId()) == null) {
                    throw new BizException(CodeEnum.MODEL_PLAN_ROUTE_NOT_EXIST);
                }
            }
        }
        // 2. 同 plan 内 capabilityId 唯一
        if (CollUtil.isNotEmpty(request.getRoutes())) {
            Set<Long> capIds = request.getRoutes().stream()
                    .map(PlanRoute::getCapabilityId)
                    .collect(Collectors.toSet());
            if (capIds.size() != request.getRoutes().size()) {
                throw new BizException(CodeEnum.MODEL_PLAN_CAPABILITY_DUPLICATE);
            }
        }
        // 3. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEnginePlan entity = AuthRepUtil.initializeCreate(() -> {
                ModelEnginePlan e = PlanMapping.INSTANCE.toEntity(request);
                e.setStatus(PlanStatusEnum.DRAFT.getCode());
                return e;
            });
            planRepository.insert(entity);
            changeLogService.record(EntityTypeEnum.PLAN.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return;
        }
        // 4. 更新
        ModelEnginePlan before = planRepository.getById(request.getId());
        if (before == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        planRepository.updatePlan(request);
        ModelEnginePlan after = planRepository.getById(request.getId());
        changeLogService.record(EntityTypeEnum.PLAN.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, after, null);
        cacheInvalidationService.evictPlanRouting(request.getId());
    }

    /** 上线：status 须为草稿或停用；校验引用路由仍为上线 */
    public void online(Long id) {
        ModelEnginePlan plan = planRepository.getById(id);
        if (plan == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (plan.getStatus() != PlanStatusEnum.DRAFT.getCode()
                && plan.getStatus() != PlanStatusEnum.OFFLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        // 方案上线时校验引用路由仍为上线
        if (CollUtil.isNotEmpty(plan.getRoutes())) {
            for (PlanRoute pr : plan.getRoutes()) {
                ModelEngineRoute route = routeRepository.getById(pr.getRouteId());
                if (route == null || route.getStatus() != RouteStatusEnum.ONLINE.getCode()) {
                    throw new BizException(CodeEnum.MODEL_PLAN_ROUTE_NOT_ONLINE);
                }
            }
        }
        planRepository.updateStatus(id, PlanStatusEnum.ONLINE.getCode());
        ModelEnginePlan after = planRepository.getById(id);
        changeLogService.record(EntityTypeEnum.PLAN.getCode(), id,
                ChangeTypeEnum.ONLINE.getCode(), plan, after, List.of("status"));
        cacheInvalidationService.evictPlanRouting(id);
    }

    /** 停用：status 须为上线；默认方案不可停用；被生效订阅引用时不可停用 */
    public void offline(Long id) {
        ModelEnginePlan plan = planRepository.getById(id);
        if (plan == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (plan.getStatus() != PlanStatusEnum.ONLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        // 默认方案不可停用
        if (Boolean.TRUE.equals(plan.getDefaultFlag())) {
            throw new BizException(CodeEnum.MODEL_PLAN_DEFAULT_PROTECTED);
        }
        // 方案被生效订阅引用时不可停用
        List<Long> mallIds = subscriptionRepository.getMallIdsByPlanId(id);
        if (CollUtil.isNotEmpty(mallIds)) {
            throw new BizException(CodeEnum.MODEL_PLAN_IN_USE);
        }
        planRepository.updateStatus(id, PlanStatusEnum.OFFLINE.getCode());
        ModelEnginePlan after = planRepository.getById(id);
        changeLogService.record(EntityTypeEnum.PLAN.getCode(), id,
                ChangeTypeEnum.OFFLINE.getCode(), plan, after, List.of("status"));
        cacheInvalidationService.evictPlanRouting(id);
    }

    /** 设默认：测试方案不可设默认 + 默认唯一约束 + 清已订阅 mallId 的 mall_plan 缓存 */
    public void setDefault(Long id) {
        ModelEnginePlan plan = planRepository.getById(id);
        if (plan == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (plan.getType() == PlanTypeEnum.TEST.getCode()) {
            throw new BizException(CodeEnum.MODEL_PLAN_TEST_DEFAULT_FORBIDDEN);
        }
        if (plan.getStatus() != PlanStatusEnum.ONLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        // clearOldDefault + updateDefault 非原子：并发 setDefault 理论上可能产生多默认方案。
        // 本接口为低频后台运营操作，经评审决定接受该并发风险，不做加锁或唯一索引兜底。
        // 影响：getDefaultPlan 用 super.get 取首条，多默认时仅返回一条，不影响调用方语义。
        planRepository.clearOldDefault(id);
        planRepository.updateDefault(id, true);
        changeLogService.record(EntityTypeEnum.PLAN.getCode(), id,
                ChangeTypeEnum.UPDATE.getCode(), plan, null, List.of("defaultFlag"));
        // 清已订阅 mallId 集合的 mall_plan key
        List<Long> mallIds = subscriptionRepository.getMallIdsByPlanId(id);
        if (CollUtil.isNotEmpty(mallIds)) {
            mallIds.forEach(cacheInvalidationService::evictMallPlan);
        }
    }

    /**
     * 删除方案（软删除：biz_status → DELETED）；默认方案不可删除；被任意订阅引用时不可删除
     */
    public void delete(Long id) {
        ModelEnginePlan before = planRepository.getById(id);
        if (before == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (before.getStatus() == PlanStatusEnum.ONLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_PLAN_ONLINE_DELETE_FORBIDDEN);
        }
        // 默认方案不可删除
        if (Boolean.TRUE.equals(before.getDefaultFlag())) {
            throw new BizException(CodeEnum.MODEL_PLAN_DEFAULT_PROTECTED);
        }
        // 方案被任意订阅引用时不可删除
        if (subscriptionRepository.existsByPlanId(id)) {
            throw new BizException(CodeEnum.MODEL_PLAN_IN_USE);
        }
        planRepository.deleteLogic(id);
        ModelEnginePlan after = new ModelEnginePlan();
        after.setId(id);
        after.setBizStatus(BizStatusEnum.DELETED.getCode());
        changeLogService.record(EntityTypeEnum.PLAN.getCode(), id,
                ChangeTypeEnum.DELETE.getCode(), before, after, List.of("biz_status"));
        cacheInvalidationService.evictPlanRouting(id);
    }
}
