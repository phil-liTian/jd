package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.nationalCoupon;

import cn.hutool.db.Db;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.ActivityStatusEnum;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.UpdateRankCountRequest;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.UpdateStockCountRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.*;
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
 * @date 2025/10/27
 */
@Repository
public class NationalStockRuleRepository  extends BaseRepository<NationalStockRule> {

    /**
     * 判断是否存在
     * @return
     */
    public  boolean existsByActivityId(long mallId,long activityId,long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ActivityId").is(activityId)
                .and(DBConsts.IS_DEL).is(false);
        if(id>0){
            criteria=criteria.and(DBConsts.ID).ne(id);
        }
        return mongoTemplate.exists(new Query(criteria), NationalStockRule.class);
    }

    /**
     * 更新活动信息
     * @param rule
     * @return
     */
    public NationalStockRule updateStockRule(NationalStockRule rule,long updateStockCount){
        Criteria criteria = Criteria.where(DBConsts.ID).is(rule.getId());
        Update update = new Update();
//        update.set("ActivityId",rule.getActivityId());
//        update.set("ActivityName",rule.getActivityName());
        update.set("RuleName",rule.getRuleName());
//        update.set("RuleType",rule.getRuleType());
//        update.set("Years",rule.getYears());
//        update.set("Months",rule.getMonths());
//        update.set("Weeks",rule.getWeeks());
//        update.set("FixedTimes",rule.getFixedTimes());
//        update.inc("AllStockCount",-updateStockCount);
//        update.inc("AllRemainStockCount",-updateStockCount);
//        update.set("MaxStockCount",rule.getMaxStockCount());
//        update.set("MinStockCount",rule.getMinStockCount());
//        update.set("MinStockCount",rule.getMinStockCount());
        update.set(DBConsts.UPDATOR_ID,rule.getUpdatorId());
        update.set(DBConsts.UPDATOR,rule.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, NationalStockRule.class);
    }

    /**
     *获取释放库存规则
     * @return
     */
    public NationalStockRule getRule(long mallId, long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.findOne(new Query(criteria), NationalStockRule.class);
    }

    /**
     * 更新活动信息
     * @param rule
     * @return
     */
    public NationalStockRule updateRuleStatus(NationalStockRule rule){
        Criteria criteria = Criteria.where(DBConsts.ID).is(rule.getId());
        Update update = new Update();
        if(rule.getStatus()== ActivityStatusEnum.DELETE.getCode()){
            update.set(DBConsts.IS_DEL,true);
        }else{
            update.set("Status",rule.getStatus());
        }
        update.set(DBConsts.UPDATOR_ID,rule.getUpdatorId());
        update.set(DBConsts.UPDATOR,rule.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, NationalStockRule.class);
    }


    /**
     * 修改库存
     * @param request
     * @return
     */
    public NationalStockRule updateStockCount(UpdateStockCountRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria =  Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and(DBConsts.IS_DEL).is(false);
        if(request.getStockCount()<0){
            criteria=criteria.and("AllRemainStockCount").gte(-request.getStockCount());
        }
        Update update = new Update();
        update.inc("AllStockCount",request.getStockCount());
        update.inc("AllRemainStockCount",request.getStockCount());
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify
                (new Query(criteria), update,options, NationalStockRule.class);

    }
}
