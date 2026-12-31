package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.open.model.mongo.open.constant.ModelConstant;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.time.Duration;
import java.util.List;
import java.util.ArrayList;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author zhangzhiheng19
 */
@Repository
public class ApiReactionRepository extends OpenBaseMongoRepository<ApiReaction, Long> {

    private static final int STATUS_WAITING = 0;
    private static final int STATUS_SUCCESS = 1;
    private static final int STATUS_PROCESSING = 5;

    public ApiReaction addApiReaction(ApiReaction apiReaction) {
        var now = LocalDateTime.now();
        apiReaction.setCreateTime(now);
        apiReaction.setUpdateTime(now);
        return insertAndReturn(apiReaction);
    }

    public ApiReaction getById(long id) {
        Criteria criteria = Criteria.where(ModelConstant.ID).is(id);
        Query query = new Query(criteria);
        return get(query);
    }

    public ApiReaction getByUniqueId(String uniqueId) {
        Criteria criteria = Criteria.where("UniqueId").is(uniqueId);
        Query query = new Query(criteria);
        return get(query);
    }

    /**
     * 原子领取一条到期待处理记录，防止多实例重复发送
     */
    public ApiReaction claimDue(LocalDateTime now) {
        Query query = new Query(Criteria.where(ModelConstant.STATUS).is(STATUS_WAITING)
                .and("NextRunTime").lte(now))
                .with(Sort.by(Sort.Order.desc("Priority"),
                        Sort.Order.asc("NextRunTime"),
                        Sort.Order.asc(ModelConstant.ID)))
                .limit(1);

        Update update = new Update();
        update.set(ModelConstant.STATUS, STATUS_PROCESSING);
        update.set("LastProcessTime", now);
        update.set(ModelConstant.UPDATE_TIME, now);

        return getMongoTemplate().findAndModify(
                query,
                update,
                FindAndModifyOptions.options().returnNew(true),
                ApiReaction.class);
    }

    /**
     * 批量领取到期待处理记录。Mongo findAndModify一次只能原子更新一条，
     * 因此循环领取，batchSize用于限制单次调度吞吐
     */
    public List<ApiReaction> claimDueList(LocalDateTime now, int batchSize) {
        List<ApiReaction> result = new ArrayList<>();
        for (int i = 0; i < batchSize; i++) {
            ApiReaction apiReaction = claimDue(now);
            if (apiReaction == null) {
                break;
            }
            result.add(apiReaction);
        }
        return result;
    }

    /**
     * Worker领取后超时未完成时，将记录重新放回待处理队列
     */
    public void resetStaleProcessing(Duration processingTimeout) {
        LocalDateTime now = LocalDateTime.now();
        Query query = new Query(Criteria.where(ModelConstant.STATUS).is(STATUS_PROCESSING)
                .and("LastProcessTime").lt(now.minus(processingTimeout)));

        Update update = new Update();
        update.set(ModelConstant.STATUS, STATUS_WAITING);
        update.set("NextRunTime", now);
        update.set(ModelConstant.UPDATE_TIME, now);

        getMongoTemplate().updateMulti(query, update, ApiReaction.class);
    }

    /**
     * 一次性补齐旧链路已进入待处理状态、但尚未写入Mongo队列调度字段的记录。
     * RequestJson非空用于排除回调创建后尚未提交业务数据的占位记录。
     */
    public void backfillLegacyWaitingRecords() {
        Query query = new Query(Criteria.where(ModelConstant.STATUS).is(STATUS_WAITING)
                .and("NextRunTime").is(null)
                .and("RequestJson").gt(""));

        Update update = new Update();
        update.set("NextRunTime", LocalDateTime.now());
        update.set("RetryCount", 0);
        update.unset("LastProcessTime");
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());

        getMongoTemplate().updateMulti(query, update, ApiReaction.class);
    }

    public void updateBizInfo(ApiReaction apiReaction) {
        Criteria criteria = Criteria.where(ModelConstant.ID).is(apiReaction.getId());
        Query query = new Query(criteria);
        Update update = new Update();
        update.set(ModelConstant.UPDATE_TIME, LocalDateTime.now());
        update.set("RequestJson", apiReaction.getRequestJson());
        update.set("BizCallbackUrl", apiReaction.getBizCallbackUrl());
        update.set("NextRunTime", apiReaction.getNextRunTime());
        update.set("RetryCount", apiReaction.getRetryCount());
        update.unset("LastProcessTime");
        getMongoTemplate().updateFirst(query, update, ApiReaction.class);
    }

    public void markSuccess(ApiReaction apiReaction) {
        LocalDateTime now = LocalDateTime.now();
        Query query = new Query(Criteria.where(ModelConstant.ID).is(apiReaction.getId())
                .and(ModelConstant.STATUS).is(STATUS_PROCESSING));

        Update update = new Update();
        update.set(ModelConstant.STATUS, STATUS_SUCCESS);
        update.set("LastProcessTime", now);
        update.set(ModelConstant.UPDATE_TIME, now);

        getMongoTemplate().updateFirst(query, update, ApiReaction.class);
    }

    public void markRetry(ApiReaction apiReaction, int failureStatus, LocalDateTime nextRunTime, int maxRetryCount) {
        LocalDateTime now = LocalDateTime.now();
        int currentRetryCount = apiReaction.getRetryCount();

        Query query = new Query(Criteria.where(ModelConstant.ID).is(apiReaction.getId())
                .and(ModelConstant.STATUS).is(STATUS_PROCESSING));

        Update update = new Update();
        update.set("LastProcessTime", now);
        update.set(ModelConstant.UPDATE_TIME, now);

        if (currentRetryCount < maxRetryCount) {
            update.set(ModelConstant.STATUS, STATUS_WAITING);
            update.set("RetryCount", currentRetryCount + 1);
            update.set("NextRunTime", nextRunTime);
        } else {
            update.set(ModelConstant.STATUS, failureStatus);
            update.set("RetryCount", currentRetryCount);
        }

        getMongoTemplate().updateFirst(query, update, ApiReaction.class);
    }

    public List<ApiReaction> findListByIds(List<Long> idList) {
        Query query = new Query(Criteria.where(ModelConstant.ID).in(idList));
        return getList(query);
    }

}
