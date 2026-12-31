package com.jd.mallcoo.custom.core.repository.mongo.hj;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceRegisterConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2022-04-13
 */
@Repository
public class ServiceRegisterConfigRepository extends BaseRepository<HJServiceRegisterConfig> {
    /**
     * 根据商场ID和类型获取全局配置
     * @param mallID
     * @param type
     * @return
     */
    public HJServiceRegisterConfig getConfigByTypeAndMallID(long mallID,int type){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID);
        criteria.and("IsDel").ne(true);
        criteria.and("Type").is(type);
        return mongoTemplate.findOne(new Query(criteria), HJServiceRegisterConfig.class);
    }
}
