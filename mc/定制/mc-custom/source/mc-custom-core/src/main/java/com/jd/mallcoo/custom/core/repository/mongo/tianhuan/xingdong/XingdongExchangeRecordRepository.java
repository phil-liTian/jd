package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.xingdong;

import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.RecordStatusEnum;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongExchangeRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2026-01-19
 */
@Repository
public class XingdongExchangeRecordRepository extends BaseIDRepository<XingdongExchangeRecord> {

    /**
     * 获取当天这个用户的兑换数量
     * @return 返回值
     */
    public List<XingdongExchangeRecord> getCountByPersonAndTimePeriod(long mallId, long userId, long rightsId, LocalDateTime startTime, LocalDateTime endTime){
        Criteria criteria = Criteria.where("RightsId").is(rightsId)
                .and(DBConsts.MAll_ID).is(mallId).and("Status").is(RecordStatusEnum.SUCCESS.getCode())
                .and("UserId").is(userId).and("CreateTime").gte(startTime).lt(endTime);
        Query query=new Query(criteria);
        query.fields().include("MiniOpenId","UserId");
        return mongoTemplate.find(query, XingdongExchangeRecord.class);
    }

    /**
     * 取近12个月的领取记录
     * @return 返回值
     */
    public List<XingdongExchangeRecord> getCountByPersonAndTimePeriod(long mallId, long userId, List<Long> rightsIds){
        var endTime=LocalDateTime.of(LocalDate.now(), LocalTime.MIN).plusDays(1);
        var startTime=endTime.minusMonths(13);
        Criteria criteria = Criteria.where("RightsId").in(rightsIds)
                .and(DBConsts.MAll_ID).is(mallId).and("Status").is(RecordStatusEnum.SUCCESS.getCode())
                .and("UserId").is(userId).and("CreateTime").gte(startTime).lt(endTime);
        Query query=new Query(criteria);
        query.fields().include("MiniOpenId","UserId");
        return mongoTemplate.find(query, XingdongExchangeRecord.class);
    }
    /**
     * 获取用户对该权益的首次成功领取记录
     * @return 返回值
     */
    public XingdongExchangeRecord getFirstRecord(long mallId, long userId, long rightsId){
        Criteria criteria = Criteria.where("RightsId").is(rightsId)
                .and(DBConsts.MAll_ID).is(mallId).and("Status").is(RecordStatusEnum.SUCCESS.getCode())
                .and("UserId").is(userId);
        Query query=new Query(criteria);
        query.with(org.springframework.data.domain.Sort.by(org.springframework.data.domain.Sort.Direction.ASC, "CreateTime"));
        query.limit(1);
        return mongoTemplate.findOne(query, XingdongExchangeRecord.class);
    }

    /**
     * 更新状态
     * @return 返回值
     */
    public XingdongExchangeRecord updateStatus(long id, Integer status,Integer sendCouponStatus, String remarks, ConciseOperateLog log){
        Criteria criteria=Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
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
        return mongoTemplate.findAndModify(new Query(criteria),update,  XingdongExchangeRecord.class);
    }
}