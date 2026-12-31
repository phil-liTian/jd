package com.jd.mallcoo.custom.core.repository.mongo.consumeStat;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.sjc.SJCConsumeStat;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2024-12-10
 */
@Repository
public class SJCConsumeStatRepository extends BaseIDRepository<SJCConsumeStat> {
    /**
     * 获取数据
     * @return
     */
    public SJCConsumeStat getConsumeStat(long mallId, long userId){
        Criteria criteria = Criteria.where("MallID").is(mallId).and("UserID").is(userId);
        return mongoTemplate.findOne(new Query(criteria), SJCConsumeStat.class);
    }
}
