package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenComponentConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenConventionShop;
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
public class GreenComponentConfigRepository extends BaseRepository<GreenComponentConfig> {
    /**
     *根据code获取配置
     * @return
     */
    public GreenComponentConfig getConfigByCode(long mallId,String code){
        Criteria criteria = Criteria.where("Code").is(code).and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), GreenComponentConfig.class);
    }

    /**
     * 更新配置
     * @return
     */
    public boolean updateConfig(GreenComponentConfig config){
        Criteria where = Criteria.where("Code").is(config.getCode()).and(DBConsts.MAll_ID).is(config.getMallid());
        var greenComponentConfig = mongoTemplate.findOne(new Query(where), GreenComponentConfig.class);
        if (greenComponentConfig == null) {
            config.setIsDel(false);
            greenComponentConfig= mongoTemplate.save(config);
            if(greenComponentConfig.getId()>0){
                return true;
            }
        } else {
            Update update = new Update();
            update.set("Content",config.getContent());
            update.set(DBConsts.UPDATOR_ID,config.getUpdatorId());
            update.set(DBConsts.UPDATOR,config.getUpdator());
            update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
            var options=new FindAndModifyOptions();
            options.returnNew(true);
            greenComponentConfig= mongoTemplate.findAndModify(new Query(where),update,options, GreenComponentConfig.class);
            if(greenComponentConfig!=null){
                return true;
            }
        }
        return false;
    }
}
