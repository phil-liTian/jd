package com.jd.mallcoo.custom.core.repository.mongo.wuyue;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYComponentConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class WYComponentConfigRepository extends BaseRepository<WYComponentConfig> {
    public List<WYComponentConfig> getComponentConfigList(long mallid) {
        return queryByMallId(mallid);
    }

    public WYComponentConfig getComponentConfigByType(long mallID, int type) {
        Criteria criteria = Criteria.where("MallID").is(mallID).and("IsDel").is(false).and("ComponentType").is(type);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, WYComponentConfig.class);
    }

}
