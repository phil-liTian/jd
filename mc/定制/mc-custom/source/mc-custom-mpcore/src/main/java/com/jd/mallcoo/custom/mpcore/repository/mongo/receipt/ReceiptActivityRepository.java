package com.jd.mallcoo.custom.mpcore.repository.mongo.receipt;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ReceiptActivity;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;


@Repository
public class ReceiptActivityRepository extends BaseRepository<ReceiptActivity> {

    public ReceiptActivity getReceiptActivityByIdAndMallId(Long mallID, Long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallID);
        return queryOne(criteria);
    }

    /**
     * 原子性增加或减少活动剩余数量
     *
     * @param activityId 活动ID
     * @param increment  增量（正数为增加，负数为减少）
     * @return 更新是否成功
     */
    public boolean incrementRemainCount(Long activityId, int increment) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(activityId).and("remainCount").gte(-increment);
        Update update = new Update().inc("remainCount", increment);
        ReceiptActivity result = findOneAndUpdate(criteria, update, false);
        return result != null;
    }
}
