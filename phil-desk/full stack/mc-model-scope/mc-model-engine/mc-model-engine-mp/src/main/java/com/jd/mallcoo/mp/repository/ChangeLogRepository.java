package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineChangeLog;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author mallcoo
 */
@Repository
public class ChangeLogRepository extends BaseRepository<ModelEngineChangeLog, Long> {

    /**
     * 分页查询变更日志列表（先 count 后查数据，返回 Pager）
     */
    public Pager<ModelEngineChangeLog> getPageList(Integer entityType, Long entityId, Integer changeType,
                                                    LocalDateTime startTime, LocalDateTime endTime,
                                                    int pageIndex, int pageSize) {
        Query query = buildPageQuery(entityType, entityId, changeType, startTime, endTime);
        long totalCount = super.count(query);
        Pager<ModelEngineChangeLog> pager = new Pager<>(pageIndex, pageSize);
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.DESC, "_id"));
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    private Query buildPageQuery(Integer entityType, Long entityId, Integer changeType,
                                 LocalDateTime startTime, LocalDateTime endTime) {
        Query query = generateNormalQuery();
        if (entityType != null) {
            query.addCriteria(Criteria.where("entity_type").is(entityType));
        }
        if (entityId != null) {
            query.addCriteria(Criteria.where("entity_id").is(entityId));
        }
        if (changeType != null) {
            query.addCriteria(Criteria.where("change_type").is(changeType));
        }
        if (startTime != null && endTime != null) {
            query.addCriteria(new Criteria().andOperator(
                Criteria.where("create_time").gte(startTime),
                Criteria.where("create_time").lte(endTime)
            ));
        }
        return query;
    }

    /**
     * 插入变更日志
     */
    public void insert(ModelEngineChangeLog log) {
        super.insert(log);
    }
}
