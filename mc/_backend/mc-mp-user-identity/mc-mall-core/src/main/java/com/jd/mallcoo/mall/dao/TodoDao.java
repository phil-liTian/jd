package com.jd.mallcoo.mall.dao;


import com.jd.mallcoo.mall.pojo.Todo;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.util.Date;
import java.util.List;

@Component
public class TodoDao {

    private static final String ID = "_id";
    private static final String CODE = "Code";
    private static final String NAME = "Name";
    private static final String DESC = "Desc";
    private static final String URL = "Url";
    private static final String STATUS = "Status";
    private static final String CREATER_ID = "CreaterID";
    private static final String CREATER = "Creater";
    private static final String CREATE_TIME = "CreateTime";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";
    private static final String UPDATE_TIME = "UpdateTime";

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    public Todo getById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.findOne(query, Todo.class);
    }

    public List<Todo> findListByStatus(Integer status) {
        Query query = new Query(Criteria.where(STATUS).is(status));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Todo.class);
    }

    public List<Todo> findListByCode(String code) {
        Query query = new Query(Criteria.where(CODE).is(code));
        return mongoTemplate.find(query, Todo.class);
    }

    public List<Todo> findListByIds(List<Long> ids) {
        Query query = new Query(Criteria.where(ID).in(ids));
        return mongoTemplate.find(query, Todo.class);
    }

    public List<Todo> findListByPage(Integer status, Integer pageIndex, Integer pageSize) {
        Criteria criteria = status != null ? Criteria.where(STATUS).is(status) : new Criteria();
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID))
             .limit(pageSize)
             .skip((long) (pageIndex - 1) * pageSize);
        return mongoTemplate.find(query, Todo.class);
    }

    public List<Todo> listAll() {
        Query query = new Query();
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Todo.class);
    }

    public long countByStatus(Integer status) {
        Query query = new Query(Criteria.where(STATUS).is(status));
        return mongoTemplate.count(query, Todo.class);
    }

    public boolean existsById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.exists(query, Todo.class);
    }

    public Todo insert(Todo todo) {
        return mongoTemplate.insert(todo);
    }

    public void insertBatch(List<Todo> todos) {
        mongoTemplate.insertAll(todos);
    }

    public void update(Todo todo, String updater, Long updaterId) {
        Query query = new Query(Criteria.where(ID).is(todo.getId()));
        Update update = new Update()
            .set(CODE, todo.getCode())
            .set(NAME, todo.getName())
            .set(DESC, todo.getDesc())
            .set(URL, todo.getUrl())
            .set(STATUS, todo.getStatus())
            .set(UPDATOR, updater)
            .set(UPDATOR_ID, updaterId)
            .set(UPDATE_TIME, new Date());
        mongoTemplate.updateFirst(query, update, Todo.class);
    }

    public void deleteById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        mongoTemplate.remove(query, Todo.class);
    }

    public void deleteByStatus(Integer status) {
        Query query = new Query(Criteria.where(STATUS).is(status));
        mongoTemplate.remove(query, Todo.class);
    }
}
