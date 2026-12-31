package com.jd.mallcoo.crm.mp.repository.mongo.dao;

import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.OpLogPageParam;
import com.jd.mallcoo.crm.pojo.OpLog;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-04-08
 */
@Component
public class OpLogDao {

    public static final String ID = "_id";
    public static final String GROUP_ID = "GroupId";
    public static final String PROJECT_ID = "ProjectId";
    public static final String TABLE_NAME = "TableName";
    public static final String BZ_REF_ID = "BizRefID";
    public static final String OPERATOR = "Operator";
    public static final String OPERATE_TIME = "OperateTime";

    @Autowired
    private MongoTemplate mongoTemplate;

    public OpLog getDetail(@NotBlank @NotNull String id) {
        Criteria criteria = Criteria.where(ID).is(id);
        OpLog opLog = mongoTemplate.findOne(new Query(criteria), OpLog.class);
        return opLog;
    }

    public Page<OpLog> getPageList(@NotNull OpLogPageParam param) {
        Criteria criteria = buildCriteria(param);
        Query countQuery = new Query(criteria);
        long totalCount = mongoTemplate.count(countQuery, OpLog.class);

        List<OpLog> list = new ArrayList<>();
        if (totalCount > 0L) {
            Query pageQuery = buildPageQuery(countQuery, param.getPageIndex(), param.getPageSize());
            list = mongoTemplate.find(pageQuery, OpLog.class);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    public List<OpLog> getList(@NotNull String id, @NotNull String bzRefId, @NotNull String tableName, @NotNull LocalDateTime operateTime) {
        Query query = buildQuery(id, bzRefId, tableName, operateTime);
        return mongoTemplate.find(query, OpLog.class);
    }

    public List<OpLog> getList(@NotNull String firstId, @NotNull String secondId) {
        Query query = buildQuery(firstId, secondId);
        return mongoTemplate.find(query, OpLog.class);
    }

    private Criteria buildCriteria(OpLogPageParam param) {
        Criteria criteria = new Criteria();
        if (param.getGroupId() != null && param.getGroupId() > 0) {
            criteria.and(GROUP_ID).is(param.getGroupId());
        }
        if (param.getProjectId() != null && param.getProjectId() > 0) {
            criteria.and(PROJECT_ID).is(param.getProjectId());
        }
        if (StringUtils.isNotBlank(param.getTableName())) {
            criteria.and(TABLE_NAME).is(param.getTableName());
        }
        if (StringUtils.isNotBlank(param.getBizRefId())) {
            criteria.and(BZ_REF_ID).is(param.getBizRefId());
        }
        if (StringUtils.isNotBlank(param.getOperator())) {
            criteria.and(OPERATOR).is(param.getOperator());
        }
        Criteria operateTimeStartTimeCriteria = new Criteria();
        if (param.getOperateTimeStart() != null) {
            operateTimeStartTimeCriteria = Criteria.where(OPERATE_TIME).gte(param.getOperateTimeStart());
        }
        Criteria operateTimeEndTimeCriteria = new Criteria();
        if (param.getOperateTimeEnd() != null) {
            operateTimeEndTimeCriteria = Criteria.where(OPERATE_TIME).lte(param.getOperateTimeEnd());
        }
        criteria.andOperator(operateTimeStartTimeCriteria, operateTimeEndTimeCriteria);

        return criteria;
    }

    private Query buildPageQuery(Query query, int pageIndex, int pageSize) {
        query.with(Sort.by(Sort.Direction.DESC, ID))
                .skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);
        return query;
    }

    private Query buildPageQuery(Query query, int pageIndex, int pageSize, Sort sort) {
        query.with(sort)
                .skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);
        return query;
    }

    private Query buildQuery(String id, String bzRefId, String tableName, LocalDateTime operateTime) {
        Criteria firstCriteria = Criteria.where(ID).is(id);
        Criteria secondCriteria = new Criteria()
                .and(TABLE_NAME).is(tableName)
                .and(BZ_REF_ID).is(bzRefId)
                .and(OPERATE_TIME).lt(operateTime);

        Criteria criteria = new Criteria();
        criteria.orOperator(firstCriteria, secondCriteria);

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, OPERATE_TIME)).limit(2);

        return query;
    }

    private Query buildQuery(String firstId, String secondId) {
        Criteria criteria = new Criteria();
        criteria.orOperator(Criteria.where(ID).is(firstId), Criteria.where(ID).is(secondId));

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, OPERATE_TIME)).limit(2);

        return query;
    }
}
