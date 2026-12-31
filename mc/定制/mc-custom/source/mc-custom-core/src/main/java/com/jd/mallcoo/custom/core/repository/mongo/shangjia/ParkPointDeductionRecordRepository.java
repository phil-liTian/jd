package com.jd.mallcoo.custom.core.repository.mongo.shangjia;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.ParkPointDeductionRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class ParkPointDeductionRecordRepository extends BaseIDRepository<ParkPointDeductionRecord> {

    /**
     * 获取今日抵扣记录
     * @return
     */
    public List<ParkPointDeductionRecord> getRecordByDay(long mallId, long userId){
        var now= LocalDateTime.now();
        var startTime=LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
        var endTime=startTime.plusDays(1);
//        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserID").is(userId).and("PointDeductionStatus").is(1).and("CreateTime").gte(startTime).lt(endTime);
        var where = Criteria.where("UserID").is(userId).and("PointDeductionStatus").is(1).and("CreateTime").gte(startTime).lt(endTime);
        return mongoTemplate.find(new Query(where), ParkPointDeductionRecord.class);
    }

    /**
     * 获取今日抵扣 次数
     */
    public long getPlateNoRecordCountByDay(long mallId, String plateNo){
        var now= LocalDateTime.now();
        var startTime=LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
        var endTime=startTime.plusDays(1);
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("PlateNo").is(plateNo).and("PointDeductionStatus").is(1).and("CreateTime").gte(startTime).lt(endTime);
        return mongoTemplate.count(new Query(where), ParkPointDeductionRecord.class);
    }


}
