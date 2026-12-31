package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.index.Todo;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 待办事项 Repository
 * 对应 .NET: TodoRepo
 */
@Repository
public class TodoRepo extends SPMallBaseRepository<Todo, Long> {

    private static final String ID = "_id";
    private static final String STATUS = "Status";
    private static final String CODE = "Code";
    private static final String NAME = "Name";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";
    private static final String DESC = "Desc";
    private static final String URL = "Url";

    /**
     * 获取待处理事项列表
     */
    public List<Todo> findList(int pageIndex, int pageSize) {
        Criteria criteria = Criteria.where(STATUS).is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc(ID)));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long count() {
        Criteria criteria = Criteria.where(STATUS).is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }



    /**
     * 修改
     */
    public boolean update(Todo entity) {
        Criteria criteria = Criteria.where(ID).is(entity.getId());
        Query query = Query.query(criteria);
        Update update = new Update()
                .set(NAME, entity.getName())
                .set(CODE, entity.getCode())
                .set(UPDATE_TIME, entity.getUpdateTime())
                .set(UPDATOR_ID, entity.getUpdatorId())
                .set(UPDATOR, entity.getUpdator())
                .set(DESC, entity.getDesc())
                .set(URL, entity.getUrl());
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    /**
     * 逻辑删除
     */
    public void deleteById(Long id, Long updaterId, String updater) {
        Criteria criteria = Criteria.where(ID).is(id);
        Query query = Query.query(criteria);
        Update update = new Update()
                .set(STATUS, Status.Deleted.getCode())
                .set(UPDATOR_ID, updaterId)
                .set(UPDATOR, updater)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 根据Code查询是否存在
     */
    public boolean existsByCode(String code) {
        Criteria criteria = Criteria.where(STATUS).is(Status.Normal.getCode());
        if (code != null && !code.isEmpty()) {
            criteria = criteria.and(CODE).is(code);
        }
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass()) > 0;
    }

    /**
     * 根据Name查询是否存在
     */
    public boolean existsByName(String name) {
        Criteria criteria = Criteria.where(STATUS).is(Status.Normal.getCode());
        if (name != null && !name.isEmpty()) {
            criteria = criteria.and(NAME).is(name);
        }
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass()) > 0;
    }
}