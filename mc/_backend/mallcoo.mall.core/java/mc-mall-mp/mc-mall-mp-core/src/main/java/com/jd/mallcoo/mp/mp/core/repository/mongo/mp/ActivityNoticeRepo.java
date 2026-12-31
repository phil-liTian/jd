package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.ActivityNotice;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 消息通知时间修改 Repository
 * 对应 .NET: ActivityNoticeRepo
 */
@Repository
public class ActivityNoticeRepo extends SPMallBaseRepository<ActivityNotice, Long> {

    /**
     * 查询商场当天推送时间是否已经修改
     */
    public ActivityNotice getNotice(Long mallID, Long executeTimeDay) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("ExecuteTimeDay").is(executeTimeDay);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("Desc", "");
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 修改数据
     */
    public void modifyNotice(ActivityNotice activityNotice) {
        if (activityNotice.getId() != null && activityNotice.getId() > 0) {
            Criteria criteria = Criteria.where("ID").is(activityNotice.getId());
            Query query = Query.query(criteria);
            Update update = new Update();
            update.set("SendTimeType", activityNotice.getSendTimeType());
            update.set("PreDays", activityNotice.getPreDays());
            update.set("PreTime", activityNotice.getPreTime());
            update.set("PreHours", activityNotice.getPreHours());
            getMongoTemplate().findAndModify(query, update, getEntityClass());
        } else {
            insert(activityNotice);
        }
    }
}
