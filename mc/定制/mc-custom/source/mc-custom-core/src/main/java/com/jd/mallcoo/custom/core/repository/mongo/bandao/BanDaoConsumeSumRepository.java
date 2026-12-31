package com.jd.mallcoo.custom.core.repository.mongo.bandao;

import org.bson.Document;
import org.bson.types.Decimal128;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.math.BigDecimal;
import java.time.Instant;
import java.time.LocalDate;

/**
 * @author liuxiaoqing45
 * @date 2025-08-05
 */
@Repository
public class BanDaoConsumeSumRepository{
    @Autowired
    protected MongoTemplate mongoTemplate;

    /**
     * 获取
     * @return
     */
    public BigDecimal getConsume(long mallId,long userId,String sumField){
        // 当前年份
//        String year = String.valueOf(LocalDate.now().getYear());
//        String sumField = "ConsumeSum" + year;
        Document found = mongoTemplate.findOne(
                Query.query(Criteria.where("UserId").is(userId).and("MallID").is(mallId)),
                Document.class,
                "BaoDaoConsumeSum");
        if (found != null) {
            Object val = found.get(sumField);
            if (val == null) {
                return BigDecimal.ZERO;
            }
            if (val instanceof Decimal128) {
                return ((Decimal128) val).bigDecimalValue();
            } else if (val instanceof Double) {
                return BigDecimal.valueOf((Double) val);
            } else if (val instanceof Integer) {
                return BigDecimal.valueOf((Integer) val);
            }
        }
        return BigDecimal.ZERO;
    }

    public void setConsume(long mallId,long userId,double consume ){
        // 当前年份
        String year = String.valueOf(LocalDate.now().getYear());
        String sumField = "ConsumeSum" + year;
        Document doc = new Document()
                .append("_id", mallId+"_"+userId)
                .append("MallID", mallId)
                .append("UserId", userId)
                .append(sumField, consume) // 关键转换
                .append("UpdateTime", Instant.now());
        mongoTemplate.insert(doc, "BaoDaoConsumeSum");
    }
}
