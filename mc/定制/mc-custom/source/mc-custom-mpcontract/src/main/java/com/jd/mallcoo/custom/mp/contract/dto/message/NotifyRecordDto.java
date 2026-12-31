package com.jd.mallcoo.custom.mp.contract.dto.message;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 17:09
 * @desc : 文件描述
 */
public class NotifyRecordDto {

    /**
     * 主键ID
     */
    @ApiModelProperty(value = "主键ID")
    private Long id;

    /**
     * 发送记录单号
     */
    @ApiModelProperty(value = "发送记录单号")
    private String recordNo;

    /**
     * 批次号
     */
    @ApiModelProperty(value = "批次号")
    private String BatchNo;

    /**
     * 消费信息
     */
    @ApiModelProperty(value = "消费信息")
    private UserConsumeInfoDto consumeInfo;

    /**
     * 通知对象
     */
    @ApiModelProperty(value = "通知对象")
    private NotifyRecipientDto recipient;

    /**
     * 通知渠道 1:企业微信
     */
    @ApiModelProperty(value = "通知渠道")
    private Integer channel;

    /**
     * 通知渠道 1:企业微信
     */
    @ApiModelProperty(value = "通知渠道 1:企业微信")
    private String channelName;

    /**
     * 发送任务ID
     */
    @ApiModelProperty(value = "发送任务ID")
    private String taskNo;

    /**
     * 发送模板
     */
    @ApiModelProperty(value = "发送模板")
    private NotifyTemplateDto template;

    /**
     * 发送结果
     */
    @ApiModelProperty(value = "发送结果")
    private Integer sendResult;

    /**
     * 发送结果
     */
    @ApiModelProperty(value = "发送结果")
    private String sendResultName;

    /**
     * 失败原因
     */
    @ApiModelProperty(value = "失败原因")
    private String reason;

    /**
     * 记录创建时间
     */
    @ApiModelProperty(value = "记录创建时间")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @ApiModelProperty(value = "记录更新时间")
    private LocalDateTime updateTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public NotifyRecipientDto getRecipient() {
        return recipient;
    }

    public void setRecipient(NotifyRecipientDto recipient) {
        this.recipient = recipient;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public String getTaskNo() {
        return taskNo;
    }

    public void setTaskNo(String taskNo) {
        this.taskNo = taskNo;
    }

    public Integer getSendResult() {
        return sendResult;
    }

    public void setSendResult(Integer sendResult) {
        this.sendResult = sendResult;
    }

    public String getSendResultName() {
        return sendResultName;
    }

    public void setSendResultName(String sendResultName) {
        this.sendResultName = sendResultName;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public NotifyTemplateDto getTemplate() {
        return template;
    }

    public void setTemplate(NotifyTemplateDto template) {
        this.template = template;
    }

    public String getBatchNo() {
        return BatchNo;
    }

    public void setBatchNo(String batchNo) {
        BatchNo = batchNo;
    }

    public UserConsumeInfoDto getConsumeInfo() {
        return consumeInfo;
    }

    public void setConsumeInfo(UserConsumeInfoDto consumeInfo) {
        this.consumeInfo = consumeInfo;
    }
}
