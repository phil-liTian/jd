package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-12-01
 */
@Document(collection = "CommunityChannel")
public class CommunityChannel extends BaseMallIdEntity {
    /**
     * 频道名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 大标签名称
     */
    @Field(value = "LabelName")
    private String labelName;
    /**
     * 大标签ID
     */
    @Field(value = "LabelId")
    private long labelId;
    /**
     * 权重
     */
    @Field(value = "Rank")
    private long rank;
    /**
     * 状态
     */
    @Field(value = "Status")
    private int status;
    //region 帖子的累计点赞量，阅读量，评论量，转发量，收藏量，帖子总数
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
     *收藏量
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

    public long getArticleCount() {
        return articleCount;
    }

    public void setArticleCount(long articleCount) {
        this.articleCount = articleCount;
    }

    public long getCommentCount() {
        return commentCount;
    }

    public void setCommentCount(long commentCount) {
        this.commentCount = commentCount;
    }

    public int getCollectionCount() {
        return collectionCount;
    }

    public void setCollectionCount(int collectionCount) {
        this.collectionCount = collectionCount;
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

    public long getLikeCount() {
        return likeCount;
    }

    public void setLikeCount(long likeCount) {
        this.likeCount = likeCount;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getLabelName() {
        return labelName;
    }

    public void setLabelName(String labelName) {
        this.labelName = labelName;
    }

    public long getLabelId() {
        return labelId;
    }

    public void setLabelId(long labelId) {
        this.labelId = labelId;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }
}
