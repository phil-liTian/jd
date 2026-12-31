package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.DonationProject;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenConventionShop;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 公约商户
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
@Repository
public class GreenConventionShopRepository extends BaseRepository<GreenConventionShop> {
    /**
     * 获取项目详情
     * @param id
     * @param mallId
     * @return
     */
    public GreenConventionShop getShop(long id, long mallId)
    {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), GreenConventionShop.class);
    }
}
