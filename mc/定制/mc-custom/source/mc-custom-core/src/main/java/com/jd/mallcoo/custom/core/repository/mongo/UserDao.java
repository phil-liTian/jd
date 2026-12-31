package com.jd.mallcoo.custom.core.repository.mongo;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;
import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.pojo.mongo.base.User;

/**
 * @author mallcoo
 */
@Component
public class UserDao {

    @Autowired
    private MongoTemplate mongoTemplate;

    public void save(User user) {
        mongoTemplate.insert(user);
    }

    public User getByName(String name) {
        Criteria criteria = new Criteria()
                .and("Name").is(name)
                .and("BizStatus").is(BizStatusEnum.NORMAL.getCode());
        return mongoTemplate.findOne(new Query(criteria), User.class);
    }
}
