package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-23
 */
public class CommunityArticleDto extends BaseEntityDto {
    /**
     * 下一贴ID
     */
    @JsonProperty(value = "NextId")
    private long nextId;
    //region
    //region 塘主信息
    @JsonProperty(value = "UserId")
    private long userId;
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    private String avatar;
    /**
     * 昵称
     */
    @JsonProperty(value = "NickName")
    private String nickName;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private String mobile;
    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    private String cardNo;
    /**
     * 卡等级名称
     */
    @JsonProperty(value = "CardTitle")
    private String cardTitle;
    /**
     * 卡id
     */
    @JsonProperty(value = "CardId")
    private long cardId;
    //endregion
    //endregion
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleNo")
    private String articleNo;
    /**
     * 标题
     */
    @JsonProperty(value = "Title")
    private String title;
    /**
     * 内容
     */
    @JsonProperty(value = "Content")
    private String content;
    /**
     * 图片
     */
    @JsonProperty(value = "Pictures")
    private List<String> pictures;
    /**
     * 关联链接
     */
    @JsonProperty(value = "ExternalLinks")
    private List<ExternalLinkInfoDto>  externalLinks;
    /**
     * 标签信息
     */
    @JsonProperty(value = "TagInfo")
    private CommunityTagInfoDto tagInfo;
    /**
     * 塘信息
     */
    @JsonProperty(value = "CircleInfo")
    private CommunityCircleInfoDto circleInfo;

    /**
     * 状态
     * 1.正常：
     *      1.人工审核状态为”审核通过“
     *      2.自动审核状态为“正常”或“风险”，人工审核状态为“未审核”
     * 2.置顶：
     *      塘主对状态为“正常”的帖成功执行“置顶”操作
     * -1.冻结:
     *      人工审核状态为“待审核”
     * -2.删除:
     *      1.被执行”删除“操作（操作“删除”帖或“删除”塘）
     *      2.人工审核状态为“不通过”
     */
    @JsonProperty(value = "Status")
    private Integer status;
    /**
     * 自动审核
     * 1.正常
     *      文本、图片自动审核结果均为正常
     * 2.风险
     *      文本或图片自动审核结果含风险
     * 3.人工
     *      帖内容含视频，各类型自动审核结果明细见帖详情
     */
    @JsonProperty(value = "AutoReviewStatus")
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
    @JsonProperty(value = "ManualReviewStatus")
    private Integer manualReviewStatus;

    /**
     * 日志
     */
    @JsonProperty(value = "Logs")
    private List<OperateLogDto> logs;

    /**
     * 最后一次人工日志
     */
    @JsonProperty(value = "ManualLog")
    private OperateLogDto manualLog;
    //region 评论数，点赞数，订阅数，浏览量
    /**
     * 评论数
     */
    @JsonProperty(value = "CommentCount")
    private long commentCount;
    /**
     * 点赞数
     */
    @JsonProperty(value = "LikeCount")
    private long likeCount;

    /**
     *浏览量
     */
    @JsonProperty(value = "ViewsCount")
    private long viewsCount;
    /**
     *收藏量
     */
    @JsonProperty(value = "CollectionCount")
    private long collectionCount;
    /**
     * 分享数量
     */
    @JsonProperty(value = "ShareCount")
    private long shareCount;
    /**
     * 阅读量
     */
    @JsonProperty(value = "ReadCount")
    private long readCount;
    //endregion
    //region 热力值
    /**
     * 热力值
     */
    @JsonProperty("ThermalValue")
    private long thermalValue;
    /**
     * 年度热力值
     */
    @JsonProperty("YearThermalValue")
    private long yearThermalValue;
    /**
     * 月度热力值
     */
    @JsonProperty("MonthlyThermalValue")
    private long monthlyThermalValue;
    //endregion
    //region 2022年12月新增 频道，大标签
    /**
     * 频道id
     */
    @JsonProperty(value = "ChannelId")
    private long channelId;
    /**
     * 频道名称
     */
    @JsonProperty(value = "ChannelName")
    private String channelName;
    //endregion

    //region 话题
    /**
     *关联话题
     */
    @JsonProperty(value = "Topics")
    private List<TopicInfoDto> topics;
    //endregion

    /**
     * 基础点赞量
     */
    @ApiModelProperty(value = "基础点赞量",name = "BaseLikeCount")
    @JsonProperty(value = "BaseLikeCount")
    private long baseLikeCount;
    /**
     * 最后一次更新时间（c端编辑）
     * 编辑时间
     */
    @JsonProperty(value = "UpdateArticleTime")
    @ApiModelProperty(value = " 最后一次更新时间（c端编辑）",name = "UpdateArticleTime")
    private LocalDateTime updateArticleTime;

    public LocalDateTime getUpdateArticleTime() {
        return updateArticleTime;
    }

    public void setUpdateArticleTime(LocalDateTime updateArticleTime) {
        this.updateArticleTime = updateArticleTime;
    }

    public long getBaseLikeCount() {
        return baseLikeCount;
    }

    public void setBaseLikeCount(long baseLikeCount) {
        this.baseLikeCount = baseLikeCount;
    }
    /**
     * 话题
     */
    public static  class  TopicInfoDto
    {
        /**
         * 话题id
         */
        @JsonProperty(value = "Id")
        private long id;
        /**
         * 话题名称
         */
        @JsonProperty(value = "Name")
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

    public List<TopicInfoDto> getTopics() {
        return topics;
    }

    public void setTopics(List<TopicInfoDto> topics) {
        this.topics = topics;
    }

    public long getCardId() {
        return cardId;
    }

    public void setCardId(long cardId) {
        this.cardId = cardId;
    }

    public long getNextId() {
        return nextId;
    }

    public void setNextId(long nextId) {
        this.nextId = nextId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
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

    public List<ExternalLinkInfoDto> getExternalLinks() {
        return externalLinks;
    }

    public void setExternalLinks(List<ExternalLinkInfoDto> externalLinks) {
        this.externalLinks = externalLinks;
    }

    public CommunityTagInfoDto getTagInfo() {
        return tagInfo;
    }

    public void setTagInfo(CommunityTagInfoDto tagInfo) {
        this.tagInfo = tagInfo;
    }

    public CommunityCircleInfoDto getCircleInfo() {
        return circleInfo;
    }

    public void setCircleInfo(CommunityCircleInfoDto circleInfo) {
        this.circleInfo = circleInfo;
    }

    public void setManualLog(OperateLogDto manualLog) {
        this.manualLog = manualLog;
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

    public List<OperateLogDto> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogDto> logs) {
        this.logs = logs;
    }

    public OperateLogDto getManualLog() {
        return manualLog;
    }
}
