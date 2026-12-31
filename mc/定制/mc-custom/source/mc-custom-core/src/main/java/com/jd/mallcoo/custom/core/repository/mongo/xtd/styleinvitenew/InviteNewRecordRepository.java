package com.jd.mallcoo.custom.core.repository.mongo.xtd.styleinvitenew;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
@Repository
public class InviteNewRecordRepository extends BaseIDRepository<InviteNewRecord> {
    /**
     * 获取配置
     * @return
     */
    public InviteNewRecord getRecordByRecordNo(long mallId,String recordNo){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("RecordNo").is(recordNo);
            return mongoTemplate.findOne(new Query(criteria), InviteNewRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "未获取到信息");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 获取配置
     * @return
     */
    public InviteNewRecord getRecordById(long id){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            Criteria criteria = Criteria.where(DBConsts.ID).is(id);
            return mongoTemplate.findOne(new Query(criteria), InviteNewRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "未获取到信息");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }
    /**
     * 更新剩余量
     * @return
     */
    public InviteNewRecord updateReceiverStatus(long Id, int receiverStatus,String receiverRemarks){
        var where = Criteria.where(DBConsts.ID).is(Id).and("IsDel").ne(true);
        Update update=new Update();
        update.set("ReceiverStatus",receiverStatus);
        update.set("ReceiverRemarks",receiverRemarks);
        return mongoTemplate.findOne(new Query(where), InviteNewRecord.class);
    }

    /**
     * 根据领取时间获取记录
     * @param activityId
     * @param count
     * @return
     */
    public List<InviteNewRecord> getRecordOrderByReceiveTime(long mallId,long activityId,long userId,int count){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            Criteria criteria = Criteria.where("MallID").is(mallId).and("ActivityId")
                    .is(activityId).and("ReceiverStatus").is(1).and("ReceiveRewardId").is(0).and("SharerId").is(userId);
            Query query = new Query(criteria);
            long totalCount = mongoTemplate.count(query, InviteNewRecord.class);
            query.skip(0);
            query.limit(count);
            query.with(Sort.by(Sort.Direction.ASC, "ReceiveTime"));
            return mongoTemplate.find(query, InviteNewRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "未获取到信息");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 根据领取时间获取记录
     * @param activityId
     * @param count
     * @return
     */
    public List<InviteNewRecord> getRecordOrderByUseTime(long mallId,long activityId,long userId,int count){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ActivityId")
                    .is(activityId).and("HasUse").is(true).and("WriteOffRewardId").is(0).and("SharerId").is(userId);
            Query query = new Query(criteria);
            long totalCount = mongoTemplate.count(query, InviteNewRecord.class);
            query.skip(0);
            query.limit(count);
            query.with(Sort.by(Sort.Direction.ASC, "UseTime"));
            return mongoTemplate.find(query, InviteNewRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "未获取到信息");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }
    /**
     * 更新领取id信息
     * @param mallId
     */
    public void updateWriteOffRewardId(long mallId,List<Long> ids,  long receiveRewardId){
        Criteria criteria = Criteria.where("MallID").is(mallId).and(DBConsts.ID)
                .in(ids).and("HasUse").is(true).and("WriteOffRewardId").is(0);
        Query query = new Query(criteria);
        Update update=new Update();
        update.set("WriteOffRewardId",receiveRewardId);
        mongoTemplate.updateMulti(query,update, InviteNewRecord.class);
    }
    /**
     * 更新领取id信息
     * @param mallId
     */
    public void updateReceiveRewardId(long mallId,List<Long> ids,  long receiveRewardId){
        Criteria criteria = Criteria.where("MallID").is(mallId).and(DBConsts.ID)
                .in(ids).and("ReceiverStatus").is(1).and("ReceiveRewardId").is(0);
        Query query = new Query(criteria);
        Update update=new Update();
        update.set("ReceiveRewardId",receiveRewardId);
        mongoTemplate.updateMulti(query,update, InviteNewRecord.class);
    }
    /**
     * 根据券码查询
     * @param mallId
     * @param vCode
     */
    public InviteNewRecord  getRecordByVCode(long mallId,String vCode){
        Criteria criteria = Criteria.where("MallID").is(mallId).and("VCode").is(vCode);
        return mongoTemplate.findOne(new Query(criteria),InviteNewRecord.class);
    }

    /**
     * 更新使用信息
     * @return
     */
    public InviteNewRecord updateUseInfo(long id, LocalDateTime useTime){
        Criteria criteria = Criteria.where(DBConsts.ID)
                .is(id);
        Query query = new Query(criteria);
        Update update=new Update();
        update.set("UseTime",useTime);
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        update.set("HasUse",true);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(query,update,options, InviteNewRecord.class);
    }

    /**
     * 判断是否领取过
     * @param mallId
     * @param activityId
     * @param activityCouponId
     * @param userId
     * @return
     */
    public boolean exists(long mallId,long activityId,long activityCouponId,long userId){
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                    .is(mallId).and("ActivityId").is(activityId)
                    .and("ActivityCouponId").is(activityCouponId)
                    .and("ReceiverId").is(userId);
            return mongoTemplate.exists(new Query(criteria),InviteNewRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "未获取到信息");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }


    /**
     * 根据领取时间获取记录,最后时间
     * @param activityId
     * @param count
     * @return
     */
    public List<InviteNewRecord> getRecordOrderByReceiveTime(long mallId,long activityId,long userId,int count,LocalDateTime receiveTime){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            Criteria criteria = Criteria.where("MallID").is(mallId).and("ActivityId")
                    .is(activityId).and("ReceiverStatus").is(1).and("ReceiveRewardId").is(0).and("SharerId").is(userId).and("ReceiveTime").lte(receiveTime);
            Query query = new Query(criteria);
            long totalCount = mongoTemplate.count(query, InviteNewRecord.class);
            query.skip(0);
            query.limit(count);
            query.with(Sort.by(Sort.Direction.ASC, "ReceiveTime"));
            return mongoTemplate.find(query, InviteNewRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "未获取到信息");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }
}
