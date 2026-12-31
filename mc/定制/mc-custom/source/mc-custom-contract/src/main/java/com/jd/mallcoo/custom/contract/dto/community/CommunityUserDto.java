package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class CommunityUserDto {
    public CommunityUserDto(Long userId) {
        this.userId = userId;
    }

    public CommunityUserDto() {
    }
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    @ApiModelProperty(name = "Avatar",value = "头像")
    private String avatar;
    /**
     * 昵称
     */
    @JsonProperty(value = "NickName")
    @ApiModelProperty(name = "NickName",value = "昵称")
    private String nickName;
    /**
     * 用户ID
     */
    @JsonProperty(value = "UserId")
    @ApiModelProperty(name = "UserId",value = "用户ID")
    private Long userId;
    /**
     * 关注的标签
     */
    @JsonProperty(value = "TagInfos")
    @ApiModelProperty(name = "TagInfos",value = "关注的标签")
    private List<CommunityTagInfoDto> tagInfos;
    /**
     *
     塘订阅量
     */
    @JsonProperty(value = "SubscriptionCount")
    @ApiModelProperty(name = "SubscriptionCount",value = "塘订阅量")
    private long subscriptionCount;
    /**
     * 点赞数
     * 发布帖子的点赞量
     */
    @JsonProperty(value = "LikeCount")
    @ApiModelProperty(name = "LikeCount",value = "发布帖子的点赞量")
    private long likeCount;

    /**
     *  发布帖子的收藏量
     */
    @JsonProperty(value = "CollectionCount")
    @ApiModelProperty(name = "CollectionCount",value = "发布帖子的收藏量")
    private int collectionCount;


    /**
     * 简介/介绍
     */
    @JsonProperty(value = "BriefIntro")
    @ApiModelProperty(name = "BriefIntro",value = "简介/介绍")
    private String briefIntro;

    /**
     * 性别
     * 0：未知
     * 1：男性
     * 2：女性
     */
    @JsonProperty(value = "Gender")
    @ApiModelProperty(name = "Gender",value = "性别(0：未知;1：男性;2：女性)")
    public Integer gender;

    /**
     * 用户背景图
     */
    @JsonProperty(value = "Background")
    @ApiModelProperty(name = "Background", value = "用户背景图")
    private String background;

    /**
     * 联系方式
     */
    @JsonProperty(value = "ContactInfo")
    @ApiModelProperty(name = "ContactInfo", value = "联系方式")
    private String contactInfo;

    public String getContactInfo() {
        return contactInfo;
    }

    public void setContactInfo(String contactInfo) {
        this.contactInfo = contactInfo;
    }

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getBriefIntro() {
        return briefIntro;
    }

    public void setBriefIntro(String briefIntro) {
        this.briefIntro = briefIntro;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public List<CommunityTagInfoDto> getTagInfos() {
        return tagInfos;
    }

    public void setTagInfos(List<CommunityTagInfoDto> tagInfos) {
        this.tagInfos = tagInfos;
    }

    public long getSubscriptionCount() {
        return subscriptionCount;
    }

    public void setSubscriptionCount(long subscriptionCount) {
        this.subscriptionCount = subscriptionCount;
    }

    public long getLikeCount() {
        return likeCount;
    }

    public void setLikeCount(long likeCount) {
        this.likeCount = likeCount;
    }

    public int getCollectionCount() {
        return collectionCount;
    }

    public void setCollectionCount(int collectionCount) {
        this.collectionCount = collectionCount;
    }
}
