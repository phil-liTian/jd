package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;


import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJQueueConfig;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class QueueConfigRepository extends BaseRepository<HJQueueConfig> {

    public HJQueueConfig changeQueueCount(long id, int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("MaxQueue").gte(count).and("QueueCount").gte(-count);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("QueueCount", count);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,HJQueueConfig.class);
    }

    public HJQueueConfig changeEntryCount(long id, int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("EntryCount", count);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,HJQueueConfig.class);
    }

    public HJQueueConfig changeMaxCount(long id, int count, OperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("MaxQueue").gte(-count);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("MaxQueue", count);
        update.push("Logs", log);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,HJQueueConfig.class);
    }
}
