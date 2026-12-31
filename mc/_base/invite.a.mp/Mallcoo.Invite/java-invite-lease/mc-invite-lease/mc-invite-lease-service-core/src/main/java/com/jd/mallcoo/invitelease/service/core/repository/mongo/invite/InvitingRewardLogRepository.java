package com.jd.mallcoo.invitelease.service.core.repository.mongo.invite;

import com.jd.mallcoo.invitelease.pojo.mongo.invite.InvitingRewardLog;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.BaseStringRepository;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;


@Repository
public class InvitingRewardLogRepository extends BaseStringRepository<InvitingRewardLog> {


    /**
     * 根据条件统计奖励记录数
     * 对应.NET代码：await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && e.IsReward && e.InviteRewardRuleNo == rewardRule.InviteRewardRuleNo)
     *
     * @param mallId            商场ID
     * @param inviteUid         邀请人ID
     * @param activityId        活动ID
     * @param isReward          是否已奖励
     * @param inviteRewardRuleNo 奖励规则编号
     * @return 符合条件的记录数量
     */
    public long countByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteRewardRuleNo(
            Long mallId, Long inviteUid, Long activityId, Boolean isReward, String inviteRewardRuleNo) {
        Criteria where = Criteria.where("MallID").is(mallId)
                        .and("InviteUID").is(inviteUid)
                        .and("ActivityID").is(activityId)
                        .and("IsReward").is(isReward)
                        .and("InviteRewardRuleNo").is(inviteRewardRuleNo);

        return countPrimary(where);
    }

    /**
     * 查找并更新奖励记录（如果不存在则创建）
     * 对应.NET代码：await invitingRewardLogRepo.FindOneAndUpdateAsync(invitingRewardLogFilter, invitingRewardLogUpdate, true)
     *
     * @param mallId            商场ID
     * @param inviteUid         邀请人ID
     * @param activityId        活动ID
     * @param activityName      活动名称
     * @param isReward          是否已奖励
     * @param inviteRewardRuleNo 奖励规则编号
     * @param inviteMobile      邀请人手机号
     * @param inviteCount       邀请数量
     * @param recordId          邀请记录ID
     * @return 更新后的奖励记录
     */
    public InvitingRewardLog findOneAndUpdateOrCreate(
            Long mallId, Long inviteUid, Long activityId, String activityName,
            Boolean isReward, String inviteRewardRuleNo, String inviteMobile,
            Integer inviteCount, Long recordId) {
        // 创建查询条件：查找未奖励的记录
        Query query = new Query(
                Criteria.where("MallID").is(mallId)
                        .and("InviteUID").is(inviteUid)
                        .and("ActivityID").is(activityId)
                        .and("IsReward").is(!isReward)
                        .and("InviteRewardRuleNo").is(inviteRewardRuleNo)
        );

        // 创建更新操作
        Update update = new Update()
                .set("MallID", mallId)
                .set("ActivityID", activityId)
                .set("ActivityName", activityName)
                .set("InviteRewardRuleNo", inviteRewardRuleNo)
                .set("IsReward", isReward)
                .set("InviteUID", inviteUid)
                .set("InviteMobile", inviteMobile)
                .set("InviteCount", inviteCount)
                .set("UpdateTime", LocalDateTime.now())
                .push("RecordIDList", recordId);

        // 设置upsert为true，表示如果不存在就创建
        FindAndModifyOptions options = FindAndModifyOptions.options().upsert(true).returnNew(true);

        // 执行更新操作
        return getMongoTemplate().findAndModify(query, update, options, InvitingRewardLog.class);
    }
    

