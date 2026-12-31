package com.jd.mallcoo.custom.mpcore.repository.mongo.renheng;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.renheng.ComponentConfig;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
@Repository
public class ComponentConfigRepository extends BaseRepository<ComponentConfig> {
    /**
     * 根据mallId获取配置
     * @return
     */
    public ComponentConfig GetConfigByMallId(long mallId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), ComponentConfig.class);
    }

    /**
     * 更新配置
     * @return
     */
    public ComponentConfig UpdateConfig(ComponentConfig config){
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("CombinedBanners", config.getCombinedBanners());
        update.set("Icons",config.getIcons());
        update.set(DBConsts.UPDATOR_ID,config.getUpdatorId());
        update.set(DBConsts.UPDATOR,config.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        var newConfig = mongoTemplate.findAndModify(new Query(criteria), update, options,ComponentConfig.class);
        return newConfig;
    }
}
