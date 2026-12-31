package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.styleinvitenew;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewConfig;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 @author liuxiaoqing45
 * @date 2022-11-15
 */
@Repository
public class InviteNewConfigRepository extends BaseRepository<InviteNewConfig> {
    /**
     * 获取配置
     * @return
     */
    public InviteNewConfig getInviteNewConfig(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), InviteNewConfig.class);
    }
    /**
     * 获取配置
     * @return
     */
     public  InviteNewConfig updateInviteNewConfig(InviteNewConfig config){
         Criteria where = Criteria.where(DBConsts.ID).is(config.getId());
         Update update = new Update();
         update.set("BannerList",config.getBannerList());
         update.set("BubbleList",config.getBubbleList());
         update.set("IconList",config.getIconList());
         update.set("InviteNewBackground",config.getInviteNewBackground());
         update.set("ShopBannerList",config.getShopBannerList());
         update.set(DBConsts.UPDATOR_ID,config.getUpdatorId());
         update.set(DBConsts.UPDATOR,config.getUpdator());
         update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
         var options=new FindAndModifyOptions();
         options.returnNew(true);
         return mongoTemplate.findAndModify(new Query(where),update,options, InviteNewConfig.class);
     }
}
