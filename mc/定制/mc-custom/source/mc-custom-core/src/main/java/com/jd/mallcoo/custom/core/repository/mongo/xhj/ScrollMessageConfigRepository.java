package com.jd.mallcoo.custom.core.repository.mongo.xhj;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.ScrollMessageConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class ScrollMessageConfigRepository extends BaseRepository<ScrollMessageConfig> {
    /**
     * 根据mallId获取配置
     * @return
     */
    public ScrollMessageConfig getConfigByMallId(long mallId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), ScrollMessageConfig.class);
    }
}
