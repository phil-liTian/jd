package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.OpenShopUserInfo;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

/**
 * 以商家id开启的用户信息仓储
 *
 * @author damon
 * @date 2020-08-14
 */
@Component
public class OpenShopUserInfoDao {

    private static final String ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String OPEN_COUNT = "OpenCount";

    @Autowired
    private MongoTemplate mongoTemplate;


    /**
     * 查找一个开户信息，如不存在，则新建一个，如存在，则商户数自增一个
     *
     * @param shopId 商家id
     * @param mallId 商场id
     */
    public OpenShopUserInfo findAndInc(long shopId, long mallId ,int inc ) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        Update update = new Update();
        update.set(MALL_ID, mallId);
        update.inc(OPEN_COUNT, inc);
        var options = FindAndModifyOptions.options().upsert(true);
       return mongoTemplate.findAndModify(query, update, options, OpenShopUserInfo.class);
    }
}
