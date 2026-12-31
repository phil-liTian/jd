package com.jd.mallcoo.custom.core.repository.mongo.xhj;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.ExchangeThePointConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025-06-23
 */
@Repository
public class ExchangeThePointConfigRepository extends BaseRepository<ExchangeThePointConfig> {

    /**
     * config
     * @return
     */
    public  ExchangeThePointConfig getConfig(long mallId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), ExchangeThePointConfig.class);
    }
}
