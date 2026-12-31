package com.jd.mallcoo.sms.center.task.core.repository.mongo;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;
import com.jd.mallcoo.sms.center.common.enums.BizStatusEnum;
import com.jd.mallcoo.sms.center.pojo.mysql.entity.User;

/**
 * @author mallcoo
 */
@Component
public class UserDao {

    @Autowired
    private MongoTemplate mongoTemplate;

    public User getByName(String name) {
        Criteria criteria = new Criteria()
                .and("name").is(name)
                .and("biz_status").is(BizStatusEnum.NORMAL.getCode());
        return mongoTemplate.findOne(new Query(criteria), User.class);
    }
}
