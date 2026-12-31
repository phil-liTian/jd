package com.jd.mallcoo.custom.mpcore.repository.mongo.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryMonthCarUserPageReq;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryMonthCarUserPageRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.GlobalConfig;

import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class GlobalConfigRepository extends BaseRepository<GlobalConfig> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public GlobalConfig getConfig(long id) {
        /**
         * 根据id查询配置信息
         */
        GlobalConfig entity = GlobalConfig.CreateEntity(GlobalConfig.class);
        entity.setId(id);
        return queryById(entity);
    }


    public GlobalConfig qryGlobalConfig(QryConfigRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("IsDel").is(false);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, GlobalConfig.class);
    }
}
