package com.jd.mallcoo.custom.core.repository.mongo.xtd.styleinvitenew;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
@Repository
public class InviteNewConfigRepository extends BaseRepository<InviteNewConfig> {
    /**
     * 获取配置
     * @return
     */
    public InviteNewConfig getInviteNewConfig(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), InviteNewConfig.class);
    }
}
