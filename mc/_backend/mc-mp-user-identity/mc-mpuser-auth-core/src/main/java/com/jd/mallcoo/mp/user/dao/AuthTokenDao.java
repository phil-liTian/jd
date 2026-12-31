package com.jd.mallcoo.mp.user.dao;

import com.jd.mallcoo.mp.user.common.TokenHelper;
import com.jd.mallcoo.mp.user.pojo.AuthToken;
import com.mongodb.ReadPreference;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 认证令牌
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 16:25
 */
@Component
public class AuthTokenDao {

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 获取或新增
     *
     * @param uid
     * @param siteId
     * @return
     */
    public AuthToken getOrUpdateByUidAndSiteId(long uid, int siteId) {
        try {
            Criteria criteria = Criteria.where("UID").is(uid).and("SiteID").is(siteId);
            Query query = new Query(criteria);
            AuthToken model = mongoTemplate.findOne(query, AuthToken.class);
            if (model == null) {
                model = new AuthToken();
                model.setSiteID(siteId);
                model.setUId(uid);
                model.setToken(TokenHelper.buildToken());
                mongoTemplate.insert(model);
            } else {
                //如果已经过期则修改Token 否则不管
                Update update = new Update();

                if (model.getUpdateTime().plusSeconds(model.getTimeout()).isBefore(LocalDateTime.now())) {
                    update.set("Token", TokenHelper.buildToken());
                    update.set("Timeout", model.GetDefaultTimeout());
                }
                update.set("UpdateTime", LocalDateTime.now());
                mongoTemplate.findAndModify(query, update, AuthToken.class);
            }
            return model;
        } catch (Exception ex) {
            throw ex;
        }
    }

    /**
     * 通过Token查询认证令牌
     *
     * @param token
     * @return
     */
    public AuthToken getAuthTokenByToken(String token) {
        try {
            Criteria criteria = Criteria.where("Token").is(token);
            Query query = new Query(criteria);
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(query, AuthToken.class);
        } catch (Exception ex) {
            throw ex;
        }
    }

    /**
     * 通过或用户ID查Token
     *
     */
    public AuthToken getTokenByUID(long uid) {
        try {
            Criteria criteria = Criteria.where("UID").is(uid);
            Query query = new Query(criteria);
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(query, AuthToken.class);
        } catch (Exception ex) {
            throw ex;
        }
    }

    /**
     * 获取或新增
     *
     * @param token
     * @param siteId
     * @return
     */
    public AuthToken getByToken(String token, int siteId) {
        try {
            Criteria criteria = Criteria.where("Token").is(token).and("SiteID").is(siteId);
            Query query = new Query(criteria);
            return mongoTemplate.findOne(query, AuthToken.class);
        } catch (Exception ex) {
            throw ex;
        }
    }

    /**
     * 删除Cookie
     *
     * @param uid
     * @param siteId
     */
    public void clearAuthToken(long uid, int siteId) {
        try {
            Criteria criteria = Criteria.where("UID").is(uid).and("SiteID").is(siteId);
            Query query = new Query(criteria);
            mongoTemplate.remove(query, AuthToken.class);
        } catch (Exception ex) {
            throw ex;
        }
    }

    /**
     * 删除Token  用户重新登录
     *
     * @param userIdList
     */
    public void clearAuthToken_ResetPwd(List<Long> userIdList) {
        try {
            Criteria criteria = Criteria.where("UID").in(userIdList);
            Query query = new Query(criteria);
            mongoTemplate.remove(query, AuthToken.class);
        } catch (Exception ex) {
            throw ex;
        }
    }
}
