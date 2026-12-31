package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;


/**
 * 全局配置
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
@Repository
public class CommunityConfigRepository extends BaseRepository<CommunityConfig> {
    /**
     * 获取全局配置
     * @param mallId
     * @return
     */
    public CommunityConfig getConfig(long mallId){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
            return mongoTemplate.findOne(new Query(where), CommunityConfig.class);
        }catch (Exception ex)
        {
            throw new BizException(0,"操作失败");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 更新热力值配置
     * @returns
     */
    public CommunityConfig updateThermalValue(CommunityConfig config){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("ActivityPlaceholder", config.getActivityPlaceholder());
        update.set("PromotionPlaceholder", config.getPromotionPlaceholder());
        update.set("TuanPlaceholder", config.getTuanPlaceholder());
        update.set("ArticleThermalValue", config.getArticleThermalValue());
        update.set("ApplyCircleTip", config.getApplyCircleTip());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.push("Logs",new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),"更新基础信息"));
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityConfig.class);
    }

    /**
     * 更新Banner
     * @return
     */
    public CommunityConfig updateBanner(CommunityConfig config){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("TagBanners", config.getTagBanners());
        update.set("Banners", config.getBanners());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.push("Logs",new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),"更新Banner"));
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityConfig.class);
    }

    /**
     * 更新推荐塘
     * @return
     */
    public CommunityConfig updateRecommendCircles(CommunityConfig config){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("RecommendCircle", config.getRecommendCircle());
        update.set("RecommendCircleTitle", config.getRecommendCircleTitle());
        update.set("WhiteCircleListTitle", config.getWhiteCircleListTitle());
        update.set("RedCircleListTitle", config.getRedCircleListTitle());
        update.set("HasManualCircleList", config.isHasManualCircleList());
        update.set("ManualCircleList", config.getManualCircleList());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.push("Logs",new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),"更新推荐塘"));
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityConfig.class);
    }

    /**
     * 更新内部配置
     * @param config
     * @return
     */
    public CommunityConfig updateExtendConfig(CommunityConfig config)
    {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("BannerHeight", config.getRecommendCircles());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.push("Logs",new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),"更新Banner高度"));
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityConfig.class);
    }

    /**
     * 更新Banner
     * @return
     */
    public CommunityConfig updateThermalValueRange(CommunityConfig config){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("ThermalValueRange", config.getThermalValueRange());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.push("Logs",new OperateLog(currentUser.getId(),
                currentUser.getName(),LocalDateTime.now(),"更新\n" +
                "自动推荐帖热力值取值范围"));
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityConfig.class);
    }
}
