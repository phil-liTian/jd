package com.jd.paas.custom.pojo.mongo.experience;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * 体验口令实体类
 */
@Document(collection = "ExperiencePassword")
public class ExperiencePassword extends BaseEntity {

    /**
     * 活动ID
     */
    private Long activityId;

    /**
     * 活动名称
     */
    private String activityName;

    /**
     * 口令内容
     */
    private String passwordContent;

    /**
     * 口令有效开始时间
     */
    private LocalDateTime effectiveStartTime;

    /**
     * 口令有效结束时间
     */
    private LocalDateTime effectiveEndTime;


    /**
     * 发布状态：1-禁用，2-启用
     */
    private Integer publishStatus;

    /**
     * 是否曾经启用过：true-曾经启用过，false-从未启用过
     */
    private Boolean everEnabled;

    public String getPasswordContent() {
        return passwordContent;
    }

    public void setPasswordContent(String passwordContent) {
        this.passwordContent = passwordContent;
    }

    public LocalDateTime getEffectiveStartTime() {
        return effectiveStartTime;
    }

    public void setEffectiveStartTime(LocalDateTime effectiveStartTime) {
        this.effectiveStartTime = effectiveStartTime;
    }

    public LocalDateTime getEffectiveEndTime() {
        return effectiveEndTime;
    }

    public void setEffectiveEndTime(LocalDateTime effectiveEndTime) {
        this.effectiveEndTime = effectiveEndTime;
    }

    public Integer getPublishStatus() {
        return publishStatus;
    }

    public void setPublishStatus(Integer publishStatus) {
        this.publishStatus = publishStatus;
    }

    public Boolean getEverEnabled() {
        return everEnabled;
    }

    public void setEverEnabled(Boolean everEnabled) {
        this.everEnabled = everEnabled;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }
}