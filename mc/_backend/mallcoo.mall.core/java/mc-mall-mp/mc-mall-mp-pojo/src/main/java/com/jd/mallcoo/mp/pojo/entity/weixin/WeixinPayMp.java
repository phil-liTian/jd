package com.jd.mallcoo.mp.pojo.entity.weixin;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用于支付的微信公众号
 */
@Data
@Document(collection = "WeixinPayMp")
public class WeixinPayMp {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 微信开放平台AppID
     */
    @Field("sAppID")
    private String sAppID;

    /**
     * 微信开放平台AppSecret
     */
    @Field("sAppSecret")
    private String sAppSecret;

    /**
     * 是否已经第三方授权
     */
    @Field("IsAuthorized")
    private Integer isAuthorized;

    /**
     * 微信支付AppID
     */
    @Field("AppID")
    private String appID;

    /**
     * 微信支付AppSecret
     */
    @Field("AppSecret")
    private String appSecret;

    /**
     * 授权方appid
     */
    @Field("Authorizer_Appid")
    private String authorizerAppid;

    /**
     * 授权方令牌
     */
    @Field("Authorizer_Access_Token")
    private String authorizerAccessToken;

    /**
     * 刷新令牌（在授权的公众号具备API权限时，才有此返回值），刷新令牌主要用于公众号第三方平台获取和刷新已授权用户的access_token
     */
    @Field("Authorizer_Refresh_Token")
    private String authorizerRefreshToken;

    /**
     * Access_Token最后一次修改时间
     */
    @Field("Authorizer_Access_TokenUpdateTime")
    private LocalDateTime authorizerAccessTokenUpdateTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;
}
