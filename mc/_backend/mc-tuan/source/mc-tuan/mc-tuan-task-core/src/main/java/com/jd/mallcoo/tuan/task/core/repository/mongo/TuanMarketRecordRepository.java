package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.pojo.mongo.TuanMarketRecord;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class TuanMarketRecordRepository extends TuanBaseRepository<TuanMarketRecord, Long> {

    /**
     * 同步回滚营销活动中的团购购买数
     * @param userId 用户ID
     * @param tuanId 团ID
     * @param count 数量
     * @param activityId 活动ID
     */
    public void decreRecordTuanBuyCount(Long userId, Long tuanId, Integer count, Long activityId) {
        if (userId <= 0 || tuanId <= 0 || count <= 0 || activityId <= 0)
            return;

        Criteria criteria = Criteria.where("UserId").is(userId)
                .and("ActivityId").is(activityId)
                .and("TuanList").elemMatch(
                        Criteria.where("TuanId").is(tuanId)
                                .and("Count").gte(count)
                );

        Query query = new Query(criteria);

        Update update = new Update().inc("TuanList.$.Count", -count);

        updateOne(query, update);
    }
}
