package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJUserWeekEnergy;
import com.mongodb.bulk.BulkWriteResult;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;


@Repository
public class HJUserWeekEnergyRepository extends BaseStringRepository<HJUserWeekEnergy> {


    public void upsertUserWeekEnergy(HJUserWeekEnergy userData){

        BulkOperations bulkOps = mongoTemplate.bulkOps(BulkOperations.BulkMode.UNORDERED, HJUserWeekEnergy.class);

        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(userData.getMallID()).and("UserId").is(userData.getUserId())
                .and("Year").is(userData.getYear()).and("WeekOfYear").is(userData.getWeekOfYear()));
        Update update = new Update();
        update.set("MallID", userData.getMallID());
        update.set("UserId", userData.getUserId());
        update.set("Year", userData.getYear());
        update.set("WeekOfYear", userData.getWeekOfYear());

        update.set("UpdateTime", LocalDateTime.now());
        update.inc("TotalEnergyValue", userData.getTotalEnergyValue());

        // 将更新操作添加到批量操作中，upsert为true表示如果不存在则插入
        bulkOps.upsert(query, update);
        // 执行批量操作
        BulkWriteResult result = bulkOps.execute();
        // 可以根据需要处理结果
        System.out.println("HJUserWeekEnergy Modified count: " + result.getModifiedCount());
    }



}
