package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.OpenUser;
import lombok.NonNull;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.security.cert.Certificate;
import java.util.List;

/**
 * 首次开启信息仓储
 *
 * @author damon
 * @date 2020-08-14
 */
@Component
public class OpenUserDao {

    private static final String ID = "id";
    private static final String MALL_ID = "MallID";
    private static final String GUID = "GUID";

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 新增开启信息
     *
     * @param openUser 要插入的开启信息实体
     */
    public void insertOpenUser(@NonNull OpenUser openUser) {
        this.mongoTemplate.insert(openUser);
    }

    /**
     * 批量新增开启信息
     *
     * @param openUsers 要插入的开启信息实体集合
     */
    public void insertOpenUsers(@NonNull List<OpenUser> openUsers) {
        var result = this.mongoTemplate.insert(openUsers, OpenUser.class);
    }

    /**
     * 删除开启信息
     *
     * @param userId 用户id
     */
    public void deleteOpenUser(long userId) {
        Query query = new Query(Criteria.where(ID).is(userId));
        mongoTemplate.findAndRemove(query, OpenUser.class);
    }

    /**
     * 通过用户id查询开启信息
     *
     * @param userId 用户id
     * @return
     */
    public OpenUser getOpenUser(long userId) {
        Query query = new Query(Criteria.where(ID).is(userId));
        OpenUser openUser = mongoTemplate.findOne(query, OpenUser.class);

        return openUser;
    }

    /**
     * 查询开启信息集合
     *
     * @param mallId 商场id
     * @param userId 用户id
     * @param guid   批次id
     * @return
     */
    public List<OpenUser> listOpenUsers(Long mallId, Long userId, String guid) {
        Criteria criteria = new Criteria();
        if (mallId != null && mallId > 0) {
            criteria.and(MALL_ID).is(mallId);
        }
        if (userId != null && userId > 0) {
            criteria.and(ID).is(userId);
        }
        if (!StringUtils.isEmpty(guid)) {
            criteria.and(GUID).is(guid);
        }
        Query query = new Query(criteria);

        List<OpenUser> openUsers = mongoTemplate.find(query, OpenUser.class);

        return openUsers;
    }

    /**
     * 查询开启信息集合
     *
     * @param mallId  商场id
     * @param userIds 用户id集合
     * @return
     */
    public List<OpenUser> listOpenUsers(long mallId, List<Long> userIds) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        if (userIds != null) {
            query.addCriteria(Criteria.where(ID).in(userIds));
        }

        List<OpenUser> openUsers = mongoTemplate.find(query, OpenUser.class);

        return openUsers;
    }
}
