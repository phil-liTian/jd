package com.jd.mallcoo.custom.mpcore.repository.mongo.xhj;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.ExchangeThePointConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025-06-20
 */
@Repository
public class ExchangeThePointConfigRepository extends BaseRepository<ExchangeThePointConfig> {

    /**
     * 根据mallid获取配置
     * @param mallId
     * @return
     */
    public ExchangeThePointConfig getConfigByMallId(long mallId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.findOne(new Query(where), ExchangeThePointConfig.class);
    }

    /**
     * 更新
     * @param config
     * @return
     */
    public  ExchangeThePointConfig update(ExchangeThePointConfig config){
        var where = Criteria.where(DBConsts.ID).is(config.getId());
        Update update=new Update();
        update.set("StartTime",config.getStartTime());
        update.set("EndTime",config.getEndTime());
        update.set("Bonus",config.getBonus());
        update.set("ThePoint",config.getThePoint());
        update.set("HKDollar",config.getHkDollar());
        update.set("MinBonus",config.getMinBonus());
        update.set("MaxBonus",config.getMaxBonus());
        update.set("LimitDay",config.getLimitDay());
        update.set("LimitMonth",config.getLimitMonth());
        update.set("LimitQuarter",config.getLimitQuarter());
        update.set("Rule",config.getRule());
        update.set("ShareContent",config.getShareContent());
        update.set("RegisterAgreement",config.getRegisterAgreement());
        update.set("ExchangeAgreement",config.getExchangeAgreement());
        update.set("ExcludeBiTag",config.getExcludeBiTag());
        update.set(DBConsts.UPDATOR_ID,config.getUpdatorId());
        update.set(DBConsts.UPDATOR,config.getUpdator());
        update.set(DBConsts.UPDATE_TIME,config.getUpdateTime());
        return mongoTemplate.findAndModify(new Query(where),update, ExchangeThePointConfig.class);
    }
}

