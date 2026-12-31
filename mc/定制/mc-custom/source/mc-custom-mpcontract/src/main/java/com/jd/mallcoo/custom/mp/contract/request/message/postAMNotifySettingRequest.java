package com.jd.mallcoo.custom.mp.contract.request.message;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.dto.message.NotifyRecipientDto;
import com.jd.mallcoo.custom.mp.contract.dto.message.NotifyTemplateDto;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 15:33
 * @desc : 文件描述
 */
public class postAMNotifySettingRequest extends BaseIdRequest {

    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    private String taskName;

    /**
     * 有效期类型 1:长期有效 2:自定义有效期
     */
    @ApiModelProperty(value = "有效期类型 1:长期有效 2:自定义有效期")
    private Integer periodType;

    /**
     * 开始时间
     */
    @ApiModelProperty(value = "开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @ApiModelProperty(value = "结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime endTime;

    /**
     * 通知对象
     */
    @ApiModelProperty(value = "通知对象")
    private List<NotifyRecipientDto> notifyRecipients;

    /**
     * 通知节点 1:重要客户到店
     */
    @ApiModelProperty(value = "通知节点 1:重要客户到店")
    private Integer notifyNode=1;

    /**
     * 通知模板
     */
    @ApiModelProperty(value = "通知模板")
    private List<NotifyTemplateDto> templates;

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Integer getPeriodType() {
        return periodType;
    }

    public void setPeriodType(Integer periodType) {
        this.periodType = periodType;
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

    public List<NotifyRecipientDto> getNotifyRecipients() {
        return notifyRecipients;
    }

    public void setNotifyRecipients(List<NotifyRecipientDto> notifyRecipients) {
        this.notifyRecipients = notifyRecipients;
    }

    public Integer getNotifyNode() {
        return notifyNode;
    }

    public void setNotifyNode(Integer notifyNode) {
        this.notifyNode = notifyNode;
    }

    public List<NotifyTemplateDto> getTemplates() {
        return templates;
    }

    public void setTemplates(List<NotifyTemplateDto> templates) {
        this.templates = templates;
    }
}
