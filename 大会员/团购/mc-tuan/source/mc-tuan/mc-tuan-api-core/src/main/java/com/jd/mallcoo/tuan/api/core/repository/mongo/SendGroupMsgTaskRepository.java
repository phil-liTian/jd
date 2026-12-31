package com.jd.mallcoo.tuan.api.core.repository.mongo;


import com.jd.mallcoo.tuan.api.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.pojo.mongo.SendGroupMsgTask;
import org.springframework.data.mongodb.core.FindAndReplaceOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class SendGroupMsgTaskRepository extends TuanBaseRepository<SendGroupMsgTask, String> {

    public void cancelledSendTask(long tid, long uid) {
        Query query = new Query(Criteria.where("TuanId").is(tid)
                .and("UserId").is(uid)
                .and("State").is(TaskState.Watting));
        Update update = new Update().set("Enabled", false);
        updateMany(query, update);
    }

    public void insertMsgTask(SendGroupMsgTask task) {
        Query query = new Query(Criteria.where(ID).is(task.getId())
                .and("State").is(TaskState.Watting.getCode()));
        FindAndReplaceOptions options = new FindAndReplaceOptions().upsert();
        getMongoTemplate().findAndReplace(query, task, options);
    }
}
