package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.xingdong;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongActivity;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 型动计划活动管理Repository
 * @author liuxiaoqing45
 * @date 2026-01-08
 */
@Repository
public class XingdongActivityRepository extends BaseRepository<XingdongActivity> {

    /**
     * 更新活动信息
     * @param activity
     * @return
     */
    public XingdongActivity updateActivity(XingdongActivity activity){
        Criteria criteria = Criteria.where(DBConsts.ID).is(activity.getId());
        Update update = new Update();
        update.set("Name", activity.getName());
        update.set("StartTime", activity.getStartTime());
        update.set("EndTime", activity.getEndTime());
        update.set("Rule", activity.getRule());
        update.set("Categories", activity.getCategories());
        update.set("ShareTitle", activity.getShareTitle());
        update.set("ShareImage", activity.getShareImage());
        update.set("Levels", activity.getLevels());
        update.set("CardTypeIds",activity.getCardTypeIds());
        update.set("CardTypeNames",activity.getCardTypeNames());
        update.set("Banners",activity.getBanners());
        update.set(DBConsts.UPDATOR_ID, activity.getUpdatorId());
        update.set(DBConsts.UPDATOR, activity.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongActivity.class);
    }

    /**
     * 根据商场ID和活动ID获取活动
     * @param mallId
     * @param id
     * @return
     */
    public XingdongActivity getActivity(long mallId, long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.findOne(new Query(criteria), XingdongActivity.class);
    }

    /**
     * 更新活动状态
     * @param activity
     * @return
     */
    public XingdongActivity updateActivityStatus(XingdongActivity activity){
        Criteria criteria = Criteria.where(DBConsts.ID).is(activity.getId());
        Update update = new Update();
        update.set("Status", activity.getStatus());
        update.set(DBConsts.UPDATOR_ID, activity.getUpdatorId());
        update.set(DBConsts.UPDATOR, activity.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongActivity.class);
    }

    /**
     * 根据商场ID获取活动列表
     * @param mallId
     * @return
     */
    public List<XingdongActivity> getActivityList(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongActivity.class);
    }

    /**
     * 获取启用的活动列表
     * @param mallId
     * @return
     */
    public List<XingdongActivity> getSelectActivityList(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                //.and("Status").is(1)
                .and(DBConsts.IS_DEL).is(false);
        Query query = new Query(criteria);
        query.fields().include("id","name");
        return mongoTemplate.find(query, XingdongActivity.class);
    }
}