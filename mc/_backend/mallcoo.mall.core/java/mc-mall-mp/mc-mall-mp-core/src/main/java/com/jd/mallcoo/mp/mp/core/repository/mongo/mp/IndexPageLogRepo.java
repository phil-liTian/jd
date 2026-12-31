package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageLog;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 首页页面日志 Repository
 * 对应 .NET: IndexPageLogRepo
 */
@Repository
public class IndexPageLogRepo extends SPMallBaseRepository<IndexPageLog, Long> {

    /** MongoDB 字段常量 */
    private static final String FIELD_ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String PLAT_FORM = "PlatForm";
    private static final String PAGE_TYPE = "PageType";
    private static final String CREATE_TIME = "CreateTime";

    /**
     * 根据商场ID查询日志列表，按创建时间降序排序
     *
     * @param mallID 商场ID
     * @return 日志列表
     */
    public List<IndexPageLog> findByMallIDOrderByCreateTimeDesc(Long mallID) {
        Query query = Query.query(Criteria.where(MALL_ID).is(mallID))
                .with(Sort.by(Sort.Direction.DESC, CREATE_TIME));
        return getMongoTemplate().find(query, IndexPageLog.class);
    }

    /**
     * 根据条件统计日志数量
     *
     * @param condition 查询条件
     * @return 日志总数
     */
    public long countByCondition(IndexPageLogQueryCondition condition) {
        Query query = buildQuery(condition);
        return getMongoTemplate().count(query, IndexPageLog.class);
    }

    /**
     * 根据条件查询日志列表（分页）
     *
     * @param condition 查询条件
     * @return 日志列表
     */
    public List<IndexPageLog> findListByCondition(IndexPageLogQueryCondition condition) {
        Query query = buildQuery(condition);

        // 处理排序
        String actualSortField = condition.getSortField() != null && !condition.getSortField().isEmpty()
                ? condition.getSortField() : CREATE_TIME;
        Sort.Direction direction = "asc".equalsIgnoreCase(condition.getSortDirection())
                ? Sort.Direction.ASC : Sort.Direction.DESC;
        query.with(Sort.by(direction, actualSortField));

        // 处理分页
        int page = condition.getPageIndex() != null && condition.getPageIndex() > 0
                ? condition.getPageIndex() - 1 : 0;
        int size = condition.getPageSize() != null && condition.getPageSize() > 0
                ? condition.getPageSize() : 10;
        query.with(PageRequest.of(page, size));

        return getMongoTemplate().find(query, IndexPageLog.class);
    }

    /**
     * 构建查询条件
     *
     * @param condition 查询条件
     * @return Query对象
     */
    private Query buildQuery(IndexPageLogQueryCondition condition) {
        Query query = new Query();

        if (condition.getMallID() != null) {
            query.addCriteria(Criteria.where(MALL_ID).is(condition.getMallID()));
        }
        if (condition.getPlatForm() != null) {
            query.addCriteria(Criteria.where(PLAT_FORM).is(condition.getPlatForm()));
        }
        if (condition.getPageType() != null) {
            query.addCriteria(Criteria.where(PAGE_TYPE).is(condition.getPageType()));
        }

        return query;
    }
}