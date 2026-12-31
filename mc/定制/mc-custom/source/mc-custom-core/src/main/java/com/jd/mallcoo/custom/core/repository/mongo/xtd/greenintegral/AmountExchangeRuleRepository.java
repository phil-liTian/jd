package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.AmountExchangeRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2022-10-14
 */
@Repository
public class AmountExchangeRuleRepository extends BaseRepository<AmountExchangeRule> {
    /**
     * 获取金额兑换规则
     * @return
     */
    public AmountExchangeRule getAmountExchangeRule(long mallId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), AmountExchangeRule.class);
    }
}
