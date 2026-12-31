package com.jd.mallcoo.custom.core.repository.mongo.zhaoshang;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang.DoorConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025-04-21
 */
@Repository
public class DoorConfigRepository extends BaseRepository<DoorConfig> {


    /**
     * 获取门禁配置
     * @return
     */
    public  DoorConfig getConfig(long mallId,long configId){
        var where = Criteria.where(DBConsts.ID).is(configId).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), DoorConfig.class);
    }
}
