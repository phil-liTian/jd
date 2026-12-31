package com.jd.mallcoo.custom.core.repository.mongo.zhonghuan;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ReserveParkingSpaceConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */
@Repository
public class ReserveParkingSpaceConfigRepository extends BaseRepository<ReserveParkingSpaceConfig> {

    /**
     * 获取配置
     * @param mallId
     * @return
     */
    public ReserveParkingSpaceConfig getConfig(long mallId) {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), ReserveParkingSpaceConfig.class);
    }
}
