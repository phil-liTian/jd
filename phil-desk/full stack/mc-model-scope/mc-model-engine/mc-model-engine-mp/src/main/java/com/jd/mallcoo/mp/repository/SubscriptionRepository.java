package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.model.SubscriptionStatusEnum;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineSubscription;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author mallcoo
 */
@Repository
public class SubscriptionRepository extends BaseRepository<ModelEngineSubscription, Long> {

    /**
     * 分页查询订阅列表（按条件过滤 + count 先行 + offset/limit 分页 + _id 降序）
     */
    public Pager<ModelEngineSubscription> getPageList(Long mallId, Long planId, Integer status, int pageIndex, int pageSize) {
        Query query = buildPageQuery(mallId, planId, status);
        long totalCount = super.count(query);
        Pager<ModelEngineSubscription> pager = new Pager<>(pageIndex, pageSize);
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.DESC, "_id"));
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    private Query buildPageQuery(Long mallId, Long planId, Integer status) {
        Query query = generateNormalQuery();
        if (mallId != null) {
            query.addCriteria(Criteria.where("mall_id").is(mallId));
        }
        if (planId != null) {
            query.addCriteria(Criteria.where("plan_id").is(planId));
        }
        if (status != null) {
            query.addCriteria(Criteria.where("status").is(status));
        }
        return query;
    }

    /**
     * 查 mallId + status=1 生效订阅
     */
    public ModelEngineSubscription getEffectiveByMall(Long mallId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        return super.get(query);
    }

    /**
     * 切换时旧订阅置失效
     */
    public void deactivateByMall(Long mallId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", SubscriptionStatusEnum.INEFFECTIVE.getCode());
        super.updateOne(query, update);
    }

    /**
     * 切换方案：在本条生效订阅上更新 plan_id 等字段
     */
    public void switchPlan(Long mallId, Long planId, String mallName, String description) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        Update update = AuthRepUtil.buildUpdate();
        update.set("plan_id", planId);
        update.set("mall_name", mallName);
        update.set("effective_time", LocalDateTime.now());
        if (description != null) {
            update.set("description", description);
        }
        super.updateOne(query, update);
    }

    /**
     * 按主键查询
     */
    public ModelEngineSubscription getById(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        return super.get(query);
    }

    /**
     * 查订阅某 plan 的 mallId 集合（设默认清缓存用）
     */
    public List<Long> getMallIdsByPlanId(Long planId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("plan_id").is(planId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        List<ModelEngineSubscription> list = super.getList(query);
        return BaseEntityUtil.toList(list, ModelEngineSubscription::getMallId);
    }

    /**
     * 是否存在引用该 plan 的订阅（任意状态）
     */
    public boolean existsByPlanId(Long planId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("plan_id").is(planId));
        return super.count(query) > 0;
    }

    /**
     * 逻辑删除（biz_status → DELETED）
     */
    public void deleteLogic(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("biz_status", BizStatusEnum.DELETED.getCode());
        super.updateOne(query, update);
    }
}
