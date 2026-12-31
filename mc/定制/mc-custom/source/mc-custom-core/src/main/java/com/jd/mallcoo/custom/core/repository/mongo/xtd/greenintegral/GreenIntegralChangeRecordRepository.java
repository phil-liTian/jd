package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenIntegralChangeRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-19
 */
@Repository
public class GreenIntegralChangeRecordRepository extends BaseIDRepository<GreenIntegralChangeRecord> {
    /**
     * 更新成功
     * @return
     */
    public GreenIntegralChangeRecord updateStatus(long id,Integer status,String rollBackRemarks){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status",status);
        update.set("RollBackRemarks",rollBackRemarks);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        if(status==1){
            update.set("TradeTime",LocalDateTime.now());
        }
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        //options.upsert(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, GreenIntegralChangeRecord.class);
    }

    /**
     * 获取记录
     * @return
     */
    public GreenIntegralChangeRecord getRecord(long id){
        var where = Criteria.where(DBConsts.ID).is(id).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), GreenIntegralChangeRecord.class);
    }

    /**
     * 获取积分合集
     * @return
     */
    public long integralSum(Long groupId,long userId,LocalDateTime dateTime){
        LocalDate now = LocalDate.of(dateTime.getYear(),dateTime.getMonth(),dateTime.getDayOfMonth()).plusDays(7);
        LocalDate minusWeeks = now.minusWeeks(1);
        DayOfWeek dayOfWeek = minusWeeks.getDayOfWeek();
        LocalDate end = now.minusDays(dayOfWeek.getValue());
        LocalDate start = now.minusDays(6+dayOfWeek.getValue());
        LocalDateTime startTime=LocalDateTime.of(start, LocalTime.of(0,0,0));
        LocalDateTime endTime=LocalDateTime.of(end, LocalTime.of(0,0,0));
        var where = Criteria.where("UserId").is(userId).and("GroupId").is(groupId).and("IsDel").ne(true)
                .and(DBConsts.CREATE_TIME).gte(startTime).lt(endTime).and("Status").is(1).and("Integral").gt(0);
        Query query = Query.query(where);
        query.fields().include(DBConsts.ID,"UserId", "Integral");
        var list=mongoTemplate.find(query,GreenIntegralChangeRecord.class);
        return list.stream().mapToLong(GreenIntegralChangeRecord::getIntegral).sum();
    }

    /**
     * 获取记录
     * @param mallId
     * @param refId
     * @return
     */
    public GreenIntegralChangeRecord getRecord(long mallId,String refId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("RefId").is(refId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), GreenIntegralChangeRecord.class);
    }
}
