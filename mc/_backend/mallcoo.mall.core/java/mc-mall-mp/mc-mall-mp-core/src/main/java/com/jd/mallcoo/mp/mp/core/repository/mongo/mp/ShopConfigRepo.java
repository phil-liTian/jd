package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.ShopConfig;
import org.bson.Document;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class ShopConfigRepo extends SPMallBaseRepository<ShopConfig, Long> {

    // ==================== MongoDB 字段常量 ====================
    private static final String ID = "_id";
    private static final String SHOP_ID = "ShopID";
    private static final String MALL_ID = "MallID";
    private static final String PASSWORD_FOR_VERIFY = "PasswordForVerify";
    private static final String IS_COMMENT = "IsComment";
    private static final String STATUS = "Status";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String WEIXIN_RELAY = "WeixinRelay";

    public ShopConfig findByShopId(Long shopId) {
        Query query = new Query(Criteria.where(SHOP_ID).is(shopId));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public ShopConfig findByShopIdAndStatusNot(Long shopId, Status status) {
        Query query = new Query(
                Criteria.where(SHOP_ID).is(shopId)
                        .and(STATUS).ne(status.getCode())
        );
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public ShopConfig findByMallIdAndPasswordForVerifyAndShopIdNotAndStatusNot(
            Long mallId, String passwordForVerify, Long excludeShopId, Status status) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallId)
                        .and(PASSWORD_FOR_VERIFY).is(passwordForVerify)
                        .and(SHOP_ID).ne(excludeShopId)
                        .and(STATUS).ne(status.getCode())
        );
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public ShopConfig findByMallIdAndShopIdAndStatusNot(Long mallId, Long shopId, Status status) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallId)
                        .and(SHOP_ID).is(shopId)
                        .and(STATUS).ne(status.getCode())
        );
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public void updateWithAudit(Long shopConfigId, ShopConfig shopConfig, Document oldConfig) {
        Query query = new Query(Criteria.where(ID).is(shopConfigId));
        Update update = new Update()
                .set(PASSWORD_FOR_VERIFY, shopConfig.getPasswordForVerify())
                .set(IS_COMMENT, shopConfig.getIsComment())
                .set(MALL_ID, shopConfig.getMallID())
                .set(STATUS, shopConfig.getStatus())
                .set(UPDATOR_ID, shopConfig.getUpdatorID())
                .set(UPDATOR, shopConfig.getUpdator())
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, ShopConfig.class);
    }

    public void updateShopConfig(Long shopConfigID, Long shopID, ShopConfig shopConfig) {
        Query query = new Query(Criteria.where(SHOP_ID).is(shopID));

        Update update = new Update()
                .set(PASSWORD_FOR_VERIFY, shopConfig.getPasswordForVerify())
                .set(IS_COMMENT, shopConfig.getIsComment())
                .set(MALL_ID, shopConfig.getMallID())
                .set(UPDATOR_ID, shopConfig.getUpdatorID())
                .set(UPDATOR, shopConfig.getUpdator())
                .set(UPDATE_TIME, LocalDateTime.now());

        getMongoTemplate().updateFirst(query, update, ShopConfig.class);
    }

    public void updateShopShareConfig(Long shopConfigID, Object weixinRelay,
                                        Long updatorID, String updator) {
        Query query = new Query(Criteria.where(ID).is(shopConfigID));

        Update update = new Update()
                .set(WEIXIN_RELAY, weixinRelay)
                .set(UPDATOR_ID, updatorID)
                .set(UPDATOR, updator)
                .set(UPDATE_TIME, LocalDateTime.now());

        getMongoTemplate().updateFirst(query, update, ShopConfig.class);
    }

    public ShopConfig findByMallIdAndShopId(Long mallId, Long shopId) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallId))
                        .addCriteria(Criteria.where(SHOP_ID).is(shopId));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public void update(ShopConfig shopConfig) {
        Query query = new Query(Criteria.where(ID).is(shopConfig.getId()));
        getMongoTemplate().findAndReplace(query,shopConfig);
    }

    public List<ShopConfig> findByPage(int pageIndex, int pageSize) {
        Query query = new Query();
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 更新商户配置状态
     */
    public void updateStatus(Long shopId, Integer status, Long updatorId, String updator) {
        Query query = new Query(Criteria.where(SHOP_ID).is(shopId));
        Update update = new Update()
                .set(STATUS, status)
                .set(UPDATOR_ID, updatorId)
                .set(UPDATOR, updator)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, ShopConfig.class);
    }
}
