package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-15
 */
@Document(collection = "CommunityArticle")
public class CommunityArticle extends BaseIDEntity {
    //region 塘主信息
    /**
     * 塘用户ID
     */
    @Field(value = "CommunityUserId")
    private long communityUserId;
    /**
     * 用户ID
     */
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
    //region 帖子详情
    /**
     * 帖子ID
     */
    @Field(value = "ArticleNo")
    private String articleNo;
    /**
     * 标题
     */
    @Field(value = "Title")
    private String title;
    /**
     * 内容
     */
    @Field(value = "Content")
    private String content;
    /**
     * 图片
     */
    @Field(value = "Pictures")
    private List<String> pictures;
    //endregion
    /**
     * 关联链接
     */
    @Field(value = "ExternalLinks")
    private List<ExternalLinkInfo>  externalLinks;
    /**
     * 标签信息(废弃)
     */
    @Field(value = "TagInfo")
    @Deprecated
    private CommunityTagInfo tagInfo;
    /**
     * 塘信息
     */
    @Field(value = "CircleInfo")
    private CommunityCircleInfo circleInfo;

    /**
     * 状态
     * 1.正常：
     *      0.人工审核状态为"审核中"
     *      1.人工审核状态为”审核通过“
     *      2.自动审核状态为“正常”或“风险”，人工审核状态为“未审核”
     * 2.置顶：
     *      塘主对状态为“正常”的帖成功执行“置顶”操作
     * -1.冻结:
     *      人工审核状态为“待审核”
     * -2.删除:
     *      1.被执行”删除“操作（操作“删除”帖或“删除”塘）
     *      2.人工审核状态为“不通过”
     * -3.草稿:
     *      1.c端保存草稿
     * -4.草稿删除
     *      1.c端重新发布帖子了，草稿删除
     * */
    @Field(value = "Status")
    private Integer status;
    /**
     * 自动审核
     * 0.审核中
     *      异步审核还未开始
     * 1.正常
     *      文本、图片自动审核结果均为正常
     * 2.风险
     *      文本或图片自动审核结果含风险
     * 3.人工
     *      帖内容含视频，各类型自动审核结果明细见帖详情
     * 4.无需审核
     */
    @Field(value = "AutoReviewStatus")
    private Integer autoReviewStatus;
    /**
     * 0:未审核
     *      自动审核状态为“正常”或“风险，且未经人工审核操作
     * 1:待审核
     *      自动审核状态为”人工“，且未经人工审核操作
     * 2.审核通过
     *      人工审核操作通过
     * 3.审核驳回
     *      人工审核操作驳回
     */
    @Field(value = "ManualReviewStatus")
    private Integer manualReviewStatus;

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
    //region 评论数，点赞数，订阅数，浏览量，分享量
    /**
     * 评论数
     */
    @Field(value = "CommentCount")
    private long commentCount;
    /**
     * 点赞数
     */
    @Field(value = "LikeCount")
    private long likeCount;
    /**
     *浏览量
     */
    @Field(value = "ViewsCount")
    private long viewsCount;
    /**
     *收藏量
     */
    @Field(value = "CollectionCount")
    private long collectionCount;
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
    //endregion
    //region 热力值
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
    //endregion
    /**
     * 更新用户信息
     */
    @Field(value = "UpdateUserInfoTime")
    private LocalDateTime updateUserInfoTime;

    //region 2022年12月新增 频道，大标签
    /**
     * 频道id
     */
    @Field(value = "ChannelId")
    private long channelId;
    /**
     * 频道名称
     */
    @Field(value = "ChannelName")
    private String channelName;
    //endregion

    //region 话题
    /**
     *关联话题
     */
    @Field(value = "Topics")
    private List<TopicInfo> topics;
    //endregion
    /**
     * 最后一次更新时间（c端编辑）
     * 编辑时间
     */
    @Field(value = "UpdateArticleTime")
    private LocalDateTime updateArticleTime;

    //region 基础点赞量
    /**
     * 基础点赞量
     */
    @Field(value = "BaseLikeCount")
    private long baseLikeCount;

    public long getBaseLikeCount() {
        return baseLikeCount;
    }

    public void setBaseLikeCount(long baseLikeCount) {
        this.baseLikeCount = baseLikeCount;
    }
    //endregion
    /**
     * 话题
     */
    public static  class  TopicInfo
    {
        /**
         * 话题id
         */
        @Field(value = "Id")
        private long id;
        /**
         * 话题名称
         */
        @Field(value = "Name")
        private String name;

        public long getId() {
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
    }

    public long getSevenDaysThermalValue() {
        return sevenDaysThermalValue;
    }

    public void setSevenDaysThermalValue(long sevenDaysThermalValue) {
        this.sevenDaysThermalValue = sevenDaysThermalValue;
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

    public LocalDateTime getUpdateArticleTime() {
        return updateArticleTime;
    }

    public void setUpdateArticleTime(LocalDateTime updateArticleTime) {
        this.updateArticleTime = updateArticleTime;
    }

    public long getReadCount() {
        return readCount;
    }

    public void setReadCount(long readCount) {
        this.readCount = readCount;
    }

    public List<TopicInfo> getTopics() {
        return topics;
    }

    public void setTopics(List<TopicInfo> topics) {
        this.topics = topics;
    }

    public long getShareCount() {
        return shareCount;
    }

    public void setShareCount(long shareCount) {
        this.shareCount = shareCount;
    }

    public long getChannelId() {
        return channelId;
    }

    public void setChannelId(long channelId) {
        this.channelId = channelId;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }


    public LocalDateTime getUpdateUserInfoTime() {
        return updateUserInfoTime;
    }

    public void setUpdateUserInfoTime(LocalDateTime updateUserInfoTime) {
        this.updateUserInfoTime = updateUserInfoTime;
    }

    public long getCommunityUserId() {
        return communityUserId;
    }

    public void setCommunityUserId(long communityUserId) {
        this.communityUserId = communityUserId;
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

    public String getArticleNo() {
        return articleNo;
    }

    public void setArticleNo(String articleNo) {
        this.articleNo = articleNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public List<String> getPictures() {
        return pictures;
    }

    public void setPictures(List<String> pictures) {
        this.pictures = pictures;
    }

    public List<ExternalLinkInfo> getExternalLinks() {
        return externalLinks;
    }

    public void setExternalLinks(List<ExternalLinkInfo> externalLinks) {
        this.externalLinks = externalLinks;
    }
    @Deprecated
    public CommunityTagInfo getTagInfo() {
        return tagInfo;
    }
    @Deprecated
    public void setTagInfo(CommunityTagInfo tagInfo) {
        this.tagInfo = tagInfo;
    }

    public CommunityCircleInfo getCircleInfo() {
        return circleInfo;
    }

    public void setCircleInfo(CommunityCircleInfo circleInfo) {
        this.circleInfo = circleInfo;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getAutoReviewStatus() {
        return autoReviewStatus;
    }

    public void setAutoReviewStatus(Integer autoReviewStatus) {
        this.autoReviewStatus = autoReviewStatus;
    }

    public Integer getManualReviewStatus() {
        return manualReviewStatus;
    }

    public void setManualReviewStatus(Integer manualReviewStatus) {
        this.manualReviewStatus = manualReviewStatus;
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

    public long getCollectionCount() {
        return collectionCount;
    }

    public void setCollectionCount(long collectionCount) {
        this.collectionCount = collectionCount;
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
}
