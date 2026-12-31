package com.jd.paas.custom.mp.contract.response.dto.experience;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.mp.contract.base.BaseEntityDTO;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 体验口令DTO
 */
public class ExperiencePasswordDto extends BaseEntityDTO {

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID")
    @ExcelProperty("活动ID")
    private Long activityId;

    /**
     * 活动名称
     */
    @ApiModelProperty(value = "活动名称")
    @ExcelProperty("活动名称")
    private String activityName;

    /**
     * 口令内容
     */
    @ApiModelProperty(value = "口令内容")
    @ExcelProperty("口令内容")
    private String passwordContent;

    /**
     * 口令有效开始时间
     */
    @ApiModelProperty(value = "口令有效开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime effectiveStartTime;

    /**
     * 口令有效结束时间
     */
    @ApiModelProperty(value = "口令有效结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime effectiveEndTime;

    /**
     * 口令状态：1-待生效，2-生效中，3-已过期
     */
    @ApiModelProperty(value = "口令状态：1-待生效，2-生效中，3-已过期")
    @ExcelIgnore
    private Integer passwordStatus;

    /**
     * 发布状态：1-禁用，2-启用
     */
    @ApiModelProperty(value = "发布状态：1-禁用，2-启用")
    @ExcelIgnore
    private Integer publishStatus;
    /**
     * 口令状态中文描述
     */
    @ApiModelProperty(value = "口令状态中文描述")
    @ExcelProperty("口令状态")
    private String passwordStatusText;
    /**
    * 发布状态中文描述
    */
    @ApiModelProperty(value = "发布状态中文描述")
    @ExcelProperty("发布状态")
    private String publishStatusText;

    /**
    * 口令有效时段（用于导出）
    */
    @ApiModelProperty(value = "口令有效时段")
    @ExcelProperty("口令有效时段")
    private String effectiveTimeRange;

    /**
     * 是否曾经启用过：true-曾经启用过，false-从未启用过
     */
    @ApiModelProperty(value = "是否曾经启用过")
    @ExcelIgnore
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
        // 自动生成时间段字符串
        updateEffectiveTimeRange();
    }

    public LocalDateTime getEffectiveEndTime() {
        return effectiveEndTime;
    }

    public void setEffectiveEndTime(LocalDateTime effectiveEndTime) {
        this.effectiveEndTime = effectiveEndTime;
        // 自动生成时间段字符串
        updateEffectiveTimeRange();
    }

    public Integer getPasswordStatus() {
        return passwordStatus;
    }

    public void setPasswordStatus(Integer passwordStatus) {
        String statusStr = "";
        if (passwordStatus != null) {
            switch (passwordStatus) {
                case 1:
                    statusStr = "待生效";
                    break;
                case 2:
                    statusStr = "生效中";
                    break;
                case 3:
                    statusStr = "已过期";
                    break;
                default:
                    statusStr = "--";
                    break;
            }
        }
        this.passwordStatusText = statusStr;
        this.passwordStatus = passwordStatus;
    }

    public Integer getPublishStatus() {
        return publishStatus;
    }

    public void setPublishStatus(Integer publishStatus) {
        String statusStr = "";
        if (publishStatus != null) {
            switch (publishStatus) {
                case 1:
                    statusStr = "禁用";
                    break;
                case 2:
                    statusStr = "启用";
                    break;
                default:
                    statusStr = "--";
                    break;
            }
        }
        this.publishStatusText = statusStr;
        this.publishStatus = publishStatus;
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

    public String getPasswordStatusText() {
        return passwordStatusText;
    }

    public void setPasswordStatusText(String passwordStatusText) {
        this.passwordStatusText = passwordStatusText;
    }

    public String getPublishStatusText() {
        return publishStatusText;
    }

    public void setPublishStatusText(String publishStatusText) {
        this.publishStatusText = publishStatusText;
    }

    

    /**
     * 更新口令有效时段字符串
     */
    private void updateEffectiveTimeRange() {
        if (this.effectiveStartTime != null && this.effectiveEndTime != null) {
            String startTimeStr = DateTimeUtil.getLocalDateTimeToStr(this.effectiveStartTime, "yyyy-MM-dd HH:mm:ss");
            String endTimeStr = DateTimeUtil.getLocalDateTimeToStr(this.effectiveEndTime, "yyyy-MM-dd HH:mm:ss");
            this.effectiveTimeRange = startTimeStr + " - " + endTimeStr;
        } else {
            this.effectiveTimeRange = "";
        }
    }

    public String getEffectiveTimeRange() {
        return effectiveTimeRange;
    }

    public void setEffectiveTimeRange(String effectiveTimeRange) {
        this.effectiveTimeRange = effectiveTimeRange;
    }

    public Boolean getEverEnabled() {
        return everEnabled;
    }

    public void setEverEnabled(Boolean everEnabled) {
        this.everEnabled = everEnabled;
    }
}