package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenIntegralExchangeRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-30
 */
@Repository
public class GreenIntegralExchangeRecordRepository extends BaseIDRepository<GreenIntegralExchangeRecord> {
    /**
     * 更新状态
     * @param id
     * @param status
     * @return
     */
    public GreenIntegralExchangeRecord updateStatus(long id,Integer status,String remarks){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status",status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("Remarks",remarks);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, GreenIntegralExchangeRecord.class);
    }

    /**
     * 获取今日兑换记录
     * @return
     */
    public long getRecordCountByDay(long mallId,long userId){
        var now=LocalDateTime.now();
        var startTime=LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
        var endTime=startTime.plusDays(1);
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and("CreateTime").gte(startTime).lt(endTime);
        return mongoTemplate.count(new Query(where), GreenIntegralExchangeRecord.class);
    }
}
