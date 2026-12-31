package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalExchangeStatistics;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalStockRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025/10/28
 */
@Repository
public class NationalStockRuleRepository extends BaseRepository<NationalStockRule> {

    /**
     * 扣减库存
     * @param mallId 商场id
     * @param Id 主键id
     * @param count 数量
     * @return 返回值
     */
    public NationalStockRule updateStockCount(long mallId, long Id, long count){
        Criteria criteria=Criteria.where(DBConsts.ID).is(Id).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).is(false);
        if(count<0){
            criteria=criteria.and("AllRemainStockCount").gte(-count);
        }
        Update update = new Update();
        update.inc("AllRemainStockCount",count);
        return mongoTemplate.findAndModify(new Query(criteria),update, NationalStockRule.class);
    }
}
