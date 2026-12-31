package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.model.RouteStatusEnum;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.contract.RouteSaveRequest;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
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
public class RouteRepository extends BaseRepository<ModelEngineRoute, Long> {

    /**
     * 分页查询路由模板列表（按条件过滤 + offset/limit 分页 + _id 降序）
     */
    public Pager<ModelEngineRoute> getPageList(Long capabilityId, Integer status, int pageIndex, int pageSize) {
        Query query = buildPageQuery(capabilityId, status);
        long totalCount = super.count(buildPageQuery(capabilityId, status));
        Pager<ModelEngineRoute> pager = new Pager<>(pageIndex, pageSize);
        pager.setTotalCount(totalCount);
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.ASC, "_id"));
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            pager.setData(super.getList(query));
        }
        return pager;
    }

    private Query buildPageQuery(Long capabilityId, Integer status) {
        Query query = generateNormalQuery();
        if (capabilityId != null) {
            query.addCriteria(Criteria.where("capability_id").is(capabilityId));
        }
        if (status != null) {
            query.addCriteria(Criteria.where("status").is(status));
        }
        return query;
    }

    /**
     * 查某能力域上线模板（唯一约束校验）
     */
    public ModelEngineRoute getOnlineByCapability(Long capabilityId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("capability_id").is(capabilityId));
        query.addCriteria(Criteria.where("status").is(RouteStatusEnum.ONLINE.getCode()));
        return super.get(query);
    }

    /**
     * 反查 fields 引用该 fieldCode 的 route（缓存清理用）
     */
    public List<ModelEngineRoute> getRoutesReferencingFieldCode(Integer fieldCode) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("fields.field_code").is(fieldCode));
        return super.getList(query);
    }

    /**
     * 反查 fields 引用该 version 的 route（缓存清理用）
     */
    public List<ModelEngineRoute> getRoutesReferencingVersion(Long versionId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("fields.model_version_id").is(versionId));
        return super.getList(query);
    }

    /**
     * 反查某能力域的所有路由模板（引用校验用）
     */
    public List<ModelEngineRoute> getRoutesByCapabilityId(Long capabilityId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("capability_id").is(capabilityId));
        return super.getList(query);
    }

    /**
     * 按主键查询
     */
    public ModelEngineRoute getById(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        return super.get(query);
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
     * 更新路由模板（Service 不构建 Update）
     */
    public void updateRoute(RouteSaveRequest request) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(request.getId()));
        Update update = AuthRepUtil.buildUpdate();
        update.set("capability_id", request.getCapabilityId());
        update.set("name", request.getName());
        update.set("version", request.getVersion());
        update.set("description", request.getDescription());
        update.set("fields", request.getFields());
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
