package com.jd.paas.custom.mp.core.repository.mongo.enterprise;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseListRequest;
import com.jd.paas.custom.pojo.mongo.enterprise.Enterprise;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import com.mongodb.client.result.UpdateResult;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;
import java.util.regex.Pattern;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业档案仓储
 */
@Repository
public class EnterpriseRepository extends GrandJoyBaseRepository<Enterprise, Long> {

    /**
     * 按ID查询
     */
    public Enterprise findById(long id) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false);
        return queryOne(criteria);
    }

    /**
     * 按统一社会信用代码查询（集团内唯一校验；excludeId 用于编辑时排除自身）
     */
    public Enterprise findByCreditCode(Long groupId, String creditCode, Long excludeId) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("groupId").is(groupId)
                .and("creditCode").is(creditCode);
        if (excludeId != null && excludeId > 0) {
            criteria.and(DBConst.ID).ne(excludeId);
        }
        return queryOne(criteria);
    }

    /**
     * 企业列表分页（原始实体，在职员工数由 service 聚合）
     */
    public Pager<Enterprise> findPage(EnterpriseListRequest request, Long groupId) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("groupId").is(groupId);
        if (StringUtils.isNotBlank(request.getEnterpriseName())) {
            criteria.and("enterpriseName").regex(Pattern.compile(Pattern.quote(request.getEnterpriseName()), Pattern.CASE_INSENSITIVE));
        }
        if (request.getArchiveStatus() != null && request.getArchiveStatus() > 0) {
            criteria.and("archiveStatus").is(request.getArchiveStatus());
        }
        if (request.getEnterpriseLevel() != null && request.getEnterpriseLevel() > 0) {
            criteria.and("enterpriseLevel").is(request.getEnterpriseLevel());
        }
        Query query = new Query(criteria);
        MongoTemplate mongoTemplate = this.getMongoTemplate();
        long total = mongoTemplate.count(query, Enterprise.class);
        if (request.getPageIndex() > 0 && request.isUsePage()) {
            query.skip((long) (request.getPageIndex() - 1) * request.getPageSize());
            query.limit(request.getPageSize());
        }
        query.with(Sort.by(Sort.Direction.DESC, DBConst.UPDATE_TIME));
        List<Enterprise> list = mongoTemplate.find(query, Enterprise.class);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), total, list);
    }

    /**
     * 更新档案状态（停用/启用）
     */
    public boolean updateArchiveStatus(long id, int archiveStatus, long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false));
        Update update = new Update();
        update.set("archiveStatus", archiveStatus);
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateFirst(query, update, Enterprise.class);
        return result.getModifiedCount() > 0;
    }

    /**
     * 更新企业等级
     */
    public boolean updateLevel(long id, int enterpriseLevel, long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false));
        Update update = new Update();
        update.set("enterpriseLevel", enterpriseLevel);
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateFirst(query, update, Enterprise.class);
        return result.getModifiedCount() > 0;
    }

    /**
     * 更新黑名单标识（0:非黑名单 1:黑名单）
     */
    public boolean updateBlackFlag(long id, int blackFlag, long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false));
        Update update = new Update();
        update.set("blackFlag", blackFlag);
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateFirst(query, update, Enterprise.class);
        return result.getModifiedCount() > 0;
    }

    /**
     * 按字段集合更新企业档案（编辑用；fields key 为驼峰属性名）
     */
    public boolean updateFields(long id, Map<String, Object> fields, long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false));
        Update update = new Update();
        if (fields != null) {
            fields.forEach(update::set);
        }
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateFirst(query, update, Enterprise.class);
        return result.getModifiedCount() > 0;
    }
}
