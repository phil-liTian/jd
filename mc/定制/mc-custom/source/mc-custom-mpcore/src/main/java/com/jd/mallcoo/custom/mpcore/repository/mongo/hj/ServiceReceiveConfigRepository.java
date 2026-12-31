package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.mp.contract.request.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceReceiveConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class ServiceReceiveConfigRepository extends BaseRepository<HJServiceReceiveConfig> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public HJServiceReceiveConfig getServiceReceiveConfigByID(long id) {
        /**
         * 根据id查询配置信息
         */
        HJServiceReceiveConfig entity = HJServiceReceiveConfig.CreateEntity(HJServiceReceiveConfig.class);
        entity.setId(id);
        return queryById(entity);
    }


    public HJServiceReceiveConfig getBonusConfigByMallID(BonusConfigRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("IsDel").is(false);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, HJServiceReceiveConfig.class);
    }

}
