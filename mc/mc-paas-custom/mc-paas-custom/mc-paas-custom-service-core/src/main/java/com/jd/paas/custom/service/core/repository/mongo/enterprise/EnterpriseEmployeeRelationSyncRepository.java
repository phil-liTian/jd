package com.jd.paas.custom.service.core.repository.mongo.enterprise;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.enums.EmployeeRelationStatusEnum;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseEmployeeRelation;
import com.jd.paas.custom.service.core.repository.mongo.GrandJoyBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import com.mongodb.client.result.UpdateResult;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业员工关系同步仓储（service-core 外部同步专用）
 * 与 mp-core EnterpriseEmployeeRelationRepository 操作同一集合，仅提供同步所需的最小写入面。
 *
 * 业务规则（用户明确声明）：
 *   离职记录不可复用为在职；一员工「已离职/非企业员工」状态不可继续编辑为已在职；只能新增一条员工数据。
 * 因此：
 *   1. 定位员工关系仅查询 ACTIVE（在职）记录，RESIGNED 记录视为不可变历史审计轨迹；
 *   2. 重新入职 → insert 一条新的 ACTIVE 记录；
 *   3. 离职 → 仅对 ACTIVE 记录执行 markResigned。
 */
@Repository
public class EnterpriseEmployeeRelationSyncRepository extends GrandJoyBaseRepository<EnterpriseEmployeeRelation, Long> {

    /**
     * 查询同企业同手机号的「在职」关系（ACTIVE-only，不含离职历史）
     */
    public EnterpriseEmployeeRelation findActiveByEnterpriseAndMobile(Long enterpriseId, String mobile) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("enterpriseId").is(enterpriseId)
                .and("mobile").is(mobile)
                .and("relationStatus").is(EmployeeRelationStatusEnum.ACTIVE.getCode());
        return queryOne(criteria);
    }

    /**
     * 查询集团下同手机号的全部员工关系（跨企业，含在职/离职记录，不筛状态；过滤已删除）
     */
    public List<EnterpriseEmployeeRelation> findByGroupIdAndMobile(Long groupId, String mobile) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("groupId").is(groupId)
                .and("mobile").is(mobile);
        return query(new Query(criteria));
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
     * 标记单条关系离职（仅对 ACTIVE 记录生效）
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
     * 新增员工关系（外部同步专用：无登录态，creator/updator 由调用方传入合成操作人）
     */
    public EnterpriseEmployeeRelation insert(EnterpriseEmployeeRelation relation, long operatorId, String operator) {
        relation.setCreatorId(operatorId);
        relation.setCreator(operator);
        relation.setUpdatorId(operatorId);
        relation.setUpdator(operator);
        relation.setCreateTime(LocalDateTime.now());
        relation.setUpdateTime(LocalDateTime.now());
        relation.setDel(false);
        return this.getMongoTemplate().insert(relation);
    }
}
