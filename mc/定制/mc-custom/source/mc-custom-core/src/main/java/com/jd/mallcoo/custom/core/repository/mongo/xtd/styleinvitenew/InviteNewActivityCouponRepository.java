package com.jd.mallcoo.custom.core.repository.mongo.xtd.styleinvitenew;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewActivityCoupon;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
@Repository
public class InviteNewActivityCouponRepository extends BaseRepository<InviteNewActivityCoupon> {
    /**
     * 获取券列表
     * @param activityId
     * @param mallId
     * @return
     */
    public List<InviteNewActivityCoupon> getCoupons(long activityId, long mallId)
    {
        var where = Criteria.where("ActivityId").is(activityId)
                .and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("Status").is(1);
        return mongoTemplate.find(new Query(where), InviteNewActivityCoupon.class);
    }

    /**
     * 获取券
     * @return
     */
    public InviteNewActivityCoupon getCoupon(long activityId,long Id, long mallId){
        var where = Criteria.where(DBConsts.ID).is(Id).and("ActivityId").is(activityId)
                .and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("Status").is(1);
        return mongoTemplate.findOne(new Query(where), InviteNewActivityCoupon.class);
    }

    /**
     * 更新剩余量
     * @return
     */
    public InviteNewActivityCoupon UpdateRemainCount(long activityId,long Id, long mallId,long count){
        var where = Criteria.where(DBConsts.ID).is(Id).and("ActivityId").is(activityId)
                .and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        Update update=new Update();
        update.inc("RemainCount",count);
        return mongoTemplate.findAndModify(new Query(where), update,InviteNewActivityCoupon.class);
    }
}
