package com.jd.mallcoo.mp.pojo.entity.weixin;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 微信公众平台配置
 */
@Data
@Document(collection = "WeixinMpConfig")
public class WeixinMpConfig {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 公帐名称
     */
    @Field("Name")
    private String name;

    /**
     * 公帐类型（1：订阅号，2：服务号）
     */
    @Field("MpType")
    private Integer mpType;

    /**
     * 是否开通微信支付
     */
    @Field("IsPayAble")
    private Boolean isPayAble;

    /**
     * 是否开通模板消息（强推消息）
     */
    @Field("IsMessageAble")
    private Boolean isMessageAble;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 停车场ID
     */
    @Field("ParkID")
    private Long parkID;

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
     * 微信开发接口AppID
     */
    @Field("AppID")
    private String appID;

    /**
     * 微信开发接口AppSecret
     */
    @Field("AppSecret")
    private String appSecret;

    /**
     * 消息回调身份令牌-根据此参数区分微信公帐账号
     */
    @Field("Token")
    private String token;

    /**
     * 第三方平台Appid
     */
    @Field("IsAuthorized")
    private Integer isAuthorized;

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
     * 消息回调地址
     */
    @Field("Url")
    private String url;

    /**
     * 本地/非微信环境下测试时使用的用户OpenID
     */
    @Field("TestUserOpenID")
    private String testUserOpenID;

    /**
     * 账号所属类型（1：商场；2：商家；3：停车场）
     */
    @Field("BelongType")
    private Integer belongType;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 记录创建时间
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
     * 是否获取OpenID
     */
    @Field("IsFetchOpenID")
    private Boolean isFetchOpenID;

    /**
     * 是否自动注册
     */
    @Field("IsAutoRegisterInMp")
    private Boolean isAutoRegisterInMp;

    /**
     * 授权令牌最后一次修改时间
     */
    @Field("Authorizer_Access_TokenUpdateTime")
    private LocalDateTime authorizerAccessTokenUpdateTime;

    public WeixinMpConfig() {
        this.status = 1; // Status.Normal
        this.createTime = LocalDateTime.now();
        this.isAuthorized = 0;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getMpType() {
        return mpType;
    }

    public void setMpType(Integer mpType) {
        this.mpType = mpType;
    }

    public Boolean getIsPayAble() {
        return isPayAble;
    }

    public void setIsPayAble(Boolean isPayAble) {
        this.isPayAble = isPayAble;
    }

    public Boolean getIsMessageAble() {
        return isMessageAble;
    }

    public void setIsMessageAble(Boolean isMessageAble) {
        this.isMessageAble = isMessageAble;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public Long getParkID() {
        return parkID;
    }

    public void setParkID(Long parkID) {
        this.parkID = parkID;
    }

    public String getsAppID() {
        return sAppID;
    }

    public void setsAppID(String sAppID) {
        this.sAppID = sAppID;
    }

    public String getsAppSecret() {
        return sAppSecret;
    }

    public void setsAppSecret(String sAppSecret) {
        this.sAppSecret = sAppSecret;
    }

    public String getAppID() {
        return appID;
    }

    public void setAppID(String appID) {
        this.appID = appID;
    }

    public String getAppSecret() {
        return appSecret;
    }

    public void setAppSecret(String appSecret) {
        this.appSecret = appSecret;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }

    public Integer getIsAuthorized() {
        return isAuthorized;
    }

    public void setIsAuthorized(Integer isAuthorized) {
        this.isAuthorized = isAuthorized;
    }

    public String getAuthorizerAppid() {
        return authorizerAppid;
    }

    public void setAuthorizerAppid(String authorizerAppid) {
        this.authorizerAppid = authorizerAppid;
    }

    public String getAuthorizerAccessToken() {
        return authorizerAccessToken;
    }

    public void setAuthorizerAccessToken(String authorizerAccessToken) {
        this.authorizerAccessToken = authorizerAccessToken;
    }

    public String getAuthorizerRefreshToken() {
        return authorizerRefreshToken;
    }

    public void setAuthorizerRefreshToken(String authorizerRefreshToken) {
        this.authorizerRefreshToken = authorizerRefreshToken;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getTestUserOpenID() {
        return testUserOpenID;
    }

    public void setTestUserOpenID(String testUserOpenID) {
        this.testUserOpenID = testUserOpenID;
    }

    public Integer getBelongType() {
        return belongType;
    }

    public void setBelongType(Integer belongType) {
        this.belongType = belongType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getCreatorID() {
        return creatorID;
    }

    public void setCreatorID(Long creatorID) {
        this.creatorID = creatorID;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Long getUpdatorID() {
        return updatorID;
    }

    public void setUpdatorID(Long updatorID) {
        this.updatorID = updatorID;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public Boolean getIsFetchOpenID() {
        return isFetchOpenID;
    }

    public void setIsFetchOpenID(Boolean isFetchOpenID) {
        this.isFetchOpenID = isFetchOpenID;
    }

    public Boolean getIsAutoRegisterInMp() {
        return isAutoRegisterInMp;
    }

    public void setIsAutoRegisterInMp(Boolean isAutoRegisterInMp) {
        this.isAutoRegisterInMp = isAutoRegisterInMp;
    }

    public LocalDateTime getAuthorizerAccessTokenUpdateTime() {
        return authorizerAccessTokenUpdateTime;
    }

    public void setAuthorizerAccessTokenUpdateTime(LocalDateTime authorizerAccessTokenUpdateTime) {
        this.authorizerAccessTokenUpdateTime = authorizerAccessTokenUpdateTime;
    }
}
