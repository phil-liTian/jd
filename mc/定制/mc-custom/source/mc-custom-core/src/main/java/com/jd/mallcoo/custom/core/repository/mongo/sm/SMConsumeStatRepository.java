package com.jd.mallcoo.custom.core.repository.mongo.sm;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.sm.SMConsumeStat;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2024-09-26
 */
@Repository
public class SMConsumeStatRepository extends BaseIDRepository<SMConsumeStat> {
    /**
     * 获取数据
     * @return
     */
    public  SMConsumeStat  getConsumeStat(long mallId,long userId){
        Criteria criteria = Criteria.where("MallID").is(mallId).and("UserID").is(userId);
        return mongoTemplate.findOne(new Query(criteria), SMConsumeStat.class);
    }
}
