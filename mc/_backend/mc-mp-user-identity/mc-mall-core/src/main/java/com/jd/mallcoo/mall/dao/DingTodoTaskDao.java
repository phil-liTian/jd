package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.DingTodoTask;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.util.List;

@Component
public class DingTodoTaskDao {


    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    /**
     *
     * @param entity
     */
    public void insertBatch(List<DingTodoTask> entity) {
        mongoTemplate.insertAll(entity);
    }

    public List<DingTodoTask> findListByIsDone(Boolean isDone) {
        Criteria criteria = Criteria.where("IsDone").is(isDone);
        return mongoTemplate.find(Query.query(criteria), DingTodoTask.class);
    }

    public void finishDone(Long id) {
        Criteria criteria = Criteria.where("_id").is(id);
        Update update = Update.update("IsDone", Boolean.TRUE).set("Status", -1);
        mongoTemplate.updateMulti(Query.query(criteria),update, DingTodoTask.class);
    }

    public void insert(DingTodoTask dingTodoTask) {
        mongoTemplate.insert(dingTodoTask);
    }
}