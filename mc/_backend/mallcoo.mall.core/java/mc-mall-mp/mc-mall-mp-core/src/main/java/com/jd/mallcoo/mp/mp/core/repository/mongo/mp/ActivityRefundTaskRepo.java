package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.ActivityRefundTask;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 活动退款任务 Repository
 * 对应 .NET: ActivityRefundTaskRepo
 */
@Repository
public class ActivityRefundTaskRepo extends SPMallBaseRepository<ActivityRefundTask, Long> {

    /**
     * 查询任务
     */
    public ActivityRefundTask getTaskData(Long orderID, Long activityID, Long sessionID, Long signID, Long userID, String refundTaskNo) {
        Criteria criteria = Criteria.where("UserID").is(userID)
                .and("RefundTaskNo").is(refundTaskNo)
                .and("SessionID").is(sessionID)
                .and("SignID").is(signID)
                .and("OrderID").is(orderID)
                .and("PromotionID").is(activityID);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("ID")));
        return getMongoTemplate().findOne(query, getEntityClass());
    }
}
