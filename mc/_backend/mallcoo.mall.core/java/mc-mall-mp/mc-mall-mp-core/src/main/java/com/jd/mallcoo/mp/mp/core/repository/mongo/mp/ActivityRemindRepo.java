package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.ActivityRemind;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionTaskStatus;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 消息提醒 Repository
 * 对应 .NET: ActivityRemindRepo
 */
@Repository
public class ActivityRemindRepo extends SPMallBaseRepository<ActivityRemind, Long> {

    /**
     * 修改报名提醒数据预计推送时间
     */
    public void modifySignRemind(Long mallId, Long activityID, LocalDateTime estimateTime) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("ActivityID").is(activityID)
                .and("IsTimely").is(false)
                .and("IsExcuteComplete").is(false)
                .and("Status").is(PromotionTaskStatus.Queue.getValue())
                .and("RemindType").is(1);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("EstimateTime", estimateTime);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }
}
