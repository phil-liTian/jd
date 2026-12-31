package com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-15
 */
public class DonationProjectDto extends BaseEntityDto {
    /**
     * 项目名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 简介
     */
    @JsonProperty(value = "BriefIntroduction")
    private String briefIntroduction;
    /**
     * 简介
     */
    @JsonProperty(value = "Introduction")
    private String introduction;
    /**
     * 规则
     */
    @JsonProperty(value = "Rule")
    private String rule;
    /**
     * 开始时间
     */
    @JsonProperty(value = "StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    /**
     * 开始时间
     */
    @JsonProperty(value = "EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;
    /**
     * 展示开始时间
     */
    @JsonProperty(value = "ShowStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showStartTime;
    /**
     * 展示结束时间
     */
    @JsonProperty(value = "ShowEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private  LocalDateTime showEndTime;
    /**
     * 累计积分值
     */
    @JsonProperty(value = "Integral")
    private long integral;
    /**
     * 累计人数
     */
    @JsonProperty(value = "Number")
    private long number;
    /**
     * 图片
     */
    @JsonProperty(value = "Picture")
    private String picture;
    /**
     * 证书
     */
    @JsonProperty(value = "Certificate")
    private String certificate;
    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
    private  int rank;
    /**
     * 状态
     * 1：正常
     * 0：冻结
     */
    @JsonProperty(value = "Status")
    private int status;

    /**
     * 缩略图
     */
    @JsonProperty(value = "Thumbnail")
    private String thumbnail;
    /**
     * 累计积分值
     */
    @JsonProperty(value = "MaxIntegral")
    private long maxIntegral;

    /**
     * 用户累计积分值
     */
    @JsonProperty(value = "UserMaxIntegral")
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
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

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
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

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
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
}
