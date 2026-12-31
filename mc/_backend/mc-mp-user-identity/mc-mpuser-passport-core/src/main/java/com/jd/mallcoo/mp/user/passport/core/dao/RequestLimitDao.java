package com.jd.mallcoo.mp.user.passport.core.dao;

import com.jd.mallcoo.mp.user.pojo.RequestLimit;
import org.apache.commons.lang3.StringUtils;
import org.apache.poi.ss.usermodel.DateUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.mongodb.core.query.UpdateDefinition;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/8 9:57
 */
@Component
public class RequestLimitDao {

    @Autowired
    private MongoTemplate mongoTemplate;

    private final String MODULE = "Module";
    private final String USERNAME = "Username";
    private final String MOBILE = "Mobile";
    private final String NUM = "Num";

    public boolean remove(int module, String username, String mobile) {
        Criteria criteria = getCriteria(module, username, mobile);
        return mongoTemplate.remove(new Query(criteria), RequestLimit.class).getDeletedCount() > 0;
    }

    public void addOrUpdate(int module, String username, String mobile, long limitMin) {

        Criteria criteria = getCriteria(module, username, mobile);
        Update update = new Update();
        update.inc(NUM, 1);
        RequestLimit requestLimit = mongoTemplate.findAndModify(new Query(criteria), update, RequestLimit.class);
        if (requestLimit == null) {
            RequestLimit limit = new RequestLimit();
            limit.setNum(1);
            limit.setMobile(mobile);
            limit.setModule(module);
            limit.setUsername(username);
            limit.setCreateTime(LocalDateTime.now());
            limit.setExpireTime(LocalDateTime.now().plusMinutes(limitMin));
            mongoTemplate.insert(limit);
        }
    }

    private Criteria getCriteria(int module, String username, String mobile) {
        Criteria criteria = Criteria.where(MODULE).is(module);
        criteria = criteria.and("ExpireTime").gte(LocalDateTime.now());
        if (!StringUtils.isEmpty(username)) {
            criteria = criteria.and(USERNAME).is(username);
        }
        if (!StringUtils.isEmpty(mobile)) {
            criteria = criteria.and(MOBILE).is(mobile);
        }
        return criteria;
    }

    public int query(int module, String username, String mobile) {

        Criteria criteria = getCriteria(module, username, mobile);
        RequestLimit limit = mongoTemplate.findOne(new Query(criteria), RequestLimit.class);
        if (limit == null) {
            return 0;
        }
        return limit.getNum();
    }
}
