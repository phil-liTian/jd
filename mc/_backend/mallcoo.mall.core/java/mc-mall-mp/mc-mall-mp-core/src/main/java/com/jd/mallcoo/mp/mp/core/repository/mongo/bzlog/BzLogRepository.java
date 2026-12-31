package com.jd.mallcoo.mp.mp.core.repository.mongo.bzlog;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BzLogBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.BzLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 业务日志 Repository
 * 对应 .NET: Mallcoo.BzLog.MP.Repository.BzLogRepository
 * <p>
 * 操作 BzLog 数据库，提供日志列表分页查询、详情查询、对比查询、内容更新等功能。
 * 遵循 count-first 分页优化模式：先统计总数再分页查询数据。
 *
 * @author mallcoo
 */
@Repository
public class BzLogRepository extends BzLogBaseRepository<BzLog, String> {

    // ==================== MongoDB 字段常量（值指向 .NET 存储的 PascalCase 字段名） ====================
    private static final String id = "_id";
    private static final String mallId = "MallID";
    private static final String operateTime = "OperateTime";
    private static final String bzTypeId = "BzTypeID";
    private static final String bzRefId = "BzRefID";
    private static final String tableName = "TableName";
    private static final String operator = "Operator";
    private static final String content = "Content";
    private static final String tableNameCn = "TableNameCN";

    /**
     * 分页查询业务日志列表
     * 对应 .NET: BzLogRepository.GetBzLogList
     * <p>
     * 条件：mallId 必填，startTime/endTime/bzTypeId/bzRefId/tableName/operator 可选，
     * operator 为模糊查询（Contains），按操作时间降序排列。
     *
     * @param condition 查询条件
     * @return 分页结果
     */
    public Pager<BzLog> findListByPage(BzLogQueryCondition condition) {
        Query query = buildQuery(condition, true);
        return executePagedQuery(query, condition);
    }

    /**
     * 分页查询业务日志列表（对比全部视图，mallId 可选）
     * 对应 .NET: BzLogRepository.GetLogList
     * <p>
     * 与 findListByPage 的区别：mallId 为可选条件，用于跨商场对比全部日志视图。
     *
     * @param condition 查询条件
     * @return 分页结果
     */
    public Pager<BzLog> findListByPageForCompare(BzLogQueryCondition condition) {
        Query query = buildQuery(condition, false);
        return executePagedQuery(query, condition);
    }

    /**
     * 按主键ID查询单条日志
     *
     * @param logId 日志ID
     * @return 日志实体
     */
    public BzLog getById(String logId) {
        if (!StringUtils.hasText(logId)) {
            return null;
        }
        Query query = Query.query(Criteria.where(id).is(logId));
        return get(query);
    }

