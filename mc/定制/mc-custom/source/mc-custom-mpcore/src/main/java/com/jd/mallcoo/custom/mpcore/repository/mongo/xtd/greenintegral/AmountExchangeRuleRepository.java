package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.AmountExchangeRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-10-19
 */
@Repository
public class AmountExchangeRuleRepository extends BaseRepository<AmountExchangeRule>
{
    /**
     *根据code获取配置
     * @return
     */
    public AmountExchangeRule getRuleByMallId(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), AmountExchangeRule.class);
    }
    /**
     * 更新项目信息
     * @return
     */
    public AmountExchangeRule updateRule(AmountExchangeRule rule){
        Criteria criteria = Criteria.where(DBConsts.ID).is(rule.getId());
        Update update = new Update();
        update.set("Proportion",rule.getProportion());
        update.set(DBConsts.UPDATOR_ID,rule.getUpdatorId());
        update.set(DBConsts.UPDATOR,rule.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
       return mongoTemplate.findAndModify
                        (new Query(criteria), update, AmountExchangeRule.class);
    }

}
