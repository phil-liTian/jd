package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.xingdong;

import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.UpdateRankCountRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongRights;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 型动计划权益管理Repository
 * @author liuxiaoqing45
 * @date 2026-01-08
 */
@Repository
public class XingdongRightsRepository extends BaseRepository<XingdongRights> {

    /**
     * 更新权益信息
     * @param rights
     * @return
     */
    public XingdongRights updateRights(XingdongRights rights){
        Criteria criteria = Criteria.where(DBConsts.ID).is(rights.getId());
        Update update = new Update();
        update.set("Name", rights.getName());
        update.set("Icon", rights.getIcon());
        update.set("Description", rights.getDescription());
        update.set("Introduction", rights.getIntroduction());
        update.set("ReceiveTip", rights.getReceiveTip());
        update.set("PutInTime", rights.getPutInTime());
        update.set("MonthInterval", rights.getMonthInterval());
        update.set("IsShow", rights.isHasShow());
        update.set("CategoryName", rights.getCategoryName());
        update.set("Type", rights.getType());
        update.set(DBConsts.UPDATOR_ID, rights.getUpdatorId());
        update.set(DBConsts.UPDATOR, rights.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongRights.class);
    }


    /**
     * 投放券
     * @param rights
     * @return
     */
    public XingdongRights putCoupon(XingdongRights rights){
        Criteria criteria = Criteria.where(DBConsts.ID).is(rights.getId());
        Update update = new Update();
        update.set(DBConsts.STATUS, 1);
        update.set("CouponPutId", rights.getCouponPutId());
        update.set("CouponType", rights.getCouponType());
        update.set("CouponName", rights.getCouponName());
        update.set(DBConsts.UPDATOR_ID, rights.getUpdatorId());
        update.set(DBConsts.UPDATOR, rights.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongRights.class);
    }
    /**
     * 根据商场ID和权益ID获取权益
     * @param mallId
     * @param id
     * @return
     */
    public XingdongRights getRights(long mallId, long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.findOne(new Query(criteria), XingdongRights.class);
    }

    /**
     * 更新权益状态
     * @param rights
     * @return
     */
    public XingdongRights updateRightsStatus(XingdongRights rights){
        Criteria criteria = Criteria.where(DBConsts.ID).is(rights.getId());
        Update update = new Update();
        update.set("Status", rights.getStatus());
        update.set(DBConsts.UPDATOR_ID, rights.getUpdatorId());
        update.set(DBConsts.UPDATOR, rights.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongRights.class);
    }

    /**
     * 更新权益显示状态
     * @param rights
     * @return
     */
    public XingdongRights updateRightsShowStatus(XingdongRights rights){
        Criteria criteria = Criteria.where(DBConsts.ID).is(rights.getId());
        Update update = new Update();
        update.set("IsShow", rights.isHasShow());
        update.set(DBConsts.UPDATOR_ID, rights.getUpdatorId());
        update.set(DBConsts.UPDATOR, rights.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongRights.class);
    }

    /**
     * 更新库存数量
     * @param rights
     * @return
     */
    public XingdongRights updateStockCount(XingdongRights rights){
        Criteria criteria = Criteria.where(DBConsts.ID).is(rights.getId());
        Update update = new Update();
        update.inc("StockCount", rights.getStockCount());
        update.inc("UsableCount", rights.getStockCount());
        update.set(DBConsts.UPDATOR_ID, rights.getUpdatorId());
        update.set(DBConsts.UPDATOR, rights.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongRights.class);
    }

    /**
     * 根据商场ID获取权益列表
     * @param mallId
     * @return
     */
    public List<XingdongRights> getRightsList(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongRights.class);
    }

    /**
     * 获取启用的权益列表
     * @param mallId
     * @return
     */
    public List<XingdongRights> getEnabledRightsList(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("Status").is(1)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongRights.class);
    }

    /**
     * 根据权益类型获取权益列表
     * @param mallId
     * @param rightsType
     * @return
     */
    public List<XingdongRights> getRightsListByType(long mallId, int rightsType){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("RightsType").is(rightsType)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongRights.class);
    }

    /**
     * 根据分类名称获取权益列表
     * @param mallId
     * @param categoryName
     * @return
     */
    public List<XingdongRights> getRightsListByCategory(long mallId, String categoryName){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("CategoryName").is(categoryName)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongRights.class);
    }

    /**
     * 根据活动ID获取权益列表
     * @param mallId
     * @param activityId
     * @return
     */
    public List<XingdongRights> getRightsListByActivity(long mallId, long activityId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ActivityIds").in(activityId)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongRights.class);
    }

    /**
     * 减少可用库存
     * @param id
     * @param count
     * @return
     */
    public boolean decreaseUsableCount(long id, long count){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and("UsableCount").gte(count);
        Update update = new Update();
        update.inc("UsableCount", -count);
        return mongoTemplate.updateFirst(new Query(criteria), update, XingdongRights.class).getModifiedCount() > 0;
    }

    /**
     * 增加可用库存
     * @param id
     * @param count
     * @return
     */
    public boolean increaseUsableCount(long id, long count){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("UsableCount", count);
        return mongoTemplate.updateFirst(new Query(criteria), update, XingdongRights.class).getModifiedCount() > 0;
    }
    /**
     * 更新权重
     * @param request 入参
     */
    public XingdongRights updateRankCount(UpdateRankCountRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria =  Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and(DBConsts.IS_DEL).is(false);
        Update update = new Update();
        update.set("Rank",request.getRank());
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify
                (new Query(criteria), update,options, XingdongRights.class);

    }
}