    /**
     * 根据条件查询奖励记录
     * 对应.NET代码：await invitingRewardLogRepo.GetAsync(e => e.MallID == record.MallID && e.InviteUID == record.InviteUID && e.ActivityID == activity.ID && !e.IsReward && e.InviteCount < activity.InvitingCount)
     *
     * @param mallId            商场ID
     * @param inviteUid         邀请人ID
     * @param activityId        活动ID
     * @param isReward          是否已奖励
     * @param invitingCount     邀请数量上限
     * @return 符合条件的奖励记录
     */
    public InvitingRewardLog findByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteCountLessThan(
            Long mallId, Long inviteUid, Long activityId, Boolean isReward, Integer invitingCount) {
        Criteria where = Criteria.where("MallID").is(mallId)
                        .and("InviteUID").is(inviteUid)
                        .and("ActivityID").is(activityId)
                        .and("IsReward").is(isReward)
                        .and("InviteCount").lt(invitingCount);

        Query query = new Query(where);
        return getMongoTemplate().findOne(query, InvitingRewardLog.class);
    }

    /**
     * 根据条件查询奖励记录（包含奖励规则编号）
     * 对应.NET代码：await invitingRewardLogRepo.GetAsync(e => e.MallID == record.MallID && e.InviteUID == record.InviteUID && e.ActivityID == activity.ID && !e.IsReward && e.InviteCount < activity.InvitingCount && e.InviteRewardRuleNo == inviteRewardRule.InviteRewardRuleNo)
     *
     * @param mallId            商场ID
     * @param inviteUid         邀请人ID
     * @param activityId        活动ID
     * @param isReward          是否已奖励
     * @param invitingCount     邀请数量上限
     * @param inviteRewardRuleNo 奖励规则编号
     * @return 符合条件的奖励记录
     */
    public InvitingRewardLog findByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteCountLessThanAndRuleNo(
            Long mallId, Long inviteUid, Long activityId, Boolean isReward,
            Integer invitingCount, String inviteRewardRuleNo) {
        Criteria where = Criteria.where("MallID").is(mallId)
                        .and("InviteUID").is(inviteUid)
                        .and("ActivityID").is(activityId)
                        .and("IsReward").is(isReward)
                        .and("InviteCount").lt(invitingCount)
                        .and("InviteRewardRuleNo").is(inviteRewardRuleNo);

        Query query = new Query(where);
        return getMongoTemplate().findOne(query, InvitingRewardLog.class);
    }

    /**
     * 根据条件查询奖励记录列表
     * 对应.NET代码：查询多个符合条件的奖励记录
     *
     * @param mallId            商场ID
     * @param inviteUid         邀请人ID
     * @param activityId        活动ID
     * @param isReward          是否已奖励
     * @param invitingCount     邀请数量上限
     * @return 符合条件的奖励记录列表
     */
    public List<InvitingRewardLog> findListByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteCountLessThan(
            Long mallId, Long inviteUid, Long activityId, Boolean isReward, Integer invitingCount) {
        Criteria where = Criteria.where("MallID").is(mallId)
                        .and("InviteUID").is(inviteUid)
                        .and("ActivityID").is(activityId)
                        .and("IsReward").is(isReward)
                        .and("InviteCount").lt(invitingCount);

        Query query = new Query(where);
        return getMongoTemplate().find(query, InvitingRewardLog.class);
    }

    /**
     * 更新奖励日志相关字段
     * @param rewardLog 包含更新数据的奖励日志对象
     * @return 更新后的奖励日志
     */
    public InvitingRewardLog updateRewardLogFields(InvitingRewardLog rewardLog) {
        // 创建查询条件：根据ID查找记录
        Query query = new Query(Criteria.where("ID").is(rewardLog.getId()));

        // 创建更新操作，设置所有奖励日志相关字段
        Update update = new Update()
                .set("UpdateTime", LocalDateTime.now())
                .set("IsReward", rewardLog.getIsReward());

        // 根据字段是否为空来决定是否更新
        if (rewardLog.getRewardLogList() != null) {
            update.set("RewardLogList", rewardLog.getRewardLogList());
        }

        // 设置upsert为false，只更新现有记录
        FindAndModifyOptions options = FindAndModifyOptions.options().upsert(false).returnNew(true);

        // 执行更新操作
        return getMongoTemplate().findAndModify(query, update, options, InvitingRewardLog.class);
    }

}
