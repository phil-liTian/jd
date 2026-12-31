package com.jd.paas.custom.mp.contract.request.experience;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.common.utils.ICustomValidate;
import com.jd.paas.custom.mp.contract.request.xadyc.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * 保存体验口令请求
 */
public class SaveExperiencePasswordRequest implements ICustomValidate {

    /**
     * 口令ID，编辑时传入
     */
    @NotNull(message = "ID不能为空")
    @ApiModelProperty(value = "口令ID，编辑时传入")
    private Long id;

    /**
     * 活动ID
     */
    @NotNull(message = "活动ID不能为空")
    @ApiModelProperty(value = "活动ID", required = true)
    private Long activityId;

    /**
     * 活动名称
     */
    @NotBlank(message = "活动名称不能为空")
    @ApiModelProperty(value = "活动名称", required = true)
    private String activityName;

    /**
     * 口令内容
     */
    @NotBlank(message = "口令内容不能为空")
    @ApiModelProperty(value = "口令内容", required = true)
    private String passwordContent;

    /**
     * 口令有效开始时间
     */
    @NotNull(message = "口令有效开始时间不能为空")
    @ApiModelProperty(value = "口令有效开始时间", required = true)
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveStartTime;

    /**
     * 口令有效结束时间
     */
    @NotNull(message = "口令有效结束时间不能为空")
    @ApiModelProperty(value = "口令有效结束时间", required = true)
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveEndTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    @Override
    public String validate() {
        return null;
    }
}