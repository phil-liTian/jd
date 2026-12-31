package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.common.enums.model.RouteStatusEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.Collections;
import java.util.List;

/**
 * 路由模板仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineRouteRepository extends BaseRepository<ModelEngineRoute, Long> {

    /** 按 id 列表批量查询路由模板（投影：路由组装实际用到的字段） */
    public List<ModelEngineRoute> getByIds(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Collections.emptyList();
        }
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        query.fields().include("capability_id", "version", "fields");
        return super.getList(query);
    }

    /** 按 id 列表批量查询上线路由模板（投影：路由组装实际用到的字段） */
    public List<ModelEngineRoute> getOnlineByIds(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Collections.emptyList();
        }
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        query.addCriteria(Criteria.where("status").is(RouteStatusEnum.ONLINE.getCode()));
        query.fields().include("capability_id", "version", "fields");
        return super.getList(query);
    }
}
