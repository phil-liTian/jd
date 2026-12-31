package com.jd.mallcoo.custom.core.repository.mongo.yubei;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-06-01
 */
@Repository
public class PunchInRecordRepository extends BaseRepository<PunchInRecord> {
    /**
     * 根据ID活动
     * @return
     */
    public PunchInRecord getRecordById(long id, long mallId) {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), PunchInRecord.class);
    }
    /**
     * 新增记录
     * @return
     */
    public PunchInRecord addRecord(PunchInRecord record){
        record.setCreator(record.getNickName());
        record.setCreatorId(record.getUserId());
        record.setUpdateTime(LocalDateTime.now());
        record.setCreateTime(LocalDateTime.now());
        record.setUpdator(record.getNickName());
        record.setUpdatorId(record.getUserId());
        record.setIsDel(false);
        record.setStatus(0);
        var logs=new ArrayList<OperateLog>(){
            {
                add(new OperateLog(record.getUserId(),record.getNickName(),LocalDateTime.now(),"参加打卡"));
            }
        };
        record.setLogs(logs);
        return mongoTemplate.insert(record);
    }

    /**
     * 自动审核记录
     * @return
     */
    public List<PunchInRecord> autoAuditRecord(long activityId){
        var where=Criteria.where("Status").is(0).and("ActivityId").is(activityId);
        return mongoTemplate.find(new Query(where),PunchInRecord.class);
    }

    /**
     * 变更状态
     * @return
     */
    public PunchInRecord autoChangeStatus(long id){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status", 1);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR_ID, 0);
        update.set(DBConsts.UPDATOR, "自动审核");
        var auditInfo=new OperateLog();
        auditInfo.setRemarks("");
        auditInfo.setOperatorTime(LocalDateTime.now());
        auditInfo.setOperatorName("自动审核");
        update.set("auditInfo",auditInfo);
        var log=new OperateLog();
        log.setRemarks("");
        log.setOperatorTime(LocalDateTime.now());
        log.setOperatorName("自动审核");
        update.push("Logs",log);
        return mongoTemplate.findAndModify(new Query(criteria), update, PunchInRecord.class);
    }

    /**
     * 变更积分状态
     * @param id
     * @param status
     * @param log
     * @return
     */
    public PunchInRecord autoChangeRewardBonusStatus(long id,Integer status,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("RewardBonusStatus", status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        return mongoTemplate.findAndModify(new Query(criteria), update, PunchInRecord.class);
    }

    /**
     * 变更发券状态
     * @param id
     * @param status
     * @param log
     * @return
     */
    public PunchInRecord autoChangeRewardCouponStatus(long id,Integer status,OperateLog log,List<PunchInRecord.CouponInfo> coupons){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("RewardCouponStatus", status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        update.set("Coupons",coupons);
        return mongoTemplate.findAndModify(new Query(criteria), update, PunchInRecord.class);
    }
    /**
     * 当天是否存在打卡记录
     * @return
     */
    public boolean exists(long activityId,long userId,long mallId){
        var startTime=LocalDateTime.of(LocalDate.now(), LocalTime.MIN);
        var endTime=startTime.plusDays(1);
        var where = Criteria.where("ActivityId").is(activityId).and(DBConsts.MAll_ID).is(mallId)
                .and("IsDel").ne(true).and("UserId").is(userId);;
        var timeCriteria=Criteria.where(DBConsts.CREATE_TIME).gte(startTime).lt(endTime);
        where.andOperator(timeCriteria);
        return mongoTemplate.exists(new Query(where), PunchInRecord.class);
    }

    /**
     * 添加logs
     * @return
     */
    public PunchInRecord addLogs(long id,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs",log);
        return mongoTemplate.findAndModify(new Query(criteria), update, PunchInRecord.class);
    }
}
