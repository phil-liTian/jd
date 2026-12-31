package com.jd.mallcoo.invitelease.api.core.repository.mongo.invite;

import com.jd.mallcoo.invitelease.api.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.invitelease.common.enums.RewardStatus;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.InvitingRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;


@Repository
public class InvitingRecordRepository extends BaseRepository<InvitingRecord, Long> {

    /**
     * 根据条件检查是否存在记录
     * 对应C#: await invitingRecordRepo.ExistsAsync(...)
     */
    public boolean exists(Criteria criteria) {
        return existsPrimary(criteria);
    }


    public InvitingRecord saveInsert(InvitingRecord record){
        return getMongoTemplate().insert(record);
    }
    /**
     * 邀请的用户已被邀请
     * 对应C#: var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteType == InviteRecordType.StudentInvite);
     */
    public boolean existsByMallIdAndBeInviteUIDAndInviteType(Long mallId, Long beInviteUid, Integer inviteType) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("BeInviteUID").is(beInviteUid)
                .and("InviteType").is(inviteType);

        Query query = new Query(criteria);
        return getMongoTemplate().exists(query, InvitingRecord.class);
    }

    /**
     * 检查是否存在邀请记录（包含邀请人UID）
     * 对应C#: var exists = invitingRecordRepo.existsByMallIdAndInviteUIDAndBeInviteUIDAndInviteType(...)
     */
    public boolean existsByMallIdAndInviteUIDAndBeInviteUIDAndInviteType(
            Long mallId, Long inviteUid, Long beInviteUid, Integer inviteType) {

        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("InviteUID").is(inviteUid)
                .and("BeInviteUID").is(beInviteUid)
                .and("InviteType").is(inviteType);

        Query query = new Query(criteria);
        return getMongoTemplate().exists(query, InvitingRecord.class);
    }

    /**
     * 统计邀请数量
     * 对应C#: long totalInviteCount = invitingRecordRepo.countByMallIdAndActivityIdAndInviteUID(...)
     */
    public long countByMallIdAndActivityIdAndInviteUID(Long mallId, Long activityId, Long inviteUid) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("ActivityId").is(activityId)
                .and("InviteUID").is(inviteUid);

        return countPrimary(criteria);
    }

    /**
     * 根据多个条件查询单个邀请记录
     */
    public InvitingRecord findOneByMallIdAndBeInviteUIDAndInviteType(Long mallId, Long beInviteUid, Integer inviteType) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("BeInviteUID").is(beInviteUid)
                .and("InviteType").is(inviteType);

        Query query = new Query(criteria);
        return getMongoTemplate().findOne(query, InvitingRecord.class);
    }

    /**
     * 根据多个条件查询邀请记录列表
     */
    public List<InvitingRecord> findByMallIdAndInviteUIDAndInviteType(Long mallId, Long inviteUid, Integer inviteType) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("InviteUID").is(inviteUid)
                .and("InviteType").is(inviteType);

        Query query = new Query(criteria);
        return getMongoTemplate().find(query, InvitingRecord.class);
    }



    public InvitingRecord findOneAndUpdateOrCreate(InvitingRecord request) {
        // 创建查询条件：查找未奖励的记录
        Query query = new Query(
                Criteria.where(DBConsts.MAll_ID).is(request.getMallId()).and("InviteNo").is(request.getInviteNo())
        );

        // 创建更新操作
        Update update = new Update()
                .set("InvitingRewardLogID", request.getInvitingRewardLogId())
                .set("InviteRewardRuleNo", request.getInviteRewardRuleNo())
                .set("UpdateTime", LocalDateTime.now());
        if(request.getRewardStatus() == RewardStatus.WAIT_REWARD.getCode()){
            update.set("RewardStatus", RewardStatus.WAIT_REWARD.getCode());
        }

        // 设置upsert为true，表示如果不存在就创建
        FindAndModifyOptions options = FindAndModifyOptions.options().upsert(false).returnNew(true);

        // 执行更新操作
        return getMongoTemplate().findAndModify(query, update, options, InvitingRecord.class);
    }

    /**
     * 更新被邀请人奖励相关字段
     * @param record 包含更新数据的邀请记录对象
     * @return 更新后的邀请记录
     */
    public InvitingRecord updateBeInviteRewardFields(InvitingRecord record) {
        // 创建查询条件：根据商场ID和邀请编号查找记录
        Query query = new Query(
                Criteria.where("MallID").is(record.getMallId()).and("InviteNo").is(record.getInviteNo())
        );

        // 创建更新操作，设置所有被邀请人奖励相关字段
        Update update = new Update()
                .set("UpdateTime", LocalDateTime.now())
                .set("BeRewardStatus", record.getBeRewardStatus());

        // 根据字段是否为空来决定是否更新
        update.set("IsRewardBonusFriends", record.isHasRewardBonusFriends());
        if (record.getRewardBonusFriends() != null) {
            update.set("RewardBonusFriends", record.getRewardBonusFriends());
        }
        if (record.getIsRewardCouponFriends() != null) {
            update.set("IsRewardCouponFriends", record.getIsRewardCouponFriends());
        }
        if (record.getRewardCouponListFriends() != null) {
            update.set("RewardCouponListFriends", record.getRewardCouponListFriends());
        }
        if (record.getIsRewardGameFriends() != null) {
            update.set("IsRewardGameFriends", record.getIsRewardGameFriends());
        }
        if (record.getRewardGameListFriends() != null) {
            update.set("RewardGameListFriends", record.getRewardGameListFriends());
        }
        if (record.getIsRewardTuanFriends() != null) {
            update.set("IsRewardTuanFriends", record.getIsRewardTuanFriends());
        }
        if (record.getRewardTuanListFriends() != null) {
            update.set("RewardTuanListFriends", record.getRewardTuanListFriends());
        }
        if (record.getIsRewardManZengFriends() != null) {
            update.set("IsRewardManZengFriends", record.getIsRewardManZengFriends());
        }
        if (record.getRewardManZengListFriends() != null) {
            update.set("RewardManZengListFriends", record.getRewardManZengListFriends());
        }

        // 设置upsert为false，只更新现有记录
        FindAndModifyOptions options = FindAndModifyOptions.options().upsert(false).returnNew(true);

        // 执行更新操作
        return getMongoTemplate().findAndModify(query, update, options, InvitingRecord.class);
    }

    /**
     * 检查是否存在非微信邀请和非学生邀请类型的记录
     * 对应C#: var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteType != InviteRecordType.WXInvite && e.InviteType != InviteRecordType.StudentInvite);
     */
    public boolean existsByMallIdAndBeInviteUIDAndInviteTypeNotIn(Long mallId, Long beInviteUid, List<Integer> excludeInviteTypes) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("BeInviteUID").is(beInviteUid)
                .and("InviteType").nin(excludeInviteTypes);  // 使用nin表示不在列表中

        return existsPrimary(criteria);
    }

    /**
     * 根据条件查找并更新记录，如果不存在则创建（upsert）
     * 对应C#: await invitingRecordRepo.FindOneAndUpdateAsync(e => ..., inviteRecord, true)
     *
     * @param inviteRecord 要更新/插入的邀请记录
     * @return 更新或插入后的记录
     */
    public InvitingRecord findAndUpdateOrCreate(InvitingRecord inviteRecord) {
        // 创建查询条件
        Query query = new Query(
            Criteria.where("MallID").is(inviteRecord.getMallId())
                .and("BeInviteUID").is(inviteRecord.getBeInviteUID())
                .and("InviteUID").is(inviteRecord.getInviteUID())
                .and("ActivityID").is(inviteRecord.getActivityId())
                .and("InviteType").is(inviteRecord.getInviteType())
        );

        // 创建更新操作 - 更新所有字段
        Update update = new Update();
        if (inviteRecord.getInviteNo() != null) {
            update.set("InviteNo", inviteRecord.getInviteNo());
        }
        if (inviteRecord.getActivityNo() != null) {
            update.set("ActivityNo", inviteRecord.getActivityNo());
        }
        if (inviteRecord.getActivityName() != null) {
            update.set("ActivityName", inviteRecord.getActivityName());
        }
        if (inviteRecord.getActivityBusinessConfigId() != null) {
            update.set("ActivityBusinessConfigId", inviteRecord.getActivityBusinessConfigId());
        }
        if (inviteRecord.getActivityBusinessCode() != null) {
            update.set("ActivityBusinessCode", inviteRecord.getActivityBusinessCode());
        }
        if (inviteRecord.getQrCodeId() != null) {
            update.set("QrCodeId", inviteRecord.getQrCodeId());
        }
        if (inviteRecord.getBeInviteCardNo() != null) {
            update.set("BeInviteCardNo", inviteRecord.getBeInviteCardNo());
        }
        if (inviteRecord.getBeInviteMobile() != null) {
            update.set("BeInviteMobile", inviteRecord.getBeInviteMobile());
        }
        if (inviteRecord.getBeInviteName() != null) {
            update.set("BeInviteName", inviteRecord.getBeInviteName());
        }
        if (inviteRecord.getInviteCardNo() != null) {
            update.set("InviteCardNo", inviteRecord.getInviteCardNo());
        }
        if (inviteRecord.getInviteMobile() != null) {
            update.set("InviteMobile", inviteRecord.getInviteMobile());
        }
        if (inviteRecord.getInviteName() != null) {
            update.set("InviteName", inviteRecord.getInviteName());
        }
        if (inviteRecord.getInviteTime() != null) {
            update.set("InviteTime", inviteRecord.getInviteTime());
        }
        if (inviteRecord.getRewardStatus() != null) {
            update.set("RewardStatus", inviteRecord.getRewardStatus());
        }
        if (inviteRecord.getBeRewardStatus() != null) {
            update.set("BeRewardStatus", inviteRecord.getBeRewardStatus());
        }

        // 设置 upsert=true，如果不存在就创建；returnNew=true 返回更新后的记录
        FindAndModifyOptions options = FindAndModifyOptions.options().upsert(true).returnNew(true);

        // 执行原子更新操作
        return getMongoTemplate().findAndModify(query, update, options, InvitingRecord.class);
    }


    /**
     * 更新邀请人奖励相关字段
     * @param record 包含更新数据的邀请记录对象
     * @return 更新后的邀请记录
     */
    public InvitingRecord updateInviteRewardFields(InvitingRecord record) {
        // 创建查询条件：根据商场ID和邀请编号查找记录
        Query query = new Query(
                Criteria.where("MallID").is(record.getMallId()).and("InviteNo").is(record.getInviteNo())
        );

        // 创建更新操作，设置所有邀请人奖励相关字段
        Update update = new Update()
                .set("UpdateTime", LocalDateTime.now())
                .set("RewardStatus", record.getRewardStatus());

        // 根据字段是否为空来决定是否更新
        update.set("IsRewardBonus", record.isHasRewardBonus());

        if (record.getRewardBonus() != null) {
            update.set("RewardBonus", record.getRewardBonus());
        }
        if (record.getIsRewardCoupon() != null) {
            update.set("IsRewardCoupon", record.getIsRewardCoupon());
        }
        if (record.getRewardCouponList() != null) {
            update.set("RewardCouponList", record.getRewardCouponList());
        }
        if (record.getIsRewardGame() != null) {
            update.set("IsRewardGame", record.getIsRewardGame());
        }
        if (record.getRewardGameList() != null) {
            update.set("RewardGameList", record.getRewardGameList());
        }
        if (record.getIsRewardTuan() != null) {
            update.set("IsRewardTuan", record.getIsRewardTuan());
        }
        if (record.getRewardTuanList() != null) {
            update.set("RewardTuanList", record.getRewardTuanList());
        }
        if (record.getIsRewardManZeng() != null) {
            update.set("IsRewardManZeng", record.getIsRewardManZeng());
        }
        if (record.getRewardManZengList() != null) {
            update.set("RewardManZengList", record.getRewardManZengList());
        }

        // 设置upsert为false，只更新现有记录
        FindAndModifyOptions options = FindAndModifyOptions.options().upsert(false).returnNew(true);

        // 执行更新操作
        return getMongoTemplate().findAndModify(query, update, options, InvitingRecord.class);
    }
}
