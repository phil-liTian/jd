package com.jd.mallcoo.custom.core.repository.mongo.xtd.styleinvitenew;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewRewardRecord;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
@Repository
public class InviteNewRewardRecordRepository extends BaseIDRepository<InviteNewRewardRecord> {

    /**
     * 更新发送积分状态
     * @param id
     * @return
     */
    public InviteNewRewardRecord updateRewardBonus(long id,int status,String remarks){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("RewardBonusStatus", status);
        update.set("RewardBonusRemark", remarks);
        return mongoTemplate.findAndModify(new Query(criteria), update, InviteNewRewardRecord.class);
    }

    /**
     * 更新发送积分状态
     * @param id
     * @return
     */
    public InviteNewRewardRecord updateRewardCoupon(long id,int status,String remarks){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("RewardCouponStatus", status);
        update.set("RewardCouponRemark", remarks);
        return mongoTemplate.findAndModify(new Query(criteria), update, InviteNewRewardRecord.class);
    }

    /**
     * 更新发送积分状态
     * @param id
     * @return
     */
    public InviteNewRewardRecord updateRewardGame(long id,int status,String remarks){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("RewardGameStatus", status);
        update.set("RewardGameRemark", remarks);
        return mongoTemplate.findAndModify(new Query(criteria), update, InviteNewRewardRecord.class);
    }

    /**
     * 根据
     * @return
     */
    public long getRewardRecordCountByActivityId(long mallId,long activityId,int type,long userId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ActivityId").is(activityId).and("Type").is(type).and("UserId").is(userId)
                .and(DBConsts.IS_DEL).ne(true).orOperator(
                        Criteria.where("RewardBonusStatus").is(1),
                        Criteria.where("RewardCouponStatus").is(1),
                        Criteria.where("RewardGameStatus").is(1));
        return mongoTemplate.count(new Query(criteria), InviteNewRewardRecord.class);
    }

    /**
     * 保存数据
     * @param record
     * @return
     */
    public InviteNewRewardRecord insert(InviteNewRewardRecord record) {
        record.setUpdateTime(LocalDateTime.now());
        record.setCreateTime(LocalDateTime.now());
        return mongoTemplate.insert(record);
    }

    /**
     * 分页获取没发奖励的数据
     * @return
     */
    public List<InviteNewRewardRecord> getRewardRecords(long mallId, long activityId,int type){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ActivityId").is(activityId).and("Type").is(type);
        var query=new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, DBConsts.ID));
        return mongoTemplate.find(query, InviteNewRewardRecord.class);
    }

    /**
     * 变更状态
     * @param id
     * @return
     */
    public InviteNewRewardRecord updateRewardRecord(long id,boolean  isDel,String remarks){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("IsDel", isDel);
        update.set("Remarks", remarks);
        return mongoTemplate.findAndModify(new Query(criteria), update, InviteNewRewardRecord.class);
    }
}
