package com.jd.paas.custom.task.core.repository.mongo;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.experience.ExperienceActivity;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class ExperienceRepository extends GrandJoyBaseRepository<ExperienceActivity, Long> {

    /**
     * 批量停用到期的体验活动
     * @return 更新的记录数
     */
    public long disableExpiredActivities() {
        LocalDateTime now = LocalDateTime.now();

        // 查询条件：活动结束时间小于当前时间且活动状态不是停用
        Criteria criteria = Criteria.where("activityEndTime").lt(now)
                .and("activityStatus").ne(2)
                .and(DBConst.IS_DEL).is(false);

        // 更新操作：将活动状态设置为停用(2)
        Update update = new Update();
        update.set("activityStatus", 2);
        update.set(DBConst.UPDATE_TIME, now);
        update.set(DBConst.UPDATOR, "定时任务");

        var result = getMongoTemplate().updateMulti(
            new Query(criteria), update, ExperienceActivity.class);

        return result.getModifiedCount();
    }

}
