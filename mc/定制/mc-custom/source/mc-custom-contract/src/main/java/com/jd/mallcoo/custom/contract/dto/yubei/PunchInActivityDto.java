package com.jd.mallcoo.custom.contract.dto.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
public class PunchInActivityDto extends BasePunchInActivityDto {
    /**
     * 距离限制（单位KM）
     */
    @ApiModelProperty(value = "距离限制（单位KM）")
    private double distanceLimit;
    /**
     * 权重
     */
    @ApiModelProperty(value = "权重")
    private  int rank;
    /**
     * 审核结束时间
     */
    @ApiModelProperty(value = "审核结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime auditCutOffTime;
    /**
     *超时未审自动通过
     */
    @ApiModelProperty(value = "超时未审自动通过")
    private  boolean expireAutomaticAudit;
    /**
     * 活动图
     */
    @ApiModelProperty(value = "活动图")
    private String picture;
    /**
     * 介绍说明
     */
    @ApiModelProperty(value = "介绍说明")
    private String explain;


    /**
     * 是否可打卡
     */
    @ApiModelProperty(value = "是否可打卡")
    @JsonProperty("isPunchIn")
    private boolean isPunchIn;

    public boolean isPunchIn() {
        return isPunchIn;
    }

    public void setPunchIn(boolean punchIn) {
        isPunchIn = punchIn;
    }
    public double getDistanceLimit() {
        return distanceLimit;
    }

    public void setDistanceLimit(double distanceLimit) {
        this.distanceLimit = distanceLimit;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public LocalDateTime getAuditCutOffTime() {
        return auditCutOffTime;
    }

    public void setAuditCutOffTime(LocalDateTime auditCutOffTime) {
        this.auditCutOffTime = auditCutOffTime;
    }

    public boolean isExpireAutomaticAudit() {
        return expireAutomaticAudit;
    }

    public void setExpireAutomaticAudit(boolean expireAutomaticAudit) {
        this.expireAutomaticAudit = expireAutomaticAudit;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }

    public String getExplain() {
        return explain;
    }

    public void setExplain(String explain) {
        this.explain = explain;
    }
}

