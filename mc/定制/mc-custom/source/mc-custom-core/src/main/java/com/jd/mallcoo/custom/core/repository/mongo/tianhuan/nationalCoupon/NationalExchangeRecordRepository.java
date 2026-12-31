package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.RecordStatusEnum;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalExchangeRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;


@Repository
public class NationalExchangeRecordRepository extends BaseIDRepository<NationalExchangeRecord> {
    /**
     * 更新状态
     * @return 返回值
     */
    public NationalExchangeRecord updateStatus(long id, Integer status, String remarks, ConciseOperateLog log){
        Criteria criteria=Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(status!=null&&status!= RecordStatusEnum.NONE.getCode()){
            update.set("Status", status);
        }
        if(!StringUtils.isEmpty(remarks)){
            update.set("Remarks", remarks);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        return mongoTemplate.findAndModify(new Query(criteria),update,  NationalExchangeRecord.class);
    }

    /**
     * 更新状态
     * @return 返回值
     */
    public NationalExchangeRecord updateStatus(long id, Integer status, Integer bonusStatus,Integer sendCouponStatus,String remarks, ConciseOperateLog log){
        Criteria criteria=Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(bonusStatus!=null){
            update.set("BonusStatus", bonusStatus);
        }
        if(sendCouponStatus!=null){
            update.set("SendCouponStatus", sendCouponStatus);
        }
        if(status!=null&&status!= RecordStatusEnum.NONE.getCode()){
            update.set("Status", status);
        }
        if(!StringUtils.isEmpty(remarks)){
            update.set("Remarks", remarks);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        return mongoTemplate.findAndModify(new Query(criteria),update,  NationalExchangeRecord.class);
    }

    /**
     * 更新状态
     * @return 返回值
     */
    public NationalExchangeRecord updateStatus(long id, Integer status, Integer bonusStatus,Integer sendCouponStatus,String remarks,String couponNo, ConciseOperateLog log){
        Criteria criteria=Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(bonusStatus!=null){
            update.set("BonusStatus", bonusStatus);
        }
        if(sendCouponStatus!=null){
            update.set("SendCouponStatus", sendCouponStatus);
        }
        if(status!=null&&status!= RecordStatusEnum.NONE.getCode()){
            update.set("Status", status);
        }
        if(!StringUtils.isEmpty(remarks)){
            update.set("Remarks", remarks);
        }
        if(!StringUtils.isEmpty(couponNo)){
            update.set("CouponNo", couponNo);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        return mongoTemplate.findAndModify(new Query(criteria),update,  NationalExchangeRecord.class);
    }
    /**
     * 获取当天这个用户的兑换数量
     * @return 返回值
     */
    public List<NationalExchangeRecord> getCountByPersonAndDay(long mallId,long userId,long activityId,String miniOpenId){
        Criteria criteria = Criteria.where("ActivityId").is(activityId)
                .and(DBConsts.MAll_ID).is(mallId).and("Status").is(RecordStatusEnum.SUCCESS.getCode());
        criteria.orOperator(Criteria.where("MiniOpenId").is(miniOpenId),Criteria.where("UserId").is(userId));
        var endTime=LocalDateTime.of(LocalDate.now().plusDays(1), LocalTime.of(0,0,0)) ;
        var startTime=endTime.plusDays(-1);
        criteria.and("CreateTime").gte(startTime).lt(endTime);
        Query query=new Query(criteria);
        query.fields().include("MiniOpenId","UserId");
        return mongoTemplate.find(query, NationalExchangeRecord.class);
    }

    /**
     * 获取当天这个用户的兑换数量
     * @return 返回值
     */
    public List<NationalExchangeRecord> getCountByTime(long mallId,long userId,long activityId,String miniOpenId,LocalDateTime startTime,LocalDateTime endTime){
        Criteria criteria = Criteria.where("ActivityId").is(activityId)
                .and(DBConsts.MAll_ID).is(mallId).and("Status").is(RecordStatusEnum.SUCCESS.getCode());
        criteria.orOperator(Criteria.where("MiniOpenId").is(miniOpenId),Criteria.where("UserId").is(userId)).and("CreateTime").gte(startTime).lt(endTime);
        Query query=new Query(criteria);
        query.fields().include("MiniOpenId","UserId");
        return mongoTemplate.find(query, NationalExchangeRecord.class);
    }
    /**
     * 获取当天这个用户的兑换数量
     * @return 返回值
     */
    public List<NationalExchangeRecord> getCountByPerson(long mallId, long userId, long activityId,String miniOpenId){
        Criteria criteria = Criteria.where("ActivityId").is(activityId)
                .and(DBConsts.MAll_ID).is(mallId).and("Status").is(RecordStatusEnum.SUCCESS.getCode());
        criteria.orOperator(Criteria.where("MiniOpenId").is(miniOpenId),Criteria.where("UserId").is(userId));
        Query query=new Query(criteria);
        query.fields().include("MiniOpenId","UserId");
        return mongoTemplate.find(query, NationalExchangeRecord.class);
    }

    /**
     *
     * @param couponNo
     * @return
     */
    public NationalExchangeRecord  getRecord(String couponNo){
        Criteria criteria = Criteria.where("CouponNo").is(couponNo).and("Status").is(RecordStatusEnum.SUCCESS.getCode());;
        Query query=new Query(criteria);
        return mongoTemplate.findOne(query, NationalExchangeRecord.class);
    }

    /**
     *
     * @param mallId
     * @param id
     * @return
     */
    public NationalExchangeRecord  getRecord(long mallId,long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id);;
        Query query=new Query(criteria);
        return mongoTemplate.findOne(query, NationalExchangeRecord.class);
    }

    /**
     * 更新核销信息
     * @return
     */
    public NationalExchangeRecord updateUseInfo(NationalExchangeRecord record){
        Criteria criteria=Criteria.where(DBConsts.ID).is(record.getId());
        Update update = new Update();
        //update.set("AllAmount", record.getAllAmount());
       // update.set("PaymentAmount", record.getPaymentAmount());
        update.set("DiscountAmount", record.getDiscountAmount());
        //update.set("PointAmount", record.getPointAmount());
        update.set("SerialNo", record.getSerialNo());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",new ConciseOperateLog(0,"",LocalDateTime.now(),"销账（券）交易通知"));
        update.set("UseTime", record.getUseTime());
        update.set("Status",RecordStatusEnum.USE.getCode());
        return mongoTemplate.findAndModify(new Query(criteria),update,  NationalExchangeRecord.class);
    }
}
