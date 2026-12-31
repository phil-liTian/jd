package com.jd.mallcoo.custom.mpcore.repository.mongo.henglong;

import com.jd.mallcoo.custom.mp.contract.request.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.GlobalConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class BonusConfigRepository extends BaseRepository<BonusConfig> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public BonusConfig getBonusConfigByID(long id) {
        /**
         * 根据id查询配置信息
         */
        BonusConfig entity = BonusConfig.CreateEntity(BonusConfig.class);
        entity.setId(id);
        return queryById(entity);
    }


    public BonusConfig getBonusConfigByMallID(BonusConfigRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("IsDel").is(false);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, BonusConfig.class);
    }

}
