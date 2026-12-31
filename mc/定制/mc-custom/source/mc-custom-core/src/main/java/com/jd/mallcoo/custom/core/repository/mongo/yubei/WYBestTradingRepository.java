package com.jd.mallcoo.custom.core.repository.mongo.yubei;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYBestTrading;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInActivity;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@Repository
public class WYBestTradingRepository extends BaseRepository<WYBestTrading> {
    /**
     * 根据ID活动
     * @return
     */
    public WYBestTrading getBestTradingById(long id,long mallId) {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), WYBestTrading.class);
    }

}
