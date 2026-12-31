package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 塘
 * @author liuxiaoqing45
 * @date 2022-09-08
 */
@Document(collection = "CommunityCircle")
public class CommunityCircle extends BaseMallIdEntity {
    //region 塘主信息
    @Field(value = "UserId")
    private long userId;
    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;
    /**
     * 昵称
     */
    @Field(value = "NickName")
    private String nickName;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    //endregion
    /**
     * 圈子编号
     */
    @Field(value = "CircleNo")
    private String circleNo;
    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @Field(value = "Type")
    private Integer type;
    /**
     * 名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 简介
     */
    @Field(value = "BriefIntro")
    private String briefIntro;
    /**
     * 商户信息
     */
    @Field(value = "ShopInfo")
    private ShopInfo shopInfo;
    /**
     * 是否展示商家信息
     */
    @Field(value = "HasShowShopInfo")
    private boolean hasShowShopInfo;
    /**
     * 标签信息
     */
    @Field(value = "TagInfo")
    private CommunityTagInfo tagInfo;
    /**
     * 背景图
     */
    @Field(value = "Background")
    private String background;
    /**
     * 状态
     * 0：删除
     * 1:正常
     */
    @Field(value = "Status")
    private Integer status;
    /**
     * 是否可上传视频
     */
    @Field(value = "HasUploadVideo")
    private boolean hasUploadVideo;
    //region 评论数，点赞数，订阅数，浏览量
    /**
     *
      塘订阅量
     */
    @Field(value = "SubscriptionCount")
    private long subscriptionCount;
    /**
     * 评论数
     * 塘关联的帖子的评论数
     */
    @Field(value = "CommentCount")
    private long commentCount;
    /**
     * 点赞数
     * 塘关联的帖子的点赞量
     */
    @Field(value = "LikeCount")
    private long likeCount;
    /**
     *  塘关联的帖子的浏览量
     */
    @Field(value = "ViewsCount")
    private long viewsCount;
    /**
     *  帖子的收藏量
     */
    @Field(value = "CollectionCount")
    private int collectionCount;
    /**
     * 分享数量
     */
    @Field(value = "ShareCount")
    private long shareCount;
    /**
     * 阅读量
     */
    @Field(value = "ReadCount")
    private long readCount;
    /**
     * 文章数量
     */
    @Field(value = "ArticleCount")
    private long articleCount;
    //endregion
    //region  热力值
    /**
     * 热力值
     */
    @Field("ThermalValue")
    private long thermalValue;
    /**
     * 年度热力值
     */
    @Field("YearThermalValue")
    private long yearThermalValue;
    /**
     * 月度热力值
     */
    @Field("MonthlyThermalValue")
    private long monthlyThermalValue;
    /**
     * 七天热力值
     */
    @Field("SevenDaysThermalValue")
    private long sevenDaysThermalValue;
    /**
     * 三天热力值
     */
    @Field("ThreeDaysThermalValue")
    private long threeDaysThermalValue;
    /**
     * 两天热力值
     */
    @Field("TwoDaysThermalValue")
    private long twoDaysThermalValue;
    /**
     * 一天
     */
    @Field("OneDayThermalValue")
    private long oneDayThermalValue;

    public long getSevenDaysThermalValue() {
        return sevenDaysThermalValue;
    }

    public void setSevenDaysThermalValue(long sevenDaysThermalValue) {
        this.sevenDaysThermalValue = sevenDaysThermalValue;
    }

    public long getThermalValue() {
        return thermalValue;
    }

    public void setThermalValue(long thermalValue) {
        this.thermalValue = thermalValue;
    }

    public long getYearThermalValue() {
        return yearThermalValue;
    }

    public void setYearThermalValue(long yearThermalValue) {
        this.yearThermalValue = yearThermalValue;
    }

    public long getMonthlyThermalValue() {
        return monthlyThermalValue;
    }

    public void setMonthlyThermalValue(long monthlyThermalValue) {
        this.monthlyThermalValue = monthlyThermalValue;
    }

    public long getThreeDaysThermalValue() {
        return threeDaysThermalValue;
    }

    public void setThreeDaysThermalValue(long threeDaysThermalValue) {
        this.threeDaysThermalValue = threeDaysThermalValue;
    }

    public long getTwoDaysThermalValue() {
        return twoDaysThermalValue;
    }

    public void setTwoDaysThermalValue(long twoDaysThermalValue) {
        this.twoDaysThermalValue = twoDaysThermalValue;
    }

    public long getOneDayThermalValue() {
        return oneDayThermalValue;
    }

    public void setOneDayThermalValue(long oneDayThermalValue) {
        this.oneDayThermalValue = oneDayThermalValue;
    }
    //endregion
    //region 评论管理
    /**
     * 是否支持管理评论
     */
    @Field("HasManageComment")
    private boolean hasManageComment;

    public boolean isHasManageComment() {
        return hasManageComment;
    }

    public void setHasManageComment(boolean hasManageComment) {
        this.hasManageComment = hasManageComment;
    }
    //endregion

    public long getArticleCount() {
        return articleCount;
    }

    public void setArticleCount(long articleCount) {
        this.articleCount = articleCount;
    }

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;
    /**
     * 最后一次人工日志
     */
    @Field(value = "ManualLog")
    private OperateLog manualLog;
    /**
     * 申请时间
     */
    @Field(value = "ApplyTime")
    private LocalDateTime applyTime;
    /**
     * 更新用户信息
     */
    @Field(value = "UpdateUserInfoTime")
    private LocalDateTime updateUserInfoTime;

    public long getShareCount() {
        return shareCount;
    }

    public void setShareCount(long shareCount) {
        this.shareCount = shareCount;
    }

    public long getReadCount() {
        return readCount;
    }

    public void setReadCount(long readCount) {
        this.readCount = readCount;
    }

    public LocalDateTime getUpdateUserInfoTime() {
        return updateUserInfoTime;
    }

    public void setUpdateUserInfoTime(LocalDateTime updateUserInfoTime) {
        this.updateUserInfoTime = updateUserInfoTime;
    }

    public boolean isHasShowShopInfo() {
        return hasShowShopInfo;
    }

    public void setHasShowShopInfo(boolean hasShowShopInfo) {
        this.hasShowShopInfo = hasShowShopInfo;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCircleNo() {
        return circleNo;
    }

    public void setCircleNo(String circleNo) {
        this.circleNo = circleNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getBriefIntro() {
        return briefIntro;
    }

    public void setBriefIntro(String briefIntro) {
        this.briefIntro = briefIntro;
    }

    public ShopInfo getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfo shopInfo) {
        this.shopInfo = shopInfo;
    }

    public CommunityTagInfo getTagInfo() {
        return tagInfo;
    }

    public void setTagInfo(CommunityTagInfo tagInfo) {
        this.tagInfo = tagInfo;
    }

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public boolean isHasUploadVideo() {
        return hasUploadVideo;
    }

    public void setHasUploadVideo(boolean hasUploadVideo) {
        this.hasUploadVideo = hasUploadVideo;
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

    public long getViewsCount() {
        return viewsCount;
    }

    public void setViewsCount(long viewsCount) {
        this.viewsCount = viewsCount;
    }

    public int getCollectionCount() {
        return collectionCount;
    }

    public void setCollectionCount(int collectionCount) {
        this.collectionCount = collectionCount;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public OperateLog getManualLog() {
        return manualLog;
    }

    public void setManualLog(OperateLog manualLog) {
        this.manualLog = manualLog;
    }
}
