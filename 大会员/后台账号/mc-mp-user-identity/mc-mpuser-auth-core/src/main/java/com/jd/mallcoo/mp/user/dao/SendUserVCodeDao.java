package com.jd.mallcoo.mp.user.dao;

import com.jd.mallcoo.mp.user.pojo.SendUserVCode;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 后台用户发送短信仓储
 *
 * @author damon
 * @date 2020-08-13
 */
@Component
public class SendUserVCodeDao {
    private static final String MALL_ID = "MallID";
    private static final String MOBILE = "Mobile";
    private static final String V_CODE = "VCode";
    private static final String EXPIRED_TIME = "ExpiredTime";


    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 插入一条用户发送短信记录
     *
     * @param vCode 用户发送短信实体
     */
    public void saveSendUserVCode(SendUserVCode vCode) {
        mongoTemplate.insert(vCode);
    }

    /**
     * 通过商场id和手机号码查询列表
     *
     * @param mallId 商场id
     * @param mobile 手机号码
     * @return
     */
    public List<SendUserVCode> listUserVCodes(long mallId, String mobile) {
        Query query = new Query();
        if (mallId > 0) {
            query.addCriteria(Criteria.where(MALL_ID).is(mallId));
        }
        if (!mobile.isEmpty()) {
            query.addCriteria(Criteria.where(MOBILE).is(mobile));
        }

        List<SendUserVCode> userVCodes = mongoTemplate.find(query, SendUserVCode.class);

        return userVCodes;
    }

    /**
     * 通过商场id和手机号查询数量
     *
     * @param mallId 商场id
     * @param mobile 手机号码
     * @return
     */
    public long countUserVCodes(long mallId, String mobile) {
        Query query = new Query();
        if (mallId > 0) {
            query.addCriteria(Criteria.where(MALL_ID).is(mallId));
        }
        if (!mobile.isEmpty()) {
            query.addCriteria(Criteria.where(MOBILE).is(mobile));
        }

        long totalCount = mongoTemplate.count(query, SendUserVCode.class);

        return totalCount;
    }

    /**
     * 通过商场id和手机号查询
     *
     * @param mallId 商场id
     * @param mobile 手机号码
     * @return
     */
    public Boolean verifySmsCode(long mallId, String mobile, String vCode) {
        Query query = new Query();
        query.addCriteria(Criteria.where(MALL_ID).is(mallId));
        query.addCriteria(Criteria.where(MOBILE).is(mobile));
        query.addCriteria(Criteria.where(V_CODE).is(vCode));
        query.addCriteria(Criteria.where(EXPIRED_TIME).gte(LocalDateTime.now()));
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        return mongoTemplate.exists(query, SendUserVCode.class);
    }

    /**
     * 通过商场id和手机号查询是否发送过
     *
     * @param mallId 商场id
     * @param mobile 手机号码
     * @return
     */
    public Boolean checkSmsSend(long mallId, String mobile) {
        Query query = new Query();
        query.addCriteria(Criteria.where(MALL_ID).is(mallId));
        query.addCriteria(Criteria.where(MOBILE).is(mobile));
        query.addCriteria(Criteria.where(EXPIRED_TIME).gte(LocalDateTime.now().minusSeconds(60)));
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        return mongoTemplate.exists(query, SendUserVCode.class);
    }
}
