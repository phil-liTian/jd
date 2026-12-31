package com.jd.paas.custom.mp.core.repository.mongo.enterprise;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseBatchImportRecordListRequest;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseBatchImportRecord;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import com.mongodb.client.result.UpdateResult;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入记录仓储
 */
@Repository
public class EnterpriseBatchImportRecordRepository extends GrandJoyBaseRepository<EnterpriseBatchImportRecord, Long> {

    /**
     * 按ID查询
     */
    public EnterpriseBatchImportRecord findById(long id) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false);
        return queryOne(criteria);
    }

    /**
     * 导入记录列表分页
     */
    public Pager<EnterpriseBatchImportRecord> findPage(EnterpriseBatchImportRecordListRequest request, Long groupId) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("groupId").is(groupId);
        if (request.getBizType() != null && request.getBizType() > 0) {
            criteria.and("bizType").is(request.getBizType());
        }
        if (request.getEnterpriseId() != null && request.getEnterpriseId() > 0) {
            criteria.and("enterpriseId").is(request.getEnterpriseId());
        }
        if (request.getOperateType() != null && request.getOperateType() > 0) {
            criteria.and("operateType").is(request.getOperateType());
        }
        if (request.getStatus() != null && request.getStatus() > 0) {
            criteria.and("status").is(request.getStatus());
        }
        if (request.getCreateStartTime() != null && request.getCreateEndTime() != null) {
            criteria.and(DBConst.CREATE_TIME).gte(request.getCreateStartTime()).lte(request.getCreateEndTime());
        } else if (request.getCreateStartTime() != null) {
            criteria.and(DBConst.CREATE_TIME).gte(request.getCreateStartTime());
        } else if (request.getCreateEndTime() != null) {
            criteria.and(DBConst.CREATE_TIME).lte(request.getCreateEndTime());
        }
        Query query = new Query(criteria);
        MongoTemplate mongoTemplate = this.getMongoTemplate();
        long total = mongoTemplate.count(query, EnterpriseBatchImportRecord.class);
        if (request.getPageIndex() > 0 && request.isUsePage()) {
            query.skip((long) (request.getPageIndex() - 1) * request.getPageSize());
            query.limit(request.getPageSize());
        }
        query.with(Sort.by(Sort.Direction.DESC, DBConst.CREATE_TIME));
        List<EnterpriseBatchImportRecord> list = mongoTemplate.find(query, EnterpriseBatchImportRecord.class);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), total, list);
    }

    /**
     * 更新状态
     */
    public boolean updateStatus(long id, int status, long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false));
        Update update = new Update();
        update.set("status", status);
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateFirst(query, update, EnterpriseBatchImportRecord.class);
        return result.getModifiedCount() > 0;
    }

    /**
     * 更新进度
     */
    public boolean updateProgress(long id, Integer status, Integer totalCount, Integer executedCount,
                                  Integer successCount, Integer failCount, String errorMsg,
                                  long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false));
        Update update = new Update();
        if (status != null) {
            update.set("status", status);
        }
        if (totalCount != null) {
            update.set("totalCount", totalCount);
        }
        if (executedCount != null) {
            update.set("executedCount", executedCount);
        }
        if (successCount != null) {
            update.set("successCount", successCount);
        }
        if (failCount != null) {
            update.set("failCount", failCount);
        }
        if (errorMsg != null) {
            update.set("errorMsg", errorMsg);
        }
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateFirst(query, update, EnterpriseBatchImportRecord.class);
        return result.getModifiedCount() > 0;
    }

    /**
     * 更新异常文件
     */
    public boolean updateFailFile(long id, String failFileUrl, String failFileName,
                                  long operatorId, String operator) {
        Query query = new Query(Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false));
        Update update = new Update();
        update.set("failFileUrl", failFileUrl);
        update.set("failFileName", failFileName);
        update.set(DBConst.UPDATOR_ID, operatorId);
        update.set(DBConst.UPDATOR, operator);
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        UpdateResult result = this.getMongoTemplate().updateFirst(query, update, EnterpriseBatchImportRecord.class);
        return result.getModifiedCount() > 0;
    }
}
