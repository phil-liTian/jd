package com.jd.mallcoo.mp.user.pmsn.innerauth.dao;

import com.jd.mallcoo.InnerAuth.ThirdUser;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

@Component
public class ThirdUserDao {

    @Autowired
    @Qualifier("innerAuthMongoTemplate")
    private MongoTemplate mongoTemplate;

    private static final String CMSUserID = "CMSUserID";
    private static final String Status = "Status";

    /**
     * 删除认证用户信息
     *
     * @param cmsUserId 后台用户ID
     */
    public boolean deleteUser(Long cmsUserId) {

        Criteria criteria = Criteria.where(CMSUserID).is(cmsUserId);
        Update update = new Update().set(Status, -1);
        var updateResult = this.mongoTemplate.updateFirst(new Query(criteria), update, ThirdUser.class);
        return updateResult.wasAcknowledged();
    }
}
