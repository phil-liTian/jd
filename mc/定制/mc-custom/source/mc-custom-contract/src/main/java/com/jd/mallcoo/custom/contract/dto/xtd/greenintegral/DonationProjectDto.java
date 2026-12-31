package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-15
 */
public class DonationProjectDto {
    /**
     * 项目名称
     */
    @ApiModelProperty(value = "Id",name = "Id")
    @JsonProperty(value = "Id")
    private String id;
    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称",name = "Name")
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 简介
     */
    @ApiModelProperty(value = "简介",name = "BriefIntroduction")
    @JsonProperty(value = "BriefIntroduction")
    private String briefIntroduction;
    /**
     * 简介
     */
    @ApiModelProperty(value = "介绍",name = "Introduction")
    @JsonProperty(value = "Introduction")
    private String introduction;
    /**
     * 规则
     */
    @ApiModelProperty(value = "规则",name = "Rule")
    @JsonProperty(value = "Rule")
    private String rule;
    /**
     * 开始时间
     */
    @JsonProperty(value = "StartTime")
    @ApiModelProperty(value = "开始时间",name = "StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    @JsonProperty(value = "EndTime")
    @ApiModelProperty(value = "结束时间",name = "EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;
    /**
     * 展示开始时间
     */
    @JsonProperty(value = "ShowStartTime")
    @ApiModelProperty(value = "展示开始时间",name = "ShowStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showStartTime;
    /**
     * 展示结束时间
     */
    @JsonProperty(value = "ShowEndTime")
    @ApiModelProperty(value = "展示结束时间",name = "ShowEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private  LocalDateTime showEndTime;
    /**
     * 累计积分值
     */
    @JsonProperty(value = "Integral")
    @ApiModelProperty(value = "累计积分值",name = "Integral")
    private long integral;
    /**
     * 累计人数
     */
    @JsonProperty(value = "Number")
    @ApiModelProperty(value = "累计人数",name = "Number")
    private long number;
    /**
     * 图片
     */
    @JsonProperty(value = "Picture")
    @ApiModelProperty(value = "图片",name = "Picture")
    private String picture;
    /**
     * 证书
     */
    @JsonProperty(value = "Certificate")
    @ApiModelProperty(value = "证书",name = "Certificate")
    private String certificate;
    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
    @ApiModelProperty(value = "权重",name = "Rank")
    private  int rank;
    /**
     * 状态
     * 1：正常
     * 0：冻结
     */
    @JsonProperty(value = "Status")
    @ApiModelProperty(value = "状态（1：正常；0：冻结）",name = "Status")
    private int status;
    /**
     * 缩略图
     */
    @JsonProperty(value = "Thumbnail")
    @ApiModelProperty(value = "缩略图",name = "Thumbnail")
    private String thumbnail;

    /**
     * 累计上限
     */
    @JsonProperty(value = "MaxIntegral")
    @ApiModelProperty(value = "累计上限",name = "MaxIntegral")
    private long maxIntegral;

    /**
     * 用户累计上限
     */
    @JsonProperty(value = "UserMaxIntegral")
    @ApiModelProperty(value = "累计上限",name = "MaxIntegral")
    private long userMaxIntegral;


    /**
     * 当前登录用户的累计捐赠量
     */
    @JsonProperty(value = "UserIntegral")
    @ApiModelProperty(value = "当前登录用户的累计捐赠量（详情接口才有效）",name = "UserIntegral")
    private long userIntegral;
    /**
     * 活动累计到达上限
     */
    @JsonProperty(value = "HasUpperLimit")
    @ApiModelProperty(value = "活动累计到达上限",name = "HasUpperLimit")
    private boolean hasUpperLimit;

    /**
     * 当前用户累计捐赠到达上限
     */
    @JsonProperty(value = "HasUserUpperLimit")
    @ApiModelProperty(value = "当前用户累计捐赠到达上限",name = "HasUserUpperLimit")
    private boolean hasUserUpperLimit;

    public boolean isHasUpperLimit() {
        if(maxIntegral>0){
            return integral>=maxIntegral;
        }
        return false;
    }

    public boolean isHasUserUpperLimit() {
        if(userMaxIntegral>0){
            return userIntegral>=userMaxIntegral;
        }
        return false;
    }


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

    public long getUserIntegral() {
        return userIntegral;
    }

    public void setUserIntegral(long userIntegral) {
        this.userIntegral = userIntegral;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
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

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }
}
