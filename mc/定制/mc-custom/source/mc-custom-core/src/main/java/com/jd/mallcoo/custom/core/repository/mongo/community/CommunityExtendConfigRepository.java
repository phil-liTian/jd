package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityExtendConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class CommunityExtendConfigRepository extends BaseRepository<CommunityExtendConfig> {
    /**
     *根据mallId获取config
     * @return
     */
    public CommunityExtendConfig getConfigByMallId(long mallId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        var config= mongoTemplate.findOne(new Query(where),CommunityExtendConfig.class);
        if(config==null){
            config=new CommunityExtendConfig();
            config.setHasScanImage(false);
            config.setHasScanText(false);
        }
        return  config;
    }
}
