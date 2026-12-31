package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenComponentConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenIntegralExchangeRule;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
/**
 * @author liuxiaoqing45
 * @date 2022-08-12
 */
@Repository
public class GreenIntegralExchangeRuleRepository extends BaseRepository<GreenIntegralExchangeRule> {
    /**
     *根据code获取配置
     * @return
     */
    public GreenIntegralExchangeRule getConfigByMallId(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), GreenIntegralExchangeRule.class);
    }

    /**
     * 更新配置
     * @return
     */
    public boolean updateRule(GreenIntegralExchangeRule rule){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(rule.getMallid());
        var greenIntegralExchangeRule = mongoTemplate.findOne(new Query(where), GreenIntegralExchangeRule.class);
        if (greenIntegralExchangeRule == null) {
            rule.setIsDel(false);
            greenIntegralExchangeRule= mongoTemplate.save(rule);
            if(greenIntegralExchangeRule.getId()>0){
                return true;
            }
        } else {
            Update update = new Update();
            update.set("EffectiveTime",rule.getEffectiveTime());
            update.set("RuleLevel",rule.getRuleLevel());
            update.set("RuleName",rule.getRuleName());
            update.set("Integral",rule.getIntegral());
            update.set("GreenIntegral",rule.getGreenIntegral());
            update.set("MinIntegral",rule.getMinIntegral());
            update.set("MaxIntegral",rule.getMaxIntegral());
            update.set("LimitType",rule.getLimitType());
            update.set("LimitNum",rule.getLimitNum());
            update.set(DBConsts.UPDATOR_ID,rule.getUpdatorId());
            update.set(DBConsts.UPDATOR,rule.getUpdator());
            update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
            var options=new FindAndModifyOptions();
            options.returnNew(true);
            greenIntegralExchangeRule= mongoTemplate.findAndModify(new Query(where),update,options, GreenIntegralExchangeRule.class);
            if(greenIntegralExchangeRule!=null){
                return true;
            }
        }
        return false;
    }
}
