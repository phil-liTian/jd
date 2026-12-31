package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceRegisterConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 广播服务，失物/捡拾配置
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
@Repository
public class ServiceRegisterConfigRepository extends BaseRepository<HJServiceRegisterConfig> {
    /**
     * 根据商场ID和类型获取全局配置
     * @param mallID
     * @param type
     * @return
     */
    public HJServiceRegisterConfig getConfigByTypeAndMallID(long mallID,int type){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID);
        criteria.and("IsDel").ne(true);
        criteria.and("Type").is(type);
        return mongoTemplate.findOne(new Query(criteria), HJServiceRegisterConfig.class);
    }

    public boolean updateConfig(HJServiceRegisterConfig config){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("Agreement", config.getAgreement());
        update.set("AdvertPhoto", config.getAdvertPhoto());
        update.set("AdvertUrl", config.getAdvertUrl());
        update.set("AdvertSysFunctionID", config.getAdvertSysFunctionID());
        update.set("ServicePhone", config.getServicePhone());
        update.set("ServiceAddress", config.getServiceAddress());
        update.set("WarmPrompt", config.getWarmPrompt());
        update.set("Categories", config.getCategories());
        update.set("IsShowLostAndFound", config.getShowLostAndFound());
        update.set("BroadcastCategoryId", config.getBroadcastCategoryId());
        update.set("ServiceAddressSysID", config.getServiceAddressSysID());
        update.set("ServiceAddressUrl", config.getServiceAddressUrl());
        update.set("LimitBroadcastsNumber",config.getLimitBroadcastsNumber());
        update.set("RejectReasons",config.getRejectReasons());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJServiceRegisterConfig.class);
        return updateResult.getModifiedCount() > 0;
    }
}
