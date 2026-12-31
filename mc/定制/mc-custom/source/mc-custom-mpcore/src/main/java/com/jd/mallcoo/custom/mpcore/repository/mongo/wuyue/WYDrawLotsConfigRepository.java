package com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.yubei.WYDrawLotsRequest;
import com.jd.mallcoo.custom.mp.contract.response.yubei.WYDrawLotsResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYComponentConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLots;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLotsConfig;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class WYDrawLotsConfigRepository extends BaseRepository<WYDrawLotsConfig> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public WYDrawLotsConfig getWYDrawLotsConfigByMallID(long mallID) {
        Criteria criteria = Criteria.where("MallID").is(mallID).and("IsDel").is(false);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, WYDrawLotsConfig.class);
    }

}
