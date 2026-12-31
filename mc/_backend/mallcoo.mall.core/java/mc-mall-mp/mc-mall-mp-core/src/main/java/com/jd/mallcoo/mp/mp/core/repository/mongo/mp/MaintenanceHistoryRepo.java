package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.AuditStatus;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.maintenance.MaintenanceHistory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Repository
public class MaintenanceHistoryRepo extends SPMallBaseRepository<MaintenanceHistory, Long> {

    public List<MaintenanceHistory> findByMaintenanceIdList(List<Long> idList) {
        if (idList == null || idList.isEmpty()) {
            return new ArrayList<>();
        }
        Criteria criteria = Criteria.where("MaintenanceID").in(idList);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("ID")));
        return getMongoTemplate().find(query, getEntityClass());
    }

    public MaintenanceHistory findFirstByMaintenanceIdOrderByCreateTimeDesc(Long maintenanceId) {
        Criteria criteria = Criteria.where("MaintenanceID").is(maintenanceId);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("CreateTime")));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public void updateAuditStatus(Long historyId, String auditor, Long auditorId, 
            AuditStatus auditStatus, String opinion, LocalDateTime auditTime, LocalDateTime endTime) {
        Query query = new Query(Criteria.where("_id").is(historyId));
        Update update = new Update()
                .set("Auditor", auditor)
                .set("AuditorID", auditorId)
                .set("AuditStatus", auditStatus.getCode())
                .set("Opinion", opinion)
                .set("AuditTime", auditTime != null ? auditTime : LocalDateTime.now());
        
        if (endTime != null) {
            update.set("EndTime", endTime);
        }
        
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public List<MaintenanceHistory> getList(Long mallId, String status, LocalDateTime createTime, LocalDateTime endTime, int pageIndex, int pageSize) {
        Criteria criteria = new Criteria();
        if ("2".equals(status)) {
            criteria = criteria.and("AuditStatus").is(AuditStatus.AUDIT_YES.getCode());
        } else if ("3".equals(status)) {
            criteria = criteria.and("AuditStatus").is(AuditStatus.AUDIT_NO.getCode());
        }
        if (mallId != null) {
            criteria = criteria.and("MallID").is(mallId);
        }
        if (createTime != null) {
            criteria = criteria.and("CreateTime").gte(createTime);
        }
        if (endTime != null) {
            criteria = criteria.and("EndTime").lte(endTime);
        }
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("ID")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallId, String status, LocalDateTime createTime, LocalDateTime endTime) {
        Criteria criteria = new Criteria();
        if ("2".equals(status)) {
            criteria = criteria.and("AuditStatus").is(AuditStatus.AUDIT_YES.getCode());
        } else if ("3".equals(status)) {
            criteria = criteria.and("AuditStatus").is(AuditStatus.AUDIT_NO.getCode());
        }
        if (mallId != null) {
            criteria = criteria.and("MallID").is(mallId);
        }
        if (createTime != null) {
            criteria = criteria.and("CreateTime").gte(createTime);
        }
        if (endTime != null) {
            criteria = criteria.and("EndTime").lte(endTime);
        }
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    public MaintenanceHistory getHistoryByMainID(Long id) {
        Criteria criteria = Criteria.where("MaintenanceID").is(id);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("ID")));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public List<MaintenanceHistory> getHistoryByMaintenanceIdList(List<Long> idList) {
        if (idList == null || idList.isEmpty()) {
            return new ArrayList<>();
        }
        Criteria criteria = Criteria.where("MaintenanceID").in(idList);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("ID")));
        return getMongoTemplate().find(query, getEntityClass());
    }
}