    /**
     * 按两个ID查询日志（用于选中两条对比），按操作时间降序，最多返回2条
     * 对应 .NET: BzLogService.GetLogDetailsAsync(firstId, secondId) 的查询部分
     *
     * @param firstId  第一条日志ID
     * @param secondId 第二条日志ID
     * @return 日志列表（按操作时间降序，最多2条）
     */
    public List<BzLog> findListByIds(String firstId, String secondId) {
        if (!StringUtils.hasText(firstId) || !StringUtils.hasText(secondId)) {
            return new ArrayList<>();
        }
        Query query = new Query();
        query.addCriteria(new Criteria().orOperator(
                Criteria.where(id).is(firstId),
                Criteria.where(id).is(secondId)));
        query.with(Sort.by(Sort.Direction.DESC, operateTime));
        query.limit(2);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 查询当前日志 + 临近的上一条日志（用于对比当前与上一条）
     * 对应 .NET: BzLogService.GetLogDetailsAsync(id, refid, tableName, operaTime) 的查询部分
     * <p>
     * 条件：ID 等于当前ID，或（BzRefID 等于 refId 且 TableName 等于 tableName 且 OperateTime 小于当前操作时间），
     * 按操作时间降序，最多返回2条。
     *
     * @param currentId   当前日志ID
     * @param refId       关联业务实体ID
     * @param tblName     表名
     * @param currentOperateTime 当前日志操作时间
     * @return 日志列表（按操作时间降序，最多2条）
     */
    public List<BzLog> findListForCompare(String currentId, String refId, String tblName, LocalDateTime currentOperateTime) {
        if (!StringUtils.hasText(tblName)) {
            return new ArrayList<>();
        }
        Query query = new Query();
        query.addCriteria(new Criteria().orOperator(
                Criteria.where(id).is(currentId),
                new Criteria().andOperator(
                        Criteria.where(bzRefId).is(refId),
                        Criteria.where(tableName).is(tblName),
                        Criteria.where(operateTime).lt(currentOperateTime))));
        query.with(Sort.by(Sort.Direction.DESC, operateTime));
        query.limit(2);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 更新日志的内容和表中文名
     * 对应 .NET: bzLogRepository.UpdateOneAsync(... Set(Content) Set(TableNameCN))
     * <p>
     * 用于持久化反射解析结果。
     *
     * @param logId      日志ID
     * @param newContent 内容
     * @param newTableNameCn 表中文名
     */
    public void updateContentAndTableNameCn(String logId, String newContent, String newTableNameCn) {
        Query query = new Query(Criteria.where(id).is(logId));
        Update update = new Update()
                .set(content, newContent)
                .set(tableNameCn, newTableNameCn);
        getMongoTemplate().updateFirst(query, update, BzLog.class);
    }

    /**
     * 插入业务日志
     * 对应 .NET: bzLogRepo.InsertAsync(bzLog)
     *
     * @param bzLog 业务日志
     */
    public void insert(BzLog bzLog) {
        super.insert(bzLog);
    }

    // ==================== 私有方法 ====================

    /**
     * 执行 count-first 分页查询
     *
     * @param query     查询条件（不含分页参数）
     * @param condition 查询条件对象（提供分页参数）
     * @return 分页结果
     */
    private Pager<BzLog> executePagedQuery(Query query, BzLogQueryCondition condition) {
        // 先统计总数（不包含分页参数）
        long total = getMongoTemplate().count(query, getEntityClass());

        // 再添加分页参数查询数据，按操作时间降序
        query.with(Sort.by(Sort.Direction.DESC, operateTime));
        query.skip((long) (condition.getPageIndex() - 1) * condition.getPageSize())
                .limit(condition.getPageSize());
        List<BzLog> list = getMongoTemplate().find(query, getEntityClass());

        return new Pager<>(condition.getPageIndex(), condition.getPageSize(), total, list);
    }

    /**
     * 根据查询条件构建 Query
     *
     * @param condition    查询条件
     * @param mallIdRequired mallId 是否为必填条件
     * @return 构建好的 Query
     */
    private Query buildQuery(BzLogQueryCondition condition, boolean mallIdRequired) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        if (condition.getMallId() != null) {
            criteriaList.add(Criteria.where(mallId).is(condition.getMallId()));
        } else if (mallIdRequired) {
            // mallId 必填但为空时，返回空结果
            criteriaList.add(Criteria.where(mallId).is(null));
        }
        if (condition.getStartTime() != null) {
            criteriaList.add(Criteria.where(operateTime).gte(condition.getStartTime()));
        }
        if (condition.getEndTime() != null) {
            criteriaList.add(Criteria.where(operateTime).lte(condition.getEndTime()));
        }
        if (condition.getBzTypeId() != null) {
            criteriaList.add(Criteria.where(bzTypeId).is(condition.getBzTypeId()));
        }
        if (StringUtils.hasText(condition.getOperator())) {
            // 对应 .NET: t.Operator.Contains(Operator)（大小写不敏感的子串匹配）
            Pattern pattern = Pattern.compile(Pattern.quote(condition.getOperator()), Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where(operator).regex(pattern));
        }
        if (StringUtils.hasText(condition.getBzRefId())) {
            criteriaList.add(Criteria.where(bzRefId).is(condition.getBzRefId()));
        }
        if (StringUtils.hasText(condition.getTableName())) {
            criteriaList.add(Criteria.where(tableName).is(condition.getTableName()));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }
        return query;
    }
}
