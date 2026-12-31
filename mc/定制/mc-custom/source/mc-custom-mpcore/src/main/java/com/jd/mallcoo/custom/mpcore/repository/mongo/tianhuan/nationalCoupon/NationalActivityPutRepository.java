package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.nationalCoupon;

import cn.hutool.core.collection.CollectionUtil;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.ActivityStatusEnum;
import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.UpdateActivityStatusRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalActivityPut;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalCategory;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-20
 */
@Repository
public class NationalActivityPutRepository extends BaseRepository<NationalActivityPut> {

    /**
     * 判断是否存在
     * @return
     */
    public  boolean existsByActivityIdAndCategoryId(long mallId,long activityId,long categoryId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ActivityId").is(activityId).and("CategoryId").is(categoryId)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.exists(new Query(criteria), NationalActivityPut.class);
    }

    /**
     * 变更状态
     * @return 变更状态
     */
    public  NationalActivityPut updateStatus(NationalActivityPut activityPut){
        Criteria criteria = Criteria.where(DBConsts.ID).is(activityPut.getId());
        Update update = new Update();
        update.set("Status",activityPut.getStatus());
        if(activityPut.getStatus()== ActivityStatusEnum.DELETE.getCode()){
            update.set(DBConsts.IS_DEL,true);
        }
        update.set(DBConsts.UPDATOR_ID,activityPut.getUpdatorId());
        update.set(DBConsts.UPDATOR,activityPut.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, NationalActivityPut.class);
    }


    public void updateActivityStatusByActivityId(UpdateActivityStatusRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.IS_DEL).is(false);
        if(!CollectionUtil.isEmpty(request.getIds())){
            criteria=criteria.and("ActivityId").in(request.getIds());
        }else{
            criteria=criteria.and("ActivityId").is(request.getId());
        }
        Update update = new Update();
        update.set("ActivityStatus",request.getStatus());
        update.set(DBConsts.UPDATOR_ID,0);
        update.set(DBConsts.UPDATOR,"System-同步活动信息");
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateMulti(
                new Query(criteria), update, NationalActivityPut.class);

    }

    /**
     * 更新投放过的活动信息
     */
    public  void updateActivityInfo(NationalActivity activity){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(activity.getMallid()).and("ActivityId").is(activity.getId()).and(DBConsts.IS_DEL).is(false);
        Update update = new Update();
        update.set("ActivityName",activity.getName());
        update.set("ActivityStatus",activity.getStatus());
        update.set("ActivityRank",activity.getRank());
        update.set("ActivityIsShow",activity.isHasShow());
        update.set(DBConsts.UPDATOR_ID,0);
        update.set(DBConsts.UPDATOR,"System-同步活动信息");
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateMulti(
                new Query(criteria), update, NationalActivityPut.class);
    }
}
