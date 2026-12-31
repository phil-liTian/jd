package com.jd.mallcoo.custom.core.repository.mongo.yubei;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLotsConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class WYDrawLotsConfigRepository extends BaseRepository<WYDrawLotsConfig> {

    public WYDrawLotsConfig getDrawLotsConfigByMallID(long mallId) {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), WYDrawLotsConfig.class);
    }

}
