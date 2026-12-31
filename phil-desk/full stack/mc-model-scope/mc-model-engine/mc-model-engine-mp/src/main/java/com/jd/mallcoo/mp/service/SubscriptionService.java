package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ChangeTypeEnum;
import com.jd.mallcoo.common.enums.model.EntityTypeEnum;
import com.jd.mallcoo.common.enums.model.PlanStatusEnum;
import com.jd.mallcoo.common.enums.model.SubscriptionStatusEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.mp.contract.SubscriptionPageListRequest;
import com.jd.mallcoo.mp.contract.SubscriptionSaveRequest;
import com.jd.mallcoo.mp.contract.SubscriptionSwitchRequest;
import com.jd.mallcoo.mp.contract.vo.SubscriptionVo;
import com.jd.mallcoo.mp.objmapping.SubscriptionMapping;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineSubscription;
import com.jd.mallcoo.mp.repository.PlanRepository;
import com.jd.mallcoo.mp.repository.SubscriptionRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/**
 * 订阅服务
 *
 * @author mallcoo
 */
@Service
public class SubscriptionService {
    private static final Logger logger = LoggerFactory.getLogger(SubscriptionService.class);

    @Autowired
    private SubscriptionRepository subscriptionRepository;
    @Autowired
    private PlanRepository planRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;

    /**
     * 分页查询订阅列表
     */
    public Pager<SubscriptionVo> getPageList(SubscriptionPageListRequest request) {
        Pager<SubscriptionVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        Pager<ModelEngineSubscription> pager = subscriptionRepository.getPageList(
                request.getMallId(), request.getPlanId(), request.getStatus(),
                request.getPageIndex(), request.getPageSize());
        if (pager.getTotalCount() > 0) {
            List<SubscriptionVo> voList = SubscriptionMapping.INSTANCE.toVoList(pager.getData());
            voPager.setData(voList);
            voPager.setTotalCount(pager.getTotalCount());
        }
        return voPager;
    }

    /**
     * 订阅：方案须上线 + 旧生效订阅置失效 + 新建生效订阅
     */
    public void subscribe(SubscriptionSaveRequest request) {
        // 1. 方案上线校验
        ModelEnginePlan plan = planRepository.getById(request.getPlanId());
        if (plan == null || !Objects.equals(plan.getStatus(), PlanStatusEnum.ONLINE.getCode())) {
            throw new BizException(CodeEnum.MODEL_SUBSCRIPTION_PLAN_NOT_ONLINE);
        }
        // 2. 每商场唯一生效：旧订阅置失效
        ModelEngineSubscription oldSub = subscriptionRepository.getEffectiveByMall(request.getMallId());
        if (oldSub != null) {
            subscriptionRepository.deactivateByMall(request.getMallId());
            ModelEngineSubscription oldSubAfter = subscriptionRepository.getById(oldSub.getId());
            changeLogService.record(EntityTypeEnum.SUBSCRIPTION.getCode(), oldSub.getId(),
                    ChangeTypeEnum.UPDATE.getCode(), oldSub, oldSubAfter, List.of("status"));
        }
        // 3. 新建生效订阅
        ModelEngineSubscription entity = AuthRepUtil.initializeCreate(() -> {
            ModelEngineSubscription e = SubscriptionMapping.INSTANCE.toEntity(request);
            e.setStatus(SubscriptionStatusEnum.EFFECTIVE.getCode());
            e.setEffectiveTime(LocalDateTime.now());
            return e;
        });
        subscriptionRepository.insert(entity);
        changeLogService.record(EntityTypeEnum.SUBSCRIPTION.getCode(), entity.getId(),
                ChangeTypeEnum.SUBSCRIBE.getCode(), null, entity, null);
        cacheInvalidationService.evictMallPlan(request.getMallId());
    }

    /**
     * 切换订阅：在本条生效订阅上更新方案（不新增数据）
     */
    public void switchPlan(SubscriptionSwitchRequest request) {
        // 1. 方案上线校验
        ModelEnginePlan plan = planRepository.getById(request.getPlanId());
        if (plan == null || !Objects.equals(plan.getStatus(), PlanStatusEnum.ONLINE.getCode())) {
            throw new BizException(CodeEnum.MODEL_SUBSCRIPTION_PLAN_NOT_ONLINE);
        }
        // 2. 查当前生效订阅，不存在则报错
        ModelEngineSubscription before = subscriptionRepository.getEffectiveByMall(request.getMallId());
        if (before == null) {
            throw new BizException(CodeEnum.MODEL_SUBSCRIPTION_NO_EFFECTIVE);
        }
        // 3. 在本条数据上更新方案
        subscriptionRepository.switchPlan(request.getMallId(), request.getPlanId(),
                request.getMallName(), request.getDescription());
        ModelEngineSubscription after = subscriptionRepository.getById(before.getId());
        List<String> changedFields = new ArrayList<>(List.of("plan_id", "mall_name", "effective_time"));
        if (request.getDescription() != null) {
            changedFields.add("description");
        }
        changeLogService.record(EntityTypeEnum.SUBSCRIPTION.getCode(), before.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, after, changedFields);
        cacheInvalidationService.evictMallPlan(request.getMallId());
    }

    /**
     * 取消订阅：须有生效订阅
     */
    public void unsubscribe(Long mallId) {
        ModelEngineSubscription sub = subscriptionRepository.getEffectiveByMall(mallId);
        if (sub == null) {
            throw new BizException(CodeEnum.MODEL_SUBSCRIPTION_NO_EFFECTIVE);
        }
        subscriptionRepository.deactivateByMall(mallId);
        changeLogService.record(EntityTypeEnum.SUBSCRIPTION.getCode(), sub.getId(),
                ChangeTypeEnum.UNSUBSCRIBE.getCode(), sub, null, null);
        cacheInvalidationService.evictMallPlan(mallId);
    }

    /**
     * 删除订阅（软删除：biz_status → DELETED）；生效订阅不可删除，须先取消订阅
     */
    public void delete(Long id) {
        ModelEngineSubscription before = subscriptionRepository.getById(id);
        if (before == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        // 生效订阅不可删除，须先取消订阅
        if (before.getStatus() == SubscriptionStatusEnum.EFFECTIVE.getCode()) {
            throw new BizException(CodeEnum.MODEL_SUBSCRIPTION_EFFECTIVE_DELETE_FORBIDDEN);
        }
        subscriptionRepository.deleteLogic(id);
        ModelEngineSubscription after = new ModelEngineSubscription();
        after.setId(id);
        after.setBizStatus(BizStatusEnum.DELETED.getCode());
        changeLogService.record(EntityTypeEnum.SUBSCRIPTION.getCode(), id,
                ChangeTypeEnum.DELETE.getCode(), before, after, List.of("biz_status"));
        cacheInvalidationService.evictMallPlan(before.getMallId());
    }
}
