package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.SmsVCode;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/8 13:34
 */
@Component
public class SmsVCodeDao {

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    private final String ID = "_id";

    private final String MALL_ID = "MallID";

    private final String MOBILE = "Mobile";

    private final String SMS_TYPE = "SmsType";

    private final String CREATE_TIME = "CreateTime";

    private final String STATUS = "Status";

    private final String EXPIRED_TIME = "ExpiredTime";

    private final String CHECK_NUMBER = "CheckNumber";

    /**
     * 验证一分钟内是否重复发送
     */
    public boolean exists(long mallId, String mobile, int smsType) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(MOBILE).is(mobile).and(SMS_TYPE).is(smsType)
                .and(STATUS).is(StatusEnum.NORMAL.getCode())
                .and(CREATE_TIME).gte(LocalDateTime.now().minusSeconds(60));
        return mongoTemplate.exists(new Query(criteria), SmsVCode.class);
    }

    public long delete(long mallId, String mobile, int smsType) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(MOBILE).is(mobile).and(SMS_TYPE).is(smsType)
                .and(STATUS).is(StatusEnum.NORMAL.getCode());
        Update update = new Update();
        update.set(STATUS, StatusEnum.DELETED.getCode());
        return mongoTemplate.updateMulti(new Query(criteria), update, SmsVCode.class).getModifiedCount();
    }

    public long insert(SmsVCode smsVCode) {
        return mongoTemplate.insert(smsVCode).getId();
    }

    public SmsVCode findOne(long mallId, String mobile, int smsType) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(MOBILE).is(mobile).and(SMS_TYPE).is(smsType)
                .and(STATUS).is(StatusEnum.NORMAL.getCode())
                .and(EXPIRED_TIME).gte(LocalDateTime.now());
        return mongoTemplate.findOne(new Query(criteria), SmsVCode.class);
    }

    public boolean deleteOne(long id) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = new Update();
        update.set(STATUS, StatusEnum.DELETED.getCode());
        return mongoTemplate.updateFirst(new Query(criteria), update, SmsVCode.class).getModifiedCount() > 0;
    }

    public boolean incrCheckNum(long id) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = new Update();
        update.inc(CHECK_NUMBER, 1);
        return mongoTemplate.updateFirst(new Query(criteria), update, SmsVCode.class).getModifiedCount() > 0;
    }

    public SmsVCode getLastByMobile(String mobile) {
        Criteria criteria = Criteria.where(MOBILE).is(mobile);
        return mongoTemplate.findOne(new Query(criteria).with(Sort.by(Sort.Direction.DESC, "CreateTime")), SmsVCode.class);
    }
}
