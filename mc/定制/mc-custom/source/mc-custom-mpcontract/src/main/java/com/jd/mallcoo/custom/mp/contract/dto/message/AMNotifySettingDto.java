package com.jd.mallcoo.custom.mp.contract.dto.message;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.message.NotifyNodeEnum;
import com.jd.mallcoo.custom.common.enums.message.PeriodTypeEnum;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 14:59
 * @desc : 文件描述
 */
public class AMNotifySettingDto extends BaseDto {

    /**
     * 发送任务No
     */
    @ApiModelProperty(value = "发送任务No")
    private String taskNo;

    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    private String taskName;

    /**
     * 有效期类型 1:长期有效 2:自定义有效期
     */
    @ApiModelProperty(value = "有效期类型")
    private Integer periodType;

    /**
     * 有效期类型 1:长期有效 2:自定义有效期
     */
    @ApiModelProperty(value = "有效期类型名称")
    private String periodTypeName;

    /**
     * 开始时间
     */
    @ApiModelProperty(value = "开始时间")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @ApiModelProperty(value = "结束时间")
    private LocalDateTime endTime;

    /**
     * 通知节点 1:重要客户到店
     */
    @ApiModelProperty(value = "通知节点 1:重要客户到店")
    private Integer notifyNode;

    /**
     * 通知节点 1:重要客户到店
     */
    @ApiModelProperty(value = "通知节点 重要客户到店")
    private String notifyNodeName;

    /**
     * 通知对象
     */
    @ApiModelProperty(value = "通知对象")
    private List<NotifyRecipientDto> notifyRecipients;

    /**
     * 状态 0:未开始 1:进行中 2:已结束 3:已停止
     */
    @ApiModelProperty(value = "状态 0:未开始 1:进行中 2:已结束 3:已停止")
    private Integer status;

    /**
     * 状态 0:未开始 1:进行中 2:已结束 3:已停止
     */
    @ApiModelProperty(value = "状态 0:未开始 1:进行中 2:已结束 3:已停止")
    private String statusName;

    public Integer getStatus() {
        if(this.getBizStatus() == 2)
            return 3;
        if(this.periodType == 1)
            return 1;
        if(this.startTime.isAfter(LocalDateTime.now()))
            return 0;
        if(this.endTime.isBefore(LocalDateTime.now()))
            return 2;
        return 1;
    }

    public String getStatusName() {
        if(this.getBizStatus() == 2)
            return "已停止";
        if(this.periodType == 1)
            return "进行中";
        if(this.startTime.isAfter(LocalDateTime.now()))
            return "未开始";
        if(this.endTime.isBefore(LocalDateTime.now()))
            return "已结束";
        return "进行中";
    }

    public String getTaskNo() {
        return taskNo;
    }

    public void setTaskNo(String taskNo) {
        this.taskNo = taskNo;
    }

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

    public String getPeriodTypeName() {
        return periodTypeName;
    }

    public void setPeriodTypeName(String periodTypeName) {
        this.periodTypeName = periodTypeName;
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

    public Integer getNotifyNode() {
        return notifyNode;
    }

    public void setNotifyNode(Integer notifyNode) {
        this.notifyNode = notifyNode;
    }

    public List<NotifyRecipientDto> getNotifyRecipients() {
        return notifyRecipients;
    }

    public void setNotifyRecipients(List<NotifyRecipientDto> notifyRecipients) {
        this.notifyRecipients = notifyRecipients;
    }

    public String getNotifyNodeName() {
        return notifyNodeName;
    }

    public void setNotifyNodeName(String notifyNodeName) {
        this.notifyNodeName = notifyNodeName;
    }
}
