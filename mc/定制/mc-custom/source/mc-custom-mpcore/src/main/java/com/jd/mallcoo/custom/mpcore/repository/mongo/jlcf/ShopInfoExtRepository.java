package com.jd.mallcoo.custom.mpcore.repository.mongo.jlcf;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jlcf.ShopInfoExt;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-05-06
 */
@Repository
public class ShopInfoExtRepository extends BaseStringRepository<ShopInfoExt> {


    /**
     * 更新或者插入
     * @param shopInfoExt
     * @return
     */
    public ShopInfoExt findAndUpdate(ShopInfoExt shopInfoExt){
        var where= Criteria.where(DBConsts.MAll_ID).is(shopInfoExt.getMallId()).and(DBConsts.ID).is(shopInfoExt.getMallId()+"_"+shopInfoExt.getShopId());
        Update update = new Update();
        update.setOnInsert("Creator", shopInfoExt.getCreator());
        update.setOnInsert("CreatorID", shopInfoExt.getCreatorId());
        update.setOnInsert("CreateTime", shopInfoExt.getCreateTime());
        update.set(DBConsts.IS_DEL, false);
        update.set("UpdaterID", shopInfoExt.getUpdaterId());
        update.set("UpdateTime", shopInfoExt.getUpdateTime());
        update.set("Updater", shopInfoExt.getUpdater());
        update.set("MallID", shopInfoExt.getMallId());
        update.set("ShopId", shopInfoExt.getShopId());
        update.set("ShopCode", shopInfoExt.getShopCode());
        update.set("ShopCode_MC", shopInfoExt.getShopCode_mc());
        var query=new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.upsert(true);
        options.returnNew(true);
        return mongoTemplate.findAndModify(query,update, options,ShopInfoExt.class);
    }


    /**
     * 删除
     * @param ids
     * @param updaterId
     * @param updater
     * @param updateTime
     * @param mallId
     * @return
     */
    public ShopInfoExt delete(List<String> ids, long updaterId, String updater, LocalDateTime updateTime,long mallId) {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).is(false).and(DBConsts.ID).in(ids);
        Update update = new Update();
        update.set("UpdaterID", updaterId);
        update.set("UpdateTime", updateTime);
        update.set("Updater", updater);
        update.set(DBConsts.IS_DEL, true);
        var query=new Query(where);
        return mongoTemplate.findAndModify(query,update, ShopInfoExt.class);
    }
}

