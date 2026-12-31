package com.jd.mallcoo.custom.core.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHOrderRewardSendTask;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class XHOrderRewardSendTaskRepository extends BaseIDRepository<XHOrderRewardSendTask> {


    /**
     * 处理待处理任务
     */
    public XHOrderRewardSendTask getByID(long id) {

        return mongoTemplate.findById(id,XHOrderRewardSendTask.class);
    }

    /**
     * 处理待处理任务
     */
    public XHOrderRewardSendTask dequeue(int excuteCountMax) {
        // 数据库判重
        Criteria criteria = Criteria.where("Count").lt(excuteCountMax);
        criteria = criteria.orOperator(
                Criteria.where("TaskStatus").is(1),
                Criteria.where("TaskStatus").is(4));

        Query query = new Query(criteria);

        var update = new Update();
        update.set("TaskStatus", 2);
        var model = mongoTemplate.findAndModify(query, update, XHOrderRewardSendTask.class);
        return model;
    }

    /**
     * 成功后，可以直接删除
     * @param id
     */
    public void successTask(long id)
    {
        Criteria criteria = Criteria.where("_id").is(id);
        Query query = new Query(criteria);

        mongoTemplate.remove(query, XHOrderRewardSendTask.class);
    }

    /**
     * 任务置为失败
     * @param id
     */
    public void failTask(long id,String message,int excuteCount, boolean isRemove)
    {
        if(excuteCount >= 2 && isRemove)
        {
            //某些情况下， 执行次数到了第三次之后，可以删除该条任务
            successTask(id);
        }
        else {
            Query query = new Query();
            query.addCriteria(Criteria.where("_id").is(id));
            Update update = new Update();
            update.inc("Count", 1).set("Desc", message);
            update.set("UpdateTime", LocalDateTime.now());
            update.set("TaskStatus", 4);
            mongoTemplate.findAndModify(query,update, XHOrderRewardSendTask.class);
        }
    }
}
