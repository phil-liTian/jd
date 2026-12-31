package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.queue;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJSessionInfo;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class QueueActivitySessionInfoRepository extends BaseRepository<HJSessionInfo> {

    public HJSessionInfo changeQuota(long id, int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        
        // 当 count 为负数时，需要确保 RemainingQuota 大于等于 -count
        if (count < 0) {
            criteria.and("RemainingQuota").gte(-count);
        }
        
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("TotalQuota", count);
        update.inc("RemainingQuota", count);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query, update, options, HJSessionInfo.class);
    }

    /**
     * 更新 场次 剩余库存
     * @param id
     * @param count 负值 扣减数量
     * @return
     */
    public HJSessionInfo changeRemainingQuota(long id, int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("RemainingQuota").gte(-count);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("RemainingQuota", count);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,HJSessionInfo.class);
    }


}
