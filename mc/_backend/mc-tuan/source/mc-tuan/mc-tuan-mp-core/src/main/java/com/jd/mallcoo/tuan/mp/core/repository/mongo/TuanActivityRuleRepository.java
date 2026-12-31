package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanActivityRule;
import com.mongodb.client.result.UpdateResult;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class TuanActivityRuleRepository extends TuanBaseRepository<TuanActivityRule, Long> {

    public boolean deleteManyRule(long activityId, long mallId, String updator, long userId) {
        Criteria criteria = Criteria.where(MallId).is(mallId)
                .and("ActivityId").is(activityId)
                .and(Status).is(BizStatusEnum.NORMAL.getCode());
        Update update = new Update()
                .set(Status, BizStatusEnum.DELETED.getCode())
                .set("DeleteUserID", userId)
                .set("Deleter", updator)
                .set("DeleteTime", LocalDateTime.now());
        Query query = new Query(criteria);
        UpdateResult updateResult = updateMany(query, update);
        return updateResult.getModifiedCount() > 0;
    }

    public List<TuanActivityRule> getListById(long mallID, long activityId, Integer type) {
        Criteria criteria = Criteria.where("MallId").is(mallID);
        criteria = criteria.and("Status").ne(BizStatusEnum.DELETED);

        if (activityId > 0) {
            criteria = criteria.and("ActivityId").is(activityId);
        }

        if (type != null) {
            criteria = criteria.and("ActivityType").is(type);
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID));

        return getList(query);
    }

    /**
     * 检查是否存在相同的活动规则
     *
     * @param mallID     商城ID
     * @param type       活动类型
     * @param tuanIdList 团购ID列表
     * @param activityId 活动ID，默认为0
     * @return 是否存在相同活动规则
     */
    public boolean isExistSameActivityRule(long mallID, Integer type, List<Long> tuanIdList, long activityId) {
        Criteria criteria = Criteria.where("MallId").is(mallID)
                .and("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("ActivityType").is(type);

        if (activityId > 0) {
            criteria = criteria.and("ActivityId").ne(activityId);
        }

        criteria = criteria.and("TuanId").in(tuanIdList);

        Query query = new Query(criteria);
        return !getList(query).isEmpty();
    }

    /**
     * 删除规则
     *
     * @param tuanId     团购ID
     * @param activityId 活动ID
     * @param mallId     商城ID
     * @param updator    更新人
     * @param userId     用户ID
     * @return 删除结果
     */
    public boolean deleteRule(long tuanId, long activityId, long mallId, String updator, long userId) {
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("ActivityId").is(activityId)
                .and("TuanId").is(tuanId)
                .and("Status").is(BizStatusEnum.NORMAL.getCode());

        Query query = new Query(criteria);

        Update update = new Update()
                .set("Status", BizStatusEnum.DELETED.getCode())
                .set("DeleteUserID", userId)
                .set("Deleter", updator)
                .set("DeleteTime", LocalDateTime.now());

        UpdateResult updateResult = updateMany(query, update);
        return updateResult.getModifiedCount() > 0;
    }
}
