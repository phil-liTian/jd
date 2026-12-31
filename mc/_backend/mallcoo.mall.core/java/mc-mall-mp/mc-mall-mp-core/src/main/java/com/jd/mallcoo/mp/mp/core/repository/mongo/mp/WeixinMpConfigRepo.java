package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinMpConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 微信MP配置 Repository
 * 对应 .NET: WeixinMpConfigRepo
 */
@Repository
public class WeixinMpConfigRepo extends SPMallBaseRepository<WeixinMpConfig, Long> {

    /**
     * 获取商场微信配置
     *
     * @param mallID 商场ID
     * @return 微信配置
     */
    public WeixinMpConfig getByMallID(Long mallID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("Status").ne(Status.Deleted.getCode()));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 返回授权状态：0未授权，1简单授权，2已授权给第三方平台
     * 简单授权是指填写了公众号的appID和appSecrect
     *
     * @param mallID 商场ID
     * @return 授权状态
     */
    public Integer getAuthorizerStatus(Long mallID) {
        int authorizerStatus = 0;

        WeixinMpConfig model = getByMallID(mallID);
        if (model == null) {
            authorizerStatus = 0;
        } else if (model.getAppID() != null && !model.getAppID().trim().isEmpty()
                && model.getAppSecret() != null && !model.getAppSecret().trim().isEmpty()) {
            // AppID和AppSecret都有值时是手动绑定
            authorizerStatus = 1;
        } else if (Integer.valueOf(1).equals(model.getIsAuthorized())) {
            authorizerStatus = 2;
        }

        return authorizerStatus;
    }

    public WeixinMpConfig getByMallID(Long mallID, Long shopID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));

        if (shopID != null && shopID>0) {
            query.addCriteria(Criteria.where("ShopID").is(shopID));
        }

        query.addCriteria(Criteria.where("Status").ne(Status.Deleted.getCode()));

        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 根据授权方AppID获取微信配置
     *
     * @param authorizerAppid 授权方AppID
     * @return 微信配置
     */
    public WeixinMpConfig getByAuthorizerAppid(String authorizerAppid) {
        Query query = new Query();
        query.addCriteria(Criteria.where("Authorizer_Appid").is(authorizerAppid));
        query.addCriteria(Criteria.where("IsAuthorized").is(1));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));

        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 返回授权状态：0未授权，1简单授权，2已授权给第三方平台
     * 简单授权是指填写了公众号的appID和appSecrect
     *
     * @param mallID 商场ID
     * @param shopID 商户ID（可选）
     * @return 授权状态
     */
    public int getAuthorizerStatus(Long mallID, Long shopID) {
        int authorizerStatus = 0;

        WeixinMpConfig model = getByMallID(mallID, shopID);
        if (model == null) {
            authorizerStatus = 0;
        } else if (model.getAppID() != null && !model.getAppID().trim().isEmpty()
                && model.getAppSecret() != null && !model.getAppSecret().trim().isEmpty()) {
            // AppID和AppSecret都有值时是手动绑定
            authorizerStatus = 1;
        } else if (Integer.valueOf(1).equals(model.getIsAuthorized())) {
            authorizerStatus = 2;
        }

        return authorizerStatus;
    }
}
