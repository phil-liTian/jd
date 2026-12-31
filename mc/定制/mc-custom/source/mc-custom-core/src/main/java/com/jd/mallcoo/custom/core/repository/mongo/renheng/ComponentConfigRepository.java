package com.jd.mallcoo.custom.core.repository.mongo.renheng;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.renheng.ComponentConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
@Repository
public class ComponentConfigRepository extends BaseRepository<ComponentConfig> {
    /**
     * 根据mallId获取配置
     * @return
     */
   public ComponentConfig GetConfigByMallId(long mallId){
       var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
       return mongoTemplate.findOne(new Query(where), ComponentConfig.class);
   }
}
