package com.jd.mallcoo.custom.mpcore.repository.mongo.common;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.common.ShopPointConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-02-25
 */
@Repository
public class ShopPointConfigRepository extends BaseRepository<ShopPointConfig> {

    /**
     * 获取商户积分配置
     * @param mallId
     * @return
     */
    public ShopPointConfig getShopPointConfig(long mallId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(where),ShopPointConfig.class);
    }

    /**
     * 更新配置
     * @param shopPointConfig
     * @return
     */
    public ShopPointConfig updateShopPointConfig(ShopPointConfig shopPointConfig){
        var where= Criteria.where(DBConsts.MAll_ID).is(shopPointConfig.getMallid());
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Update update = new Update();
        update.set("PhotoPointShops", shopPointConfig.getPhotoPointShops());
        update.set("IsPhotoPoint", shopPointConfig.isHasPhotoPoint());
        update.set("PhotoPointContentId", shopPointConfig.getPhotoPointContentId());
        update.set("ScanShops", shopPointConfig.getScanShops());
        update.set("IsScanPoint", shopPointConfig.isHasScanPoint());
        update.set("ScanContentId", shopPointConfig.getScanContentId());
        update.set("AiShops", shopPointConfig.getAiShops());
        update.set("IsAIPoint", shopPointConfig.isHasAIPoint());
        update.set("AIContentId", shopPointConfig.getAiContentId());
        update.set("IsWxMiniAppPoint", shopPointConfig.isHasWxMiniAppPoint());
        update.set("WxMiniAppShops", shopPointConfig.getWxMiniAppShops());
        update.set("WxMiniAppContentId", shopPointConfig.getWxMiniAppContentId());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, ShopPointConfig.class);
    }
}
