package com.jd.mallcoo.custom.core.repository.mongo.hj.queue;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJQueueConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJSessionInfo;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class QueueActivitySessionInfoRepository extends BaseRepository<HJSessionInfo> {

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
