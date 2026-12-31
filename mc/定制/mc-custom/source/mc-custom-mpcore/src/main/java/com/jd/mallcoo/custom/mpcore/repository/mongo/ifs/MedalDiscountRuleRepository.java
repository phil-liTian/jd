package com.jd.mallcoo.custom.mpcore.repository.mongo.ifs;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.MedalDiscountRule;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-06-30
 */
@Repository
public class MedalDiscountRuleRepository extends BaseRepository<MedalDiscountRule> {


    /**
     * 变更状态
     * @return
     */
    public MedalDiscountRule updateStatus(MedalDiscountRule rule)
    {
        var where = Criteria.where(DBConsts.ID).is(rule.getId());
        Update update = new Update();
        update.set("Status",rule.getStatus());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR_ID,rule.getUpdatorId());
        update.set(DBConsts.UPDATOR,rule.getUpdator());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, MedalDiscountRule.class);
    }

    /**
     * 查看是否存在生效的规则
     * @return
     */
    public boolean existsByBusinessId(MedalDiscountRule rule){
        Criteria criteria=Criteria.where(DBConsts.MAll_ID).is(rule.getMallid()).and(DBConsts.ID).ne(rule.getId()).and("Status").is(1).and("Module")
                .is(rule.getModule()).and("BusinessId").is(rule.getBusinessId());
        return mongoTemplate.exists(new Query(criteria),MedalDiscountRule.class);
    }
}

