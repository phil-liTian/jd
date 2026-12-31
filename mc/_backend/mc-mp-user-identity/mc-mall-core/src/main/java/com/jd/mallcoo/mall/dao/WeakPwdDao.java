package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.WeakPwd;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.List;

@Component
public class WeakPwdDao {


    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    public boolean exists(String password) {
        Criteria criteria = Criteria.where("Password").is(password)
                .and("Status").is(1);
        return mongoTemplate.exists(new Query(criteria), WeakPwd.class);
    }

    public void batchInsert(List<WeakPwd> entityList) {
        mongoTemplate.insertAll(entityList);
    }
}
