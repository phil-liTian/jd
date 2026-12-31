package com.jd.mallcoo.mp.user.dao;

import com.jd.mallcoo.mp.user.pojo.DataPermission;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

/**
 * @Author: xyy
 * @Date: 2021/1/12 16:31
 */
@Component
public class DataPermissionDao {
    private static final String ID = "_id";
    private static final String REFID = "RefID";
    private static final String REFTYPE = "RefType";
    private static final String STATUS = "Status";

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 根据用户ID查询用户的数据权限
     * @param userId 用户ID
     * @return 用户的数据权限
     */
    public DataPermission getUserDataPermission(long userId) {
        Criteria criteria = Criteria.where(REFID).is(userId).and(REFTYPE).is(1).and(STATUS).ne(-1);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query,DataPermission.class);
    }

    /**
     * 给DataControlList加一个值
     */
    public void addDataControlList(long id, int systemId) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update().addToSet("DataControlList",systemId);
        mongoTemplate.updateFirst(query,update,DataPermission.class);
    }
}
