package com.jd.mallcoo.custom.mp.contract.response.taikoo.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.Optional;

/**
 * 太古汇VIC客户消息通知响应
 * <p>
 * 返回VIC客户消息通知的详细信息，包括通知类型、
 * 通知时间、已读状态等信息，用于客户消息管理
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicNotificationResponse {

    @ApiModelProperty(value = "通知ID", example = "789012")
    private Long id;

    @ApiModelProperty(value = "用户ID", example = "12345")
    private Long userId;

    @ApiModelProperty(value = "手机号", example = "138****8888")
    private String mobile;

    /**
     * 通知类型（1:进场, 2:扫码）
     */
    @ApiModelProperty(value = "通知类型（1:进场, 2:扫码）", example = "1")
    private Integer notificationType;

    @ApiModelProperty(value = "通知类型（1:进场, 2:扫码）", example = "预约成功")
    private String notificationTypeStr;

    @ApiModelProperty(value = "通知时间", example = "2025-10-15 14:30:00")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime notificationTime;

    /**
     * 通知状态（0:未读 1:已读）
     */
    @ApiModelProperty(value = "通知状态（0:未读 1:已读）", example = "0")
    private Integer readStatus;

    @ApiModelProperty(value = "通知状态（0:未读 1:已读）", example = "未读")
    private String readStatusStr;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getNotificationType() {
        return notificationType;
    }

    public void setNotificationType(Integer notificationType) {
        this.notificationType = notificationType;
    }

    public LocalDateTime getNotificationTime() {
        return notificationTime;
    }

    public void setNotificationTime(LocalDateTime notificationTime) {
        this.notificationTime = notificationTime;
    }

    public Integer getReadStatus() {
        return readStatus;
    }

    public void setReadStatus(Integer readStatus) {
        this.readStatus = readStatus;
    }

    public String getNotificationTypeStr() {
        if(Optional.ofNullable(notificationType).orElse(1)==1)
            return "客户进场通知";
        return "客户扫码通知";
    }

    public void setNotificationTypeStr(String notificationTypeStr) {
        this.notificationTypeStr = notificationTypeStr;
    }

    public String getReadStatusStr() {
        if(Optional.ofNullable(readStatus).orElse(0)==0)
            return "未读";
        return "已读";
    }

    public void setReadStatusStr(String readStatusStr) {
        this.readStatusStr = readStatusStr;
    }
}