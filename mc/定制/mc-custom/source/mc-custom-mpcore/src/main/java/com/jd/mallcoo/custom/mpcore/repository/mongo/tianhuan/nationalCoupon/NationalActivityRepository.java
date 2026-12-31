package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.nationalCoupon;

import cn.hutool.core.collection.CollectionUtil;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.UpdateActivityStatusRequest;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.UpdateBonusRequest;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.UpdateRankCountRequest;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.UpdateStockCountRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalActivity;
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
 * @date 2025-08-05
 */
@Repository
public class NationalActivityRepository extends BaseRepository<NationalActivity> {
    /**
     * 更新活动信息
     * @param activity
     * @return
     */
    public NationalActivity updateActivity(NationalActivity activity){
        Criteria criteria = Criteria.where(DBConsts.ID).is(activity.getId());
        Update update = new Update();
        update.set("Name",activity.getName());
        update.set("Thumbnail",activity.getThumbnail());
        update.set("Pictures",activity.getPictures());
        update.set("IsShow",activity.isHasShow());
        update.set("CardTypeIds",activity.getCardTypeIds());
        update.set("CardTypeNames",activity.getCardTypeNames());
        update.set("BITag",activity.getBiTag());
        update.set("ExchangeLimit",activity.getExchangeLimit());
        update.set("PaymentMethod",activity.getPaymentMethod());
        update.set("Bonus",activity.getBonus());
        update.set("Info",activity.getInfo());
        update.set("Rank",activity.getRank());
        update.set("Blurb",activity.getBlurb());
        update.set("DiscountAmount",activity.getDiscountAmount());
        update.set(DBConsts.UPDATOR_ID,activity.getUpdatorId());
        update.set(DBConsts.UPDATOR,activity.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, NationalActivity.class);
    }

    /**
     *
     * @return
     */
    public NationalActivity getActivity(long mallId, long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.findOne(new Query(criteria), NationalActivity.class);
    }


    /**
     * 更新活动信息
     * @param activity
     * @return
     */
    public NationalActivity updateActivityStatus(NationalActivity activity){
        Criteria criteria = Criteria.where(DBConsts.ID).is(activity.getId());
        Update update = new Update();
        update.set("Status",activity.getStatus());
        update.set(DBConsts.UPDATOR_ID,activity.getUpdatorId());
        update.set(DBConsts.UPDATOR,activity.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, NationalActivity.class);
    }

    /**
     * 更新活动状态
     * @param request
     */
    public void updateStatus(UpdateActivityStatusRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if(!CollectionUtil.isEmpty(request.getIds())){
            criteria=criteria.and(DBConsts.ID).in(request.getIds());
        }else{
            criteria=criteria.and(DBConsts.ID).is(request.getId());
        }
        Update update = new Update();
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set("Status",request.getStatus());
        if(request.getStatus()==-1){
            update.set(DBConsts.IS_DEL,true);
        }
        mongoTemplate.updateMulti(new Query(criteria), update, NationalActivity.class);
    }

    /**
     * 更新库存
     * @param request 入参
     */
    public NationalActivity updateStockCount(UpdateStockCountRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria =  Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and(DBConsts.IS_DEL).is(false);
        if(request.getStockCount()<0){
            criteria=criteria.and("UsableCount").gte(-request.getStockCount());
        }
        Update update = new Update();
        update.inc("StockCount",request.getStockCount());
        update.inc("UsableCount",request.getStockCount());
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify
                (new Query(criteria), update,options, NationalActivity.class);
    }

    public NationalActivity updateBonus(UpdateBonusRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria =  Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and(DBConsts.IS_DEL).is(false);
        if(request.getBonus()<0){
            criteria=criteria.and("Bonus").gte(-request.getBonus());
        }
        Update update = new Update();
        update.inc("Bonus",request.getBonus());
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify
                (new Query(criteria), update,options, NationalActivity.class);
    }

    public NationalActivity updateRankCount(UpdateRankCountRequest request){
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
                (new Query(criteria), update,options, NationalActivity.class);

    }
}
