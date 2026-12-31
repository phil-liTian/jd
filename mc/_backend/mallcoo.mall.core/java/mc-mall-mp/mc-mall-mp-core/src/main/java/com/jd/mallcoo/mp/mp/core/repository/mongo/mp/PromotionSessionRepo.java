package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.promotion.PromotionSessionType;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionSession;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 活动场次 Repository
 * 对应 .NET: PromotionSessionRepo
 */
@Repository
public class PromotionSessionRepo extends SPMallBaseRepository<PromotionSession, Long> {

    /**
     * 获取场次（PromotionID）
     */
    public PromotionSession getByPromotionID(Long pid) {
        Criteria criteria = Criteria.where("PromotionID").is(pid)
                .and("SessionType").in(PromotionSessionType.Cycle.getValue(), PromotionSessionType.Single.getValue());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 是否已存在相同场次
     */
    public boolean isExistsSession(Long mallId, Long pid, String flagId, LocalDateTime sessionDate, LocalDateTime startTime, LocalDateTime endTime) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("$or").is(List.of(
                        Criteria.where("PromotionID").gt(0).and("PromotionID").is(pid),
                        Criteria.where("FlagID").is(flagId)
                ))
                .and("IsDel").is(false)
                .and("IsPreDel").is(false)
                .and("SessionStartDate").is(sessionDate)
                .and("SessionStartTime").is(startTime)
                .and("SessionEndTime").is(endTime);
        Query query = Query.query(criteria);
        return getMongoTemplate().exists(query, getEntityClass());
    }

    /**
     * 新增场次
     */
    public void insertSession(Promotion promotion, PromotionSession model, Long userID, String userName) {
        model.setPromotionID(promotion.getId());
        model.setPromotionName(promotion.getName());
        model.setRemainCount(model.getTotalCount());
        model.setCreateTime(LocalDateTime.now());
        model.setCreatorID(userID);
        model.setCreator(userName);
        insert(model);
    }

    /**
     * 更新场次
     */
    public void updateInsertSession(Promotion promotion, PromotionSession model, Long userID, String userName) {
        if (model.getId() != null && model.getId() > 0) {
            PromotionSession actSession = findById(model.getId());
            if (actSession == null) return;
            
            int changeCount = model.getTotalCount() - actSession.getTotalCount();
            
            actSession.setSessionStartDate(model.getSessionStartDate());
            actSession.setSessionEndDate(model.getSessionEndDate());
            actSession.setSessionStartTime(model.getSessionStartTime());
            actSession.setSessionEndTime(model.getSessionEndTime());
            actSession.setEnterStartTime(model.getEnterStartTime());
            actSession.setEnterEndTime(model.getEnterEndTime());
            actSession.setTotalCount(actSession.getTotalCount() + changeCount);
            actSession.setRemainCount(actSession.getRemainCount() + changeCount);
            actSession.setUpdateTime(LocalDateTime.now());
            actSession.setUpdatorID(userID);
            actSession.setUpdator(userName);
            update(actSession);
        } else {
            insertSession(promotion, model, userID, userName);
        }
    }

    public long getCount(Long mallId, Long pid, String flagID, PromotionSessionType sessionType) {
        Criteria criteria = getFilter(mallId, pid, flagID, sessionType);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    public List<PromotionSession> getList(Long mallId, Long pid, String flagID, int pageIndex, int pageSize, PromotionSessionType sessionType) {
        Criteria criteria = getFilter(mallId, pid, flagID, sessionType);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("CreateTime")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public List<PromotionSession> getCycleSessionList(Long mallId, Long pid, String flagID) {
        Criteria criteria = getFilter(mallId, pid, flagID, PromotionSessionType.Multi);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("CreateTime")));
        return getMongoTemplate().find(query, getEntityClass());
    }

    private Criteria getFilter(Long mallId, Long pid, String flagID, PromotionSessionType sessionType) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallId));
        criteriaList.add(Criteria.where("IsDel").is(false));
        criteriaList.add(Criteria.where("IsPreDel").is(false));
        if (sessionType != null) {
            criteriaList.add(Criteria.where("SessionType").is(sessionType.getValue()));
        }
        if (pid != null && pid > 0) {
            criteriaList.add(new Criteria().orOperator(
                    Criteria.where("PromotionID").is(pid),
                    Criteria.where("FlagID").is(flagID)
            ));
        } else if (flagID != null && !flagID.isEmpty()) {
            criteriaList.add(Criteria.where("FlagID").is(flagID));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 预删除（One）
     */
    public PromotionSession preDeleteSession(Long sid) {
        PromotionSession model = findById(sid);
        if (model == null) return null;
        
        if (model.getPromotionID() != null && model.getPromotionID() > 0) {
            Criteria criteria = Criteria.where("ID").is(model.getId());
            Query query = Query.query(criteria);
            Update update = new Update();
            update.set("IsPreDel", true);
            getMongoTemplate().updateFirst(query, update, getEntityClass());
        } else {
            deleteOne(model.getId());
        }
        return model;
    }

    /**
     * 删除（Many）
     */
    public void deleteSessionForEdit(Long mallid, Long pid) {
        Criteria criteria = Criteria.where("MallID").is(mallid)
                .and("PromotionID").is(pid)
                .and("IsPreDel").is(true);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("IsDel", true);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
     * 根据活动ID查询有效的循环周期场次信息
     */
    public List<PromotionSession> getCycleListByActID(Long actID) {
        Criteria criteria = Criteria.where("PromotionID").is(actID)
                .and("IsDel").is(false)
                .and("IsExpire").is(false)
                .and("CycleStatus").is(0);
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据ID集合查询
     */
    public List<PromotionSession> getListByIds(List<Long> ids) {
        Criteria criteria = Criteria.where("ID").in(ids);
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 更新场次
     */
    public void update(PromotionSession entity) {
        getMongoTemplate().save(entity);
    }
}
