package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.model.PlanStatusEnum;
import com.jd.mallcoo.common.enums.model.PlanTypeEnum;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.contract.PlanSaveRequest;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author mallcoo
 */
@Repository
public class PlanRepository extends BaseRepository<ModelEnginePlan, Long> {

    /**
     * 分页查询方案列表（按条件过滤 + 先 count 后分页 + _id 降序）
     */
    public Pager<ModelEnginePlan> getPageList(Integer status, Integer type, int pageIndex, int pageSize) {
        Query query = buildPageQuery(status, type);
        long totalCount = super.count(query);
        Pager<ModelEnginePlan> pager = new Pager<>(pageIndex, pageSize);
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.ASC, "_id"));
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    private Query buildPageQuery(Integer status, Integer type) {
        Query query = generateNormalQuery();
        if (status != null) {
            query.addCriteria(Criteria.where("status").is(status));
        }
        if (type != null) {
            query.addCriteria(Criteria.where("type").is(type));
        }
        return query;
    }

    /**
     * 查默认方案 type=1 & is_default=true & status=1
     */
    public ModelEnginePlan getDefaultPlan() {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()));
        query.addCriteria(Criteria.where("is_default").is(true));
        query.addCriteria(Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode()));
        return super.get(query);
    }

    /**
     * 反查 routes 引用该 route 的 plan（缓存清理用）
     */
    public List<ModelEnginePlan> getPlansReferencingRoute(Long routeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("routes.route_id").is(routeId));
        return super.getList(query);
    }

    /**
     * 设新默认时取消旧默认
     */
    public void clearOldDefault(Long excludeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()));
        query.addCriteria(Criteria.where("is_default").is(true));
        query.addCriteria(Criteria.where("_id").ne(excludeId));
        Update update = AuthRepUtil.buildUpdate();
        update.set("is_default", false);
        super.updateOne(query, update);
    }

    /**
     * 状态流转
     */
    public void updateStatus(Long id, Integer status) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", status);
        super.updateOne(query, update);
    }

    /**
     * 更新默认标记
     */
    public void updateDefault(Long id, Boolean isDefault) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("is_default", isDefault);
        super.updateOne(query, update);
    }

    /**
     * 按主键查询
     */
    public ModelEnginePlan getById(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        return super.get(query);
    }

    /**
     * 更新方案（Service 不构建 Update）
     */
    public void updatePlan(PlanSaveRequest request) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(request.getId()));
        Update update = AuthRepUtil.buildUpdate();
        update.set("name", request.getName());
        update.set("version", request.getVersion());
        update.set("description", request.getDescription());
        update.set("routes", request.getRoutes());
        update.set("type", request.getType());
        super.updateOne(query, update);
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
