package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ShopInfoDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class CommunityCircleDto {

    @JsonIgnore
    private  Long circleId;

    public Long getCircleId() {
        return circleId;
    }

    public void setCircleId(Long circleId) {
        this.circleId = circleId;
    }

    @JsonProperty("Id")
    @ApiModelProperty(name = "Id", value = "主键ID")
    private long id;
    /**
     * 名称
     */
    @JsonProperty(value = "Name")
    @ApiModelProperty(name = "Name", value = "塘")
    private String name;
    /**
     * 用户Id
     */
    @JsonProperty(value = "UserId")
    @ApiModelProperty(name = "UserId", value = "用户Id")
    private long userId;
    /**
     * 塘主昵称
     */
    @JsonProperty(value = "NickName")
    @ApiModelProperty(name = "NickName", value = "塘主昵称")
    private String nickName;

    /**
     * 塘主头像
     */
    @JsonProperty(value = "Avatar")
    @ApiModelProperty(name = "Avatar", value = "塘主头像")
    private String avatar;

    /**
     * 背景图
     */
    @JsonProperty(value = "Background")
    @ApiModelProperty(name = "Background", value = "塘背景图")
    private String background;
    /**
     * 简介
     */
    @JsonProperty(value = "BriefIntro")
    @ApiModelProperty(name = "BriefIntro", value = "塘简介")
    private String briefIntro;
    //region 判断
    /**
     * 是否是塘主
     */
    @JsonProperty(value = "circleMain")
    @ApiModelProperty(name = "circleMain", value = "是否是塘主")
    private boolean circleMain;

    /**
     * 是否订阅
     */
    @JsonProperty(value = "HasJoin")
    @ApiModelProperty(name = "HasJoin", value = "是否订阅")
    private boolean hasJoin;
    /**
     *
     塘订阅量
     */
    @JsonProperty(value = "SubscriptionCount")
    @ApiModelProperty(name = "SubscriptionCount", value = "塘订阅量")
    private long subscriptionCount;
    /**
     * 评论数
     * 塘关联的帖子的评论数
     */
    @JsonProperty(value = "CommentCount")
    @ApiModelProperty(name = "CommentCount", value = "评论数(塘关联的帖子的评论数)")
    private long commentCount;
    /**
     * 点赞数
     * 塘关联的帖子的点赞量
     */
    @JsonProperty(value = "LikeCount")
    @ApiModelProperty(name = "LikeCount", value = "评论数(塘关联的帖子的评论数)")
    private long likeCount;
    /**
     * 用户简介/介绍
     */
    @JsonProperty(value = "UserBriefIntro")
    @ApiModelProperty(name = "UserBriefIntro",value = "用户简介/介绍")
    private String userBriefIntro;

    /**
     * 审核状态
     * -1:审核不通过
     * 0:待审核
     * 1:审核通过
     */
    @JsonProperty(value = "AuditStatus")
    @ApiModelProperty(name = "AuditStatus",value = "-1:审核不通过;0:待审核;1:审核通过")
    private Integer auditStatus;
    public Integer getAuditStatus() {
        if(auditStatus==null){
            return 1;
        }
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public CommunityTagInfoDto getTagInfo() {
        return tagInfo;
    }

    public String getUserBriefIntro() {
        return userBriefIntro;
    }

    public void setUserBriefIntro(String userBriefIntro) {
        this.userBriefIntro = userBriefIntro;
    }


    public long getSubscriptionCount() {
        return subscriptionCount;
    }

    public void setSubscriptionCount(long subscriptionCount) {
        this.subscriptionCount = subscriptionCount;
    }

    public long getCommentCount() {
        return commentCount;
    }

    public void setCommentCount(long commentCount) {
        this.commentCount = commentCount;
    }

    public long getLikeCount() {
        return likeCount;
    }

    public void setLikeCount(long likeCount) {
        this.likeCount = likeCount;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public boolean isCircleMain() {
        return circleMain;
    }

    public void setCircleMain(boolean circleMain) {
        this.circleMain = circleMain;
    }

    public boolean isHasJoin() {
        return hasJoin;
    }

    public void setHasJoin(boolean hasJoin) {
        this.hasJoin = hasJoin;
    }

    //endregion

    public String getBriefIntro() {
        return briefIntro;
    }

    public void setBriefIntro(String briefIntro) {
        this.briefIntro = briefIntro;
    }

    public long getId() {
        if( circleId!=null&&circleId>0){
          return  circleId.longValue();
        }
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }

    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type", value = "类型（1：个人塘；2：商家塘；3：商家分塘）")
    private Integer type;

    /**
     * 标签信息
     */
    @JsonIgnore
    private CommunityTagInfoDto tagInfo;
    /**
     * 标签ID
     */
    @JsonProperty(value = "TagId")
    @ApiModelProperty(name = "TagId", value = "商户Id")
    private Long tagId;

    /**
     * 标签名称
     */
    @JsonProperty(value = "TagName")
    @ApiModelProperty(name = "TagName", value = "标签名称")
    private String tagName;
    /**
     * 是否展示商家信息
     */
    @JsonProperty(value = "HasShowShopInfo")
    @ApiModelProperty(name = "HasShowShopInfo", value = "是否展示商家信息")
    private boolean hasShowShopInfo;

    public boolean isHasShowShopInfo() {
        return hasShowShopInfo;
    }

    public void setHasShowShopInfo(boolean hasShowShopInfo) {
        this.hasShowShopInfo = hasShowShopInfo;
    }

    public void setTagInfo(CommunityTagInfoDto tagInfo) {
        this.tagInfo = tagInfo;
    }

    public Long getTagId() {
        if(tagInfo!=null){
            return tagInfo.getId();
        }else{
            return null;
        }
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    public String getTagName() {
        if(tagInfo!=null){
            return tagInfo.getName();
        }else{
            return "";
        }
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    /**
     * 商户信息
     */
    @JsonIgnore
    private ShopInfoDto shopInfo;
    /**
     * 商户Id
     */
    @JsonProperty(value = "ShopId")
    @ApiModelProperty(name = "ShopId", value = "商户Id")
    private Long shopId;

    /**
     * 商户名称
     */
    @JsonProperty(value = "ShopName")
    @ApiModelProperty(name = "ShopName", value = "商户名称")
    private String shopName;

    public ShopInfoDto getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfoDto shopInfo) {
        this.shopInfo = shopInfo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getShopId() {
        if (this.shopInfo != null) {
            return this.shopInfo.getId();
        }
        return null;
    }

    public String getShopName() {
        if (this.shopInfo != null) {
            return this.shopInfo.getName();
        }
        return null;
    }
}
