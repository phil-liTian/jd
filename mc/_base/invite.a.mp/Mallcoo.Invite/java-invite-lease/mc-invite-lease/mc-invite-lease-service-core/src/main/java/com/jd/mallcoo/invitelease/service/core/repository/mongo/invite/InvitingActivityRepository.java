package com.jd.mallcoo.invitelease.service.core.repository.mongo.invite;

import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.InvitingActivity;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;


@Repository
public class InvitingActivityRepository extends BaseRepository<InvitingActivity, Long> {

    public InvitingActivity findByMallIdAndStatusAndActivityTypeAndTimeRange(
            Long mallId, Integer status, Integer activityType, LocalDateTime currentTime) {

        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("Status").is(status)
                .and("ActivityType").is(activityType)
                .and("StartTime").lte(currentTime)
                .and("EndTime").gt(currentTime);

        return queryOne(criteria);
    }

    /**
     * 查询在线状态且不是指定活动类型的邀新活动
     * 对应.NET代码：e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.ActivityType != InviteActivityType.StudentInvite && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now
     *
     * @param mallId 商场ID
     * @param status 状态
     * @param excludeActivityType 排除的活动类型
     * @param currentTime 当前时间
     * @return 邀新活动
     */
    public InvitingActivity findByMallIdAndStatusAndActivityTypeNotAndTimeRange(
            Long mallId, Integer status, Integer excludeActivityType, LocalDateTime currentTime) {

        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("Status").is(status)
                .and("ActivityType").ne(excludeActivityType)  // 使用ne表示不等于
                .and("StartTime").lte(currentTime)
                .and("EndTime").gt(currentTime);

        return queryOne(criteria);
    }

    /**
     * 减库存 - 减少优惠券规则列表中指定索引的剩余数量
     * 对应.NET代码：await invitingActivityRepo.FindOneAndUpdateAsync(e => e.ID == activity.ID, Builders<InvitingActivity>.Update.Inc(e => e.CouponRuleListFriends[ruleIndex].RemainCount, -couponRule.RewardCount))
     *
     * @param activityId 活动ID
     * @param ruleIndex 规则索引
     * @param reduceCount 减少的数量
     * @return 更新结果
     */
    public InvitingActivity reduceCouponRuleRemainCount(Long activityId, int ruleIndex, int reduceCount) {
        Update update = new Update().inc("CouponRuleListFriends." + ruleIndex + ".RemainCount", -reduceCount);
        return getMongoTemplate().findAndModify(Query.query(Criteria.where(DBConsts.ID).is(activityId)), update, InvitingActivity.class);
    }


    public InvitingActivity reduceCouponRuleRemainCount(Long activityId, int rewardRuleIndex, int ruleIndex, int reduceCount) {
        Update update = new Update().inc("InviteRewardRuleList." + rewardRuleIndex +".CouponRuleList." + ruleIndex + ".RemainCount", -reduceCount);
        return getMongoTemplate().findAndModify(Query.query(Criteria.where(DBConsts.ID).is(activityId)), update, InvitingActivity.class);
    }


}
