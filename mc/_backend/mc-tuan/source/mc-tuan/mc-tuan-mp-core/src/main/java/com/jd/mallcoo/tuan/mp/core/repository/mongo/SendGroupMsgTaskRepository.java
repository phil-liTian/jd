package com.jd.mallcoo.tuan.mp.core.repository.mongo;


import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.SendGroupMsgTask;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class SendGroupMsgTaskRepository extends TuanBaseRepository<SendGroupMsgTask, String> {

    public void unabledByTuanId(List<Long> tuanIds) {
        Criteria criteria = Criteria.where("TuanId").in(tuanIds).and("NextExeTime").gt(LocalDateTime.now());
        Query query = new Query(criteria);
        Update update = new Update().set("Enabled", false);
        updateMany(query, update);
    }
}
