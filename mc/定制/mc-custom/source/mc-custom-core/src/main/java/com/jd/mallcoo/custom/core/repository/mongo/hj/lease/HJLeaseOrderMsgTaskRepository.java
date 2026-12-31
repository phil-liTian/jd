package com.jd.mallcoo.custom.core.repository.mongo.hj.lease;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrderMsgTask;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class HJLeaseOrderMsgTaskRepository extends BaseIDRepository<HJLeaseOrderMsgTask> {

    public void addTaskCount(long id, LocalDateTime taskTime){

        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        if(taskTime != null){
            update.set("TaskTime", taskTime);
        }
        update.inc("Count", 1);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        mongoTemplate.findAndModify(query,update,options, HJLeaseOrderMsgTask.class);

    }
}
