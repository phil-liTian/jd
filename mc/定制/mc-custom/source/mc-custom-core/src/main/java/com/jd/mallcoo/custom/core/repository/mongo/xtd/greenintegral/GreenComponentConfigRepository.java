package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenComponentConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenConventionShop;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class GreenComponentConfigRepository extends BaseRepository<GreenComponentConfig> {
    /**
     *根据code获取配置
     * @return
     */
    public GreenComponentConfig getConfigByCode(long mallId,String code){
        Criteria criteria = Criteria.where("Code").is(code).and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), GreenComponentConfig.class);
    }
}
