package com.jd.mallcoo.crm.mp.repository.mongo.dao;

import com.jd.mallcoo.crm.mp.contract.request.OpLogDefaultDiffRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.OpLogPageParam;
import com.jd.mallcoo.crm.pojo.OpLogSaas;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2022-09-14
 */
@Component
public class OpLogSaasDao {
    public static final String ID = "_id";
    public static final String GROUP_ID = "GroupID";
    public static final String PROJECT_ID = "MallID";
    public static final String TABLE_NAME = "TableName";
    public static final String BZ_REF_ID = "BzRefID";
    public static final String OPERATOR = "Operator";
    public static final String OPERATE_TIME = "OperateTime";
    /**
     * 业务日志类型ID，在MP后台添加后，测试环境与生产环境一致。
     */
    public static final int CRM_BZLOG_TYPE = 43;

    @Autowired
    private MongoTemplate mongoTemplate;

    public OpLogSaas getDetail(@NotBlank @NotNull String id) {
        Criteria criteria = Criteria.where(ID).is(id).and("BzTypeID").is(CRM_BZLOG_TYPE);
        OpLogSaas opLog = mongoTemplate.findOne(new Query(criteria), OpLogSaas.class);
        return opLog;
    }

    public Page<OpLogSaas> getPageList(@NotNull OpLogPageParam param) {
        Criteria criteria = buildCriteria(param);
        Query countQuery = new Query(criteria);
        long totalCount = mongoTemplate.count(countQuery, OpLogSaas.class);

        List<OpLogSaas> list = new ArrayList<>();
        if (totalCount > 0L) {
            Query pageQuery = buildPageQuery(countQuery, param.getPageIndex(), param.getPageSize());
            list = mongoTemplate.find(pageQuery, OpLogSaas.class);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    public List<OpLogSaas> getList(OpLogDefaultDiffRequest request) {
        Criteria firstCriteria = Criteria.where(ID).is(request.getId());
        OpLogSaas firstOpLog = mongoTemplate.findOne(Query.query(firstCriteria), OpLogSaas.class);

        Criteria secondCriteria = new Criteria()
                .and(TABLE_NAME).is(request.getTableName())
                .and(BZ_REF_ID).is(request.getBizRefId())
                .and(OPERATE_TIME).lt(request.getOperateTime());
        if (firstOpLog.getGroupId() > 0L) {
            secondCriteria.and("GroupID").is(firstOpLog.getGroupId());
        }
        if (firstOpLog.getProjectId() > 0L) {
            secondCriteria.and("MallID").is(firstOpLog.getProjectId());
        }

        OpLogSaas secondOpLog = mongoTemplate.findOne(Query.query(secondCriteria).with(Sort.by(Sort.Direction.DESC, OPERATE_TIME)), OpLogSaas.class);

        List<OpLogSaas> list = new ArrayList<>();
        list.add(firstOpLog);
        if (secondOpLog != null) {
            list.add(secondOpLog);
        }

        return list;
    }

    public List<OpLogSaas> getList(@NotNull String firstId, @NotNull String secondId) {
        Query query = buildQuery(firstId, secondId);
        return mongoTemplate.find(query, OpLogSaas.class);
    }

    private Criteria buildCriteria(OpLogPageParam param) {
        Criteria criteria = Criteria.where("BzTypeID").is(CRM_BZLOG_TYPE);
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

    private Query buildQuery(String firstId, String secondId) {
        Criteria criteria = new Criteria();
        criteria.orOperator(Criteria.where(ID).is(firstId), Criteria.where(ID).is(secondId));

        Criteria criteria1 = Criteria.where("BzTypeID").is(CRM_BZLOG_TYPE);
        Criteria criteria2 = new Criteria();
        criteria2.andOperator(criteria, criteria1);

        Query query = new Query(criteria2);
        query.with(Sort.by(Sort.Direction.DESC, OPERATE_TIME)).limit(2);

        return query;
    }
}