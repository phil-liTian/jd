package com.jd.paas.custom.mp.core.repository.mongo.enterprise;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.enums.EmployeeRelationStatusEnum;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseEmployeeRelationListRequest;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseEmployeeRelation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import com.mongodb.client.result.UpdateResult;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;
/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业-员工关系仓储
 */
@Repository
public class EnterpriseEmployeeRelationRepository extends GrandJoyBaseRepository<EnterpriseEmployeeRelation, Long> {

    /**
     * 按ID查询
     */
    public EnterpriseEmployeeRelation findById(long id) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false);
        return queryOne(criteria);
    }

    /**
     * 查询某企业在职员工数
     */
    public long countActiveByEnterpriseId(Long enterpriseId) {
        if (enterpriseId == null || enterpriseId <= 0) {
            return 0L;
        }
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("enterpriseId").is(enterpriseId)
                .and("relationStatus").is(EmployeeRelationStatusEnum.ACTIVE.getCode());
        return this.getMongoTemplate().count(new Query(criteria), EnterpriseEmployeeRelation.class);
    }

    /**
     * 批量查询多个企业的在职员工数（用于列表聚合，避免N+1）
     */
    public Map<Long, Long> countActiveByEnterpriseIds(List<Long> enterpriseIds) {
        Map<Long, Long> result = new HashMap<>();
        if (enterpriseIds == null || enterpriseIds.isEmpty()) {
            return result;
        }
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("enterpriseId").in(enterpriseIds)
                .and("relationStatus").is(EmployeeRelationStatusEnum.ACTIVE.getCode());
        List<EnterpriseEmployeeRelation> actives = this.getMongoTemplate().find(new Query(criteria), EnterpriseEmployeeRelation.class);
        return actives.stream().collect(Collectors.groupingBy(
                EnterpriseEmployeeRelation::getEnterpriseId, Collectors.counting()));
    }

    /**
     * 查询同企业同手机号的在职关系（重复绑定校验）
     */
    public EnterpriseEmployeeRelation findActiveByEnterpriseAndMobile(Long enterpriseId, String mobile) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("enterpriseId").is(enterpriseId)
                .and("mobile").is(mobile)
                .and("relationStatus").is(EmployeeRelationStatusEnum.ACTIVE.getCode());
        return queryOne(criteria);
    }

    /**
     * 员工关系列表分页
     */
    public Pager<EnterpriseEmployeeRelation> findPage(EnterpriseEmployeeRelationListRequest request, Long enterpriseId) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("enterpriseId").is(enterpriseId);
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("mobile").is(request.getMobile());
        }
        if (StringUtils.isNotBlank(request.getEmployeeNo())) {
            criteria.and("employeeNo").is(request.getEmployeeNo());
        }
        if (request.getRelationStatus() != null && request.getRelationStatus() > 0) {
            criteria.and("relationStatus").is(request.getRelationStatus());
        }
        Query query = new Query(criteria);
        MongoTemplate mongoTemplate = this.getMongoTemplate();
        long total = mongoTemplate.count(query, EnterpriseEmployeeRelation.class);
        if (request.getPageIndex() > 0 && request.isUsePage()) {
            query.skip((long) (request.getPageIndex() - 1) * request.getPageSize());
            query.limit(request.getPageSize());
        }
        query.with(Sort.by(Sort.Direction.DESC, DBConst.CREATE_TIME));
        List<EnterpriseEmployeeRelation> list = mongoTemplate.find(query, EnterpriseEmployeeRelation.class);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), total, list);
    }

    /**
     * 编辑员工关系字段（不可修改手机号）
     */
    public boolean updateRelationFields(long id, Map<String, Object> fields, long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false));
        Update update = new Update();
        if (fields != null) {
            fields.forEach(update::set);
        }
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateFirst(query, update, EnterpriseEmployeeRelation.class);
        return result.getModifiedCount() > 0;
    }

    /**
     * 标记单条关系离职
     */
    public boolean markResigned(long id, long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.ID).is(id)
                .and(DBConst.IS_DEL).is(false)
                .and("relationStatus").is(EmployeeRelationStatusEnum.ACTIVE.getCode()));
        Update update = new Update();
        update.set("relationStatus", EmployeeRelationStatusEnum.RESIGNED.getCode());
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateFirst(query, update, EnterpriseEmployeeRelation.class);
        return result.getModifiedCount() > 0;
    }

    /**
     * 企业停用时，将该企业所有在职关系联动变更为非企业员工
     */
    public long batchMarkResignedByEnterprise(Long enterpriseId, long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.IS_DEL).is(false)
                .and("enterpriseId").is(enterpriseId)
                .and("relationStatus").is(EmployeeRelationStatusEnum.ACTIVE.getCode()));
        Update update = new Update();
        update.set("relationStatus", EmployeeRelationStatusEnum.RESIGNED.getCode());
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateMulti(query, update, EnterpriseEmployeeRelation.class);
        return result.getModifiedCount();
    }
}
