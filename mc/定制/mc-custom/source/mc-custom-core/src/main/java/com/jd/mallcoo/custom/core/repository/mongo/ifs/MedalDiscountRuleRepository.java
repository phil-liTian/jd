package com.jd.mallcoo.custom.core.repository.mongo.ifs;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.MedalDiscountRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-07-03
 */
@Repository
public class MedalDiscountRuleRepository extends BaseRepository<MedalDiscountRule> {

    /**
     * 根据商场id,功能模块，业务id
     * 获取正在生效的优惠规则
     * @return
     */
    public MedalDiscountRule getDiscountRule(long mallId,int module,long businessId)
    {
        LocalDateTime now= LocalDateTime.now();
        Criteria  where=Criteria.where(DBConsts.MAll_ID).is(mallId).and("Status").is(1).and(DBConsts.IS_DEL).ne(true)
                .and("Module").is(module) .and("BusinessId").is(businessId).and("StartTime").lte(now).and("EndTime").gt(now);
        return mongoTemplate.findOne(new Query(where),MedalDiscountRule.class);
    }
    /**
     * 根据商场id,优惠规则Id
     * 获取正在生效的优惠规则
     * @return
     */
    public MedalDiscountRule getDiscountRule(long mallId,long id)
    {
        LocalDateTime now= LocalDateTime.now();
        Criteria  where=Criteria.where(DBConsts.MAll_ID).is(mallId).and("Status").is(1).and(DBConsts.IS_DEL).ne(true)
                .and(DBConsts.ID).is(id).and("StartTime").lte(now).and("EndTime").gt(now);
        return mongoTemplate.findOne(new Query(where),MedalDiscountRule.class);
    }
}
