package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Repository
public class CommunityConfigRepository extends BaseRepository<CommunityConfig> {
    /**
     *根据mallId获取config
     * @return
     */
    public CommunityConfig getConfigByMallId(long mallId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.findOne(new Query(where),CommunityConfig.class);
    }


    public List<CommunityConfig> getConfigs(){
        var where= Criteria.where(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.find(new Query(where),CommunityConfig.class);
    }
}
