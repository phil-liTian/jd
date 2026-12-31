package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenIntegralRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-19
 */
@Repository
public class GreenIntegralRuleRepository extends BaseRepository<GreenIntegralRule> {
    /**
     * 获取商户型规则
     * @return
     */
    public GreenIntegralRule getShopRuleLevel(long mallId,long shopId)
    {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("IsDel").ne(true).and("Shops")
                .elemMatch(Criteria.where("Id").is(shopId)).and("RuleLevel").is(3).and("Status").is(1).and("EffectiveTime").lte(LocalDateTime.now());
        return mongoTemplate.findOne(new Query(where), GreenIntegralRule.class);
    }
    /**
     * 获取业态型规则
     * @return
     */
    public GreenIntegralRule getTypeRuleLevel(long mallId,int typeId,int parentTypeId)
    {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("IsDel").ne(true).and("CommercialTypes")
                .elemMatch(Criteria.where("Id").in(typeId,0).and("ParentID").is(parentTypeId)).and("RuleLevel").is(2).and("Status").is(1).and("EffectiveTime").lte(LocalDateTime.now());
        return mongoTemplate.findOne(new Query(where), GreenIntegralRule.class);
    }
    /**
     * 获取商场型规则
     * @return
     */
    public GreenIntegralRule getMallRuleLevel(long mallId)
    {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("IsDel").ne(true).and("RuleLevel").is(1).and("Status").is(1).and("EffectiveTime").lte(LocalDateTime.now());
        return mongoTemplate.findOne(new Query(where), GreenIntegralRule.class);
    }
}
