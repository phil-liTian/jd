package com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYComponentConfigRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYComponentConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class WYComponentConfigRepository extends BaseRepository<WYComponentConfig> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public WYComponentConfig getComponentConfigByID(long id) {
        /**
         * 根据id查询配置信息
         */
        WYComponentConfig entity = WYComponentConfig.CreateEntity(WYComponentConfig.class);
        entity.setId(id);
        return queryById(entity);
    }


    public WYComponentConfig getComponentConfigByType(long mallID, int type) {
        Criteria criteria = Criteria.where("MallID").is(mallID).and("IsDel").is(false).and("ComponentType").is(type);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, WYComponentConfig.class);
    }



    public Pager<QryWYComponentConfigRes> qryComponentConfigPage(BasePageRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryWYComponentConfigRes.class);
    }

}
