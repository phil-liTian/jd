package com.jd.mallcoo.custom.core.repository.mongo.renheng;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.renheng.UserCommunity;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 */
@Repository
public class UserCommunityRepository  extends BaseRepository<UserCommunity> {

    /**
     * 查询是都
     * @return
     */
    public UserCommunity getUserCommunity(long mallId,long userId) {
        Criteria where = Criteria.where("MallID").is(mallId).and("UserId").is(userId);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where), UserCommunity.class);
        } catch (Exception ex) {
            throw new BizException(0, "获取用户异常");
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }
}
