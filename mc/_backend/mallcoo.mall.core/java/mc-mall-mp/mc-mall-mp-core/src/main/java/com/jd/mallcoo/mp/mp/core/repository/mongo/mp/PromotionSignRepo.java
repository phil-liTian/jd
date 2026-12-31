package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.dto.Tuple;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionSign;
import com.jd.mallcoo.mp.common.enums.AuditStatus;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 活动报名记录 Repository
 * 对应 .NET: PromotionSignRepo
 */
@Repository
public class PromotionSignRepo extends SPMallBaseRepository<PromotionSign, Long> {

    /**
     * 场次是否有人报名
     */
    public boolean existsSign(Long sessionId) {
        Criteria criteria = Criteria.where("SessionID").is(sessionId)
                .and("Status").ne(Status.Deleted.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().exists(query, getEntityClass());
    }

    /**
     * 活动报名列表
     */
    public List<PromotionSign> getList(Long mallID, LocalDateTime startTime, LocalDateTime endTime, AuditStatus auditStatus, 
                                        Boolean isConsumed, Long promotionID, String sf, String sd, int pageIndex, int pageSize,
                                        LocalDateTime sessionStartTime, LocalDateTime sessionEndTime, Boolean isNormal) {
        Criteria criteria = getListCriteria(mallID, startTime, endTime, auditStatus, isConsumed, promotionID, sessionStartTime, sessionEndTime, isNormal);
        Query query = Query.query(criteria);
        query.with(getSort(sf, sd));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 活动报名数量
     */
    public long getCount(Long mallID, List<AuditStatus> auditStatusList, Long promotionID) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        if (promotionID != null) {
            criteriaList.add(Criteria.where("PromotionID").is(promotionID));
        }
        if (auditStatusList != null && !auditStatusList.isEmpty()) {
            List<Integer> statusValues = new ArrayList<>();
            for (AuditStatus status : auditStatusList) {
                statusValues.add(status.getValue());
            }
            criteriaList.add(Criteria.where("AuditStatus").in(statusValues));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 活动报名数量
     */
    public long getCount(Long mallID, LocalDateTime startTime, LocalDateTime endTime, AuditStatus auditStatus, 
                        Boolean isConsumed, Long promotionID, Boolean isNormal, LocalDateTime sessionStartTime, LocalDateTime sessionEndTime) {
        Criteria criteria = getListCriteria(mallID, startTime, endTime, auditStatus, isConsumed, promotionID, sessionStartTime, sessionEndTime, isNormal);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getListCriteria(Long mallID, LocalDateTime startTime, LocalDateTime endTime, AuditStatus auditStatus,
                                    Boolean isConsumed, Long promotionID, LocalDateTime sessionStartTime, LocalDateTime sessionEndTime, Boolean isNormal) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        if (promotionID != null) {
            criteriaList.add(Criteria.where("PromotionID").is(promotionID));
        }
        criteriaList.add(Criteria.where("IsInValidate").ne(true));
        if (startTime != null) {
            criteriaList.add(Criteria.where("SignTime").gte(startTime));
        }
        if (endTime != null) {
            criteriaList.add(Criteria.where("SignTime").lte(endTime));
        }
        if (sessionStartTime != null) {
            criteriaList.add(Criteria.where("SessionStartTime").gte(sessionStartTime));
        }
        if (sessionEndTime != null) {
            criteriaList.add(Criteria.where("SessionStartTime").lte(sessionEndTime));
        }
        if (auditStatus != null) {
            criteriaList.add(Criteria.where("AuditStatus").is(auditStatus.getValue()));
        }
        if (isConsumed != null) {
            criteriaList.add(Criteria.where("IsConsumed").is(isConsumed));
        }
        if (isNormal != null && isNormal) {
            criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    private Sort getSort(String sf, String sd) {
        boolean isDesc = "desc".equalsIgnoreCase(sd);
        if ("SignTime".equals(sf)) {
            return Sort.by(isDesc ? Sort.Order.desc("SignTime") : Sort.Order.asc("SignTime"));
        }
        return Sort.by(isDesc ? Sort.Order.desc("ID") : Sort.Order.asc("ID"));
    }

    /**
     * 修改报名状态
     */
    public PromotionSign modifySignStatus(Long id, AuditStatus currentStatus, AuditStatus afterStatus) {
        Criteria criteria = Criteria.where("ID").is(id)
                .and("AuditStatus").is(currentStatus.getValue());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("AuditStatus", afterStatus.getValue());
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 获取待审核活动报名数量
     */
    public Tuple<Long, Long> getPromotionSignCount(Long mallId, List<Long> promotionIDList) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("PromotionID").in(promotionIDList)
                .and("AuditStatus").is(AuditStatus.NOT_AUDIT.getValue());
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("PromotionID")));
        List<PromotionSign> list = getMongoTemplate().find(query, getEntityClass());
        
        long count = list.stream().map(PromotionSign::getPromotionID).distinct().count();
        long promotionID = 0L;
        if (!list.isEmpty()) {
            promotionID = list.get(0).getPromotionID();
        }
        return new Tuple<>(count,promotionID);
    }

    /**
     * 修改用户数据
     */
    public void updateUserID(Long mallID, Long oldUserID, Long newUserID) {
        Criteria criteria = Criteria.where("UID").is(oldUserID)
                .and("MallID").is(mallID);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("UID", newUserID);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }
}
