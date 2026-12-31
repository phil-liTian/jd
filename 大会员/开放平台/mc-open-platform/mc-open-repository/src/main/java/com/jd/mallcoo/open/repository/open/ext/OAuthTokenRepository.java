package com.jd.mallcoo.open.repository.open.ext;

import com.jd.mallcoo.open.model.mongo.open.ext.entity.OAuthToken;
import com.jd.mallcoo.open.repository.base.OpenExtBaseMongoRepository;
import java.time.LocalDateTime;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author zhangzhiheng19
 */
@Repository
public class OAuthTokenRepository extends OpenExtBaseMongoRepository<OAuthToken, String> {

    private static final String USER_ID = "UserID";
    private static final String USER_TOKEN = "UserToken";
    private static final String TYPE = "Type";
    private static final String PROJECT_ID = "ProjectID";
    private static final String DEV_ID = "DevID";
    private static final String CREATE_TIME = "CreateTime";
    private static final String END_TIME = "EndTime";

    /**
    * 设置过期
    *
    * @return
    */
    public void updateTicketExpired(Long userId, Long devId, Long projectId, Integer type) {

        Criteria criteria = Criteria.where(DEV_ID).is(devId)
        .and(USER_ID).is(userId)
        .and(TYPE).is(type)
        .and(PROJECT_ID).is(projectId);

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, CREATE_TIME));

        Update update = new Update();
        update.set(END_TIME, LocalDateTime.now().minusMinutes(5));
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 新增临时票据表
    *
    * @param oAuthToken
    * @return
    */
    public OAuthToken addOAuthToken(OAuthToken oAuthToken) {

        var now = LocalDateTime.now();
        oAuthToken.setCreateTime(now);
        return insertAndReturn(oAuthToken);
    }

    /**
    * 通过Ticket查询
    */
    public OAuthToken getByToken(String userToken) {

        Criteria criteria = Criteria.where(USER_TOKEN).is(userToken);
        Query query = new Query(criteria);
        return get(query);
    }

}
