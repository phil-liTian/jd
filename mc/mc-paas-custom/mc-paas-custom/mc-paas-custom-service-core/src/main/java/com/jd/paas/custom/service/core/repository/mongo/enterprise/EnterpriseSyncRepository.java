package com.jd.paas.custom.service.core.repository.mongo.enterprise;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.enterprise.Enterprise;
import com.jd.paas.custom.service.core.repository.mongo.GrandJoyBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import com.mongodb.client.result.UpdateResult;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;
import java.util.Map;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业档案同步仓储（service-core 外部同步专用）
 * 与 mp-core EnterpriseRepository 操作同一 Enterprise 集合，仅提供同步所需的最小写入面。
 * service-core GrandJoyBaseRepository 未提供 saveEntity，新增走 getMongoTemplate().insert。
 */
@Repository
public class EnterpriseSyncRepository extends GrandJoyBaseRepository<Enterprise, Long> {

    /**
     * 按ID查询
     */
    public Enterprise findById(long id) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false);
        return queryOne(criteria);
    }

    /**
     * 按统一社会信用代码查询（集团内唯一）
     */
    public Enterprise findByCreditCode(Long groupId, String creditCode) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("groupId").is(groupId)
                .and("creditCode").is(creditCode);
        return queryOne(criteria);
    }

    /**
     * 按ID集合批量查询（过滤已删除）
     */
    public List<Enterprise> findByIds(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Collections.emptyList();
        }
        Criteria criteria = Criteria.where(DBConst.ID).in(ids).and(DBConst.IS_DEL).is(false);
        return query(new Query(criteria));
    }

    /**
     * 按字段集合覆盖更新企业档案（fields key 为驼峰属性名）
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
     * 新增企业档案（外部同步专用：无登录态，creator/updator 由调用方传入合成操作人）
     */
    public Enterprise insert(Enterprise enterprise, long operatorId, String operator) {
        enterprise.setCreatorId(operatorId);
        enterprise.setCreator(operator);
        enterprise.setUpdatorId(operatorId);
        enterprise.setUpdator(operator);
        enterprise.setCreateTime(LocalDateTime.now());
        enterprise.setUpdateTime(LocalDateTime.now());
        enterprise.setDel(false);
        return this.getMongoTemplate().insert(enterprise);
    }
}
