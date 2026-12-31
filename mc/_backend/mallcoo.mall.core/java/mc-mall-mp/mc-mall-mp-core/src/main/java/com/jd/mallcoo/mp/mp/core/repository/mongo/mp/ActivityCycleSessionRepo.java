package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.activity.ActivityCycleSession;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 活动多场次的循环周期场次 Repository
 * 对应 .NET: ActivityCycleSessionRepository
 */
@Repository
public class ActivityCycleSessionRepo extends SPMallBaseRepository<ActivityCycleSession, Long> {

    /**
     * 操作名额数量
     */
    public ActivityCycleSession operateCount(Long cycleSessionID, int operateCount, Long userID, String userName) {
        Criteria criteria = Criteria.where("ID").is(cycleSessionID);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.inc("TotalCount", operateCount);
        update.inc("RemainCount", operateCount);
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Updator", userName);
        update.set("UpdatorID", userID);
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 批量清除循环场次
     */
    public void clearCycleSessionByIDList(List<Long> cycleSessionIDList, Long userID, String userName, String remark) {
        Criteria criteria = Criteria.where("ID").in(cycleSessionIDList)
                .and("IsDel").is(false);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("IsDel", true);
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Updator", userName + "-删除");
        update.set("UpdatorID", userID);
        update.set("Remark", remark);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
     * 删除场次
     */
    public void delCycleSessionByIDList(List<Long> cycleSessionIDList, Long userID, String userName) {
        Criteria criteria = Criteria.where("ID").in(cycleSessionIDList);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("IsDel", true);
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Updator", userName + "-删除");
        update.set("UpdatorID", userID);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
     * 删除场次
     */
    public ActivityCycleSession delCycleSessionByID(Long cycleSessionID, Long userID, String userName) {
        Criteria criteria = Criteria.where("ID").is(cycleSessionID);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("IsDel", true);
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Updator", userName + "-删除");
        update.set("UpdatorID", userID);
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 修改名额
     */
    public void modifyCycleSessionRemaindCountByID(Long cycleSessionID, int count) {
        Criteria criteria = Criteria.where("ID").is(cycleSessionID);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.inc("RemainCount", count);
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 修改多场次周期循环
     */
    public void modifyCycleSession(Long sessionID, int singleOperateCount, int totalOperateCount, Long userID, String userName) {
        Criteria criteria = Criteria.where("ID").is(sessionID);
        if (singleOperateCount < 0) {
            criteria = criteria.and("SingleCount").gte(-singleOperateCount);
        }
        if (totalOperateCount < 0) {
            criteria = criteria.and("RemainCount").gte(-totalOperateCount);
        }
        Query query = Query.query(criteria);
        Update update = new Update();
        update.inc("SingleCount", singleOperateCount);
        update.inc("TotalCount", totalOperateCount);
        update.inc("RemainCount", totalOperateCount);
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Updator", userName);
        update.set("UpdatorID", userID);
        getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 根据ID集合查询
     */
    public List<ActivityCycleSession> getSessionListByIDList(List<Long> idList) {
        Criteria criteria = Criteria.where("ID").in(idList);
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据活动ID获取场次
     */
    public List<ActivityCycleSession> getSessionListByActivityID(Long mallId, Long activityID) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("PromotionID").is(activityID)
                .and("IsDel").is(false)
                .and("IsExpire").is(false);
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 场次总名额使用
     */
    public ActivityCycleSession useCycleSessionTotalCount(Long id, int useCount) {
        Criteria criteria = Criteria.where("ID").is(id)
                .and("RemainCount").gte(useCount);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.inc("RemainCount", -useCount);
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 场次总名额归还
     */
    public ActivityCycleSession resetUseCycleSessionTotalCount(Long id, int useCount) {
        Criteria criteria = Criteria.where("ID").is(id);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.inc("RemainCount", useCount);
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 获取删除的循环场次
     */
    public List<ActivityCycleSession> getDelSessionListByActivityID(Long mallId, Long activityID) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("PromotionID").is(activityID)
                .and("IsDel").is(true)
                .and("IsExpire").is(false);
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }
}
