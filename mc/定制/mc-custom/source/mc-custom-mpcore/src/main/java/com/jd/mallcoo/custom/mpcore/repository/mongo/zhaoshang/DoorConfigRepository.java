package com.jd.mallcoo.custom.mpcore.repository.mongo.zhaoshang;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang.DoorConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 */
@Repository
public class DoorConfigRepository extends BaseRepository<DoorConfig> {

    /**
     * 获取配置
     * @param mallId
     * @param id
     * @return
     */
    public DoorConfig getConfig(long mallId, long id) {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), DoorConfig.class);
    }

    /**
     * 更新配置
     * @param config
     * @return
     */
    public DoorConfig updateConfig(DoorConfig config) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId()).and(DBConsts.MAll_ID).is(config.getMallid());
        Update update = new Update();
        update.set("UsageGuideTitle", config.getUsageGuideTitle());
        update.set("UsageGuideContent",config.getUsageGuideContent());
        update.set("AgreementTitle",config.getAgreementTitle());
        update.set("AgreementContent",config.getAgreementContent());
        update.set("ChannelName", config.getChannelName());
        update.set("ChannelId", config.getChannelId());
        update.set("NeedBonus", config.isNeedBonus());
        update.set("Bonus", config.getBonus());
        update.set("OpenLimitByDay", config.getOpenLimitByDay());
        update.set(DBConsts.UPDATOR_ID,config.getUpdatorId());
        update.set(DBConsts.UPDATOR,config.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(new Query(criteria), update, DoorConfig.class);
    }

    /**
     * 获取配置
     * @return
     */
    public List<DoorConfig> getConfigList(long mallId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.find(new Query(where), DoorConfig.class);
    }

    /**
     * 获取配置
     * @return
     */
    public List<DoorConfig> getSelectConfigList(long mallId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        Query query=new Query(where);
        query.fields().include("Id").include("ChannelName");
        return mongoTemplate.find(query, DoorConfig.class);
    }
}
