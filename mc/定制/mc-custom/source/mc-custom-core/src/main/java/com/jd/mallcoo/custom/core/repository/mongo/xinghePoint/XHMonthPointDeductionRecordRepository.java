package com.jd.mallcoo.custom.core.repository.mongo.xinghePoint;

import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHMonthPointDeductionRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionMallRule;
import com.mongodb.bulk.BulkWriteResult;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class XHMonthPointDeductionRecordRepository extends BaseStringRepository<XHMonthPointDeductionRecord> {


    public void upsertRecordList(List<XHMonthPointDeductionRecord> recordList){

        BulkOperations bulkOps = mongoTemplate.bulkOps(BulkOperations.BulkMode.UNORDERED, XHMonthPointDeductionRecord.class);

        for (XHMonthPointDeductionRecord record : recordList) {
            Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(record.getMallID()).and("Year").is(record.getYear())
                    .and("Month").is(record.getMonth()).and("ShopID").is(record.getShopID()));
            Update update = new Update();
            update.set("MallID", record.getMallID());
            update.set("MallName", record.getMallName());
            update.set("Year", record.getYear());
            update.set("Month", record.getMonth());
            update.set("GroupID", record.getGroupID());
            update.set("ShopID", record.getShopID());
            update.set("ShopName", record.getShopName());
            update.set("Amount", record.getAmount());
            update.set("UseBonus", record.getUseBonus());
            update.set("DeductionAmount", record.getDeductionAmount());
            update.set("PayAmount", record.getPayAmount());
            update.set("CreateTime", LocalDateTime.now());
            update.set("UpdateTime", LocalDateTime.now());

            // 将更新操作添加到批量操作中，upsert为true表示如果不存在则插入
            bulkOps.upsert(query, update);
        }
        // 执行批量操作
        BulkWriteResult result = bulkOps.execute();
        // 可以根据需要处理结果
        System.out.println("Modified count: " + result.getModifiedCount());

    }


}
