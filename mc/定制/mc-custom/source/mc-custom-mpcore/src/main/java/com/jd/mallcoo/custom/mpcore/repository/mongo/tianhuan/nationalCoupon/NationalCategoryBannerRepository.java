package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.ActivityStatusEnum;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalCategoryBanner;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-21
 */
@Repository
public class NationalCategoryBannerRepository  extends BaseRepository<NationalCategoryBanner> {


    /**
     *获取banner
     * @return
     */
    public NationalCategoryBanner getBanner(long mallId, long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.findOne(new Query(criteria), NationalCategoryBanner.class);
    }


    /**
     * 更新Banner信息
     * @param banner
     * @return
     */
    public NationalCategoryBanner updateNationalCategoryBanner(NationalCategoryBanner banner){
        Criteria criteria = Criteria.where(DBConsts.ID).is(banner.getId());
        Update update = new Update();
        update.set("Title",banner.getTitle());
        update.set("Image",banner.getImage());
        update.set("LinkUrl",banner.getLinkUrl());
        update.set("SystemId",banner.getSystemId());
        update.set("SystemDesc",banner.getSystemDesc());
        update.set("UserGroup",banner.getUserGroup());
        update.set("Trigger",banner.getTrigger());
        update.set("StartTime",banner.getStartTime());
        update.set("EndTime",banner.getEndTime());
        update.set(DBConsts.UPDATOR_ID,banner.getUpdatorId());
        update.set(DBConsts.UPDATOR,banner.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, NationalCategoryBanner.class);
    }
    /**
     * 更新活动信息
     * @param activity
     * @return
     */
    public NationalCategoryBanner updateBannerStatus(NationalCategoryBanner activity){
        Criteria criteria = Criteria.where(DBConsts.ID).is(activity.getId());
        Update update = new Update();
        if(activity.getStatus()== ActivityStatusEnum.DELETE.getCode()){
            update.set(DBConsts.IS_DEL,true);
        }else{
            update.set("Status",activity.getStatus());
        }
        update.set(DBConsts.UPDATOR_ID,activity.getUpdatorId());
        update.set(DBConsts.UPDATOR,activity.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, NationalCategoryBanner.class);
    }
}

