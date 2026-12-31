package com.jd.paas.custom.mp.contract.request.experience;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

/**
 * 体验活动列表请求
 */
public class ExperienceActivityListRequest extends BasePageRequest {

    /**
     * 活动名称（模糊搜索）
     */
    @ApiModelProperty(value = "活动名称")
    private String activityName;

    /**
     * 活动状态
     */
    @ApiModelProperty(value = "活动状态")
    private Integer activityStatus;

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID")
    private Long activityId;

    /**
     * 可兑项目
     */
    @ApiModelProperty(value = "可兑项目")
    private Long redeemableItem;

    /**
     * 发布开始时间
     */
    @ApiModelProperty(value = "发布开始时间")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime publishStartTime;

    /**
     * 发布结束时间
     */
    @ApiModelProperty(value = "发布结束时间")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime publishEndTime;

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public Integer getActivityStatus() {
        return activityStatus;
    }

    public void setActivityStatus(Integer activityStatus) {
        this.activityStatus = activityStatus;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public Long getRedeemableItem() {
        return redeemableItem;
    }

    public void setRedeemableItem(Long redeemableItem) {
        this.redeemableItem = redeemableItem;
    }

    public LocalDateTime getPublishStartTime() {
        return publishStartTime;
    }

    public void setPublishStartTime(LocalDateTime publishStartTime) {
        this.publishStartTime = publishStartTime;
    }

    public LocalDateTime getPublishEndTime() {
        return publishEndTime;
    }

    public void setPublishEndTime(LocalDateTime publishEndTime) {
        this.publishEndTime = publishEndTime;
    }
}