package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

/**
 * @author liuxiaoqing45
 * @date 2022-08-12
 */

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 捐赠项目
 */
@Document(collection = "DonationProject")
public class DonationProject extends BaseMallIdEntity {
    /**
     * 项目名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 简介
     */
    @Field(value = "BriefIntroduction")
    private String briefIntroduction;
    /**
     * 简介
     */
    @Field(value = "Introduction")
    private String introduction;
    /**
     * 规则
     */
    @Field(value = "Rule")
    private String rule;
    /**
     * 开始时间
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;
    /**
     * 开始时间
     */
    @Field(value = "EndTime")
    private LocalDateTime endTime;
    /**
     * 展示开始时间
     */
    @Field(value = "ShowStartTime")
    private LocalDateTime showStartTime;
    /**
     * 展示结束时间
     */
    @Field(value = "ShowEndTime")
    private  LocalDateTime showEndTime;
    /**
     * 累计积分值
     */
    @Field(value = "Integral")
    private long integral;
    /**
     * 累计人数
     */
    @Field(value = "Number")
    private long number;
    /**
     * 图片
     */
    @Field(value = "Picture")
    private String picture;
    /**
     * 缩略图
     */
    @Field(value = "Thumbnail")
    private String thumbnail;
    /**
     * 证书
     */
    @Field(value = "Certificate")
    private String certificate;
    /**
     * 状态
     * 1：正常
     * 0：冻结
     */
    @Field(value = "Status")
    private int status;
    /**
     * 权重
     */
    @Field(value = "Rank")
    private  int rank;

    /**
     * 累计积分值
     */
    @Field(value = "MaxIntegral")
    private long maxIntegral;

    /**
     * 用户累计积分值
     */
    @Field(value = "UserMaxIntegral")
    private long userMaxIntegral;

    public long getMaxIntegral() {
        return maxIntegral;
    }

    public void setMaxIntegral(long maxIntegral) {
        this.maxIntegral = maxIntegral;
    }

    public long getUserMaxIntegral() {
        return userMaxIntegral;
    }

    public void setUserMaxIntegral(long userMaxIntegral) {
        this.userMaxIntegral = userMaxIntegral;
    }

    public LocalDateTime getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(LocalDateTime showStartTime) {
        this.showStartTime = showStartTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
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

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
    }

    public String getBriefIntroduction() {
        return briefIntroduction;
    }

    public void setBriefIntroduction(String briefIntroduction) {
        this.briefIntroduction = briefIntroduction;
    }

    public String getIntroduction() {
        return introduction;
    }

    public void setIntroduction(String introduction) {
        this.introduction = introduction;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public long getNumber() {
        return number;
    }

    public void setNumber(long number) {
        this.number = number;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }

    public String getCertificate() {
        return certificate;
    }

    public void setCertificate(String certificate) {
        this.certificate = certificate;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }
}
