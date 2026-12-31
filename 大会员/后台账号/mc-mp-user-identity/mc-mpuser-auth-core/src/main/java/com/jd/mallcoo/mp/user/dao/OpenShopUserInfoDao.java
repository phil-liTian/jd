package com.jd.mallcoo.mp.user.dao;

import com.jd.mallcoo.mp.user.pojo.OpenShopUserInfo;
import org.springframework.beans.factory.annotation.Autowired;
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

    private static final String ID = "id";
    private static final String MALL_ID = "MallID";
    private static final String OPEN_COUNT = "OpenCount";

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 更新
     *
     * @param shopId    商家id
     * @param mallId    商场id
     * @param openCount 开户次数
     */
    public void updateOpenUserShopInfo(long shopId, long mallId, int openCount) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        Update update = new Update();
        update.set(MALL_ID, mallId);
        update.set(OPEN_COUNT, openCount);

        mongoTemplate.findAndModify(query, update, OpenShopUserInfo.class);
    }

    /**
     * 判断商家id是否存在
     *
     * @param shopId 商家id
     * @return
     */
    public boolean isExist(long shopId) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        boolean exist = mongoTemplate.exists(query, OpenShopUserInfo.class);

        return exist;
    }

    /**
     * 以自增形式更新开户次数
     *
     * @param shopId 商家id
     * @param inc    开户次数自增大小
     */
    public void incrementOpenCount(long shopId, int inc) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        Update update = new Update();
        update.inc(OPEN_COUNT, inc);

        mongoTemplate.findAndModify(query, update, OpenShopUserInfo.class);
    }

    /**
     * 以自增形式更新开户次数，每次自增长度为1
     *
     * @param shopId 商家id
     */
    public void incrementOpenCount(long shopId) {
        incrementOpenCount(shopId, 1);
    }
}
