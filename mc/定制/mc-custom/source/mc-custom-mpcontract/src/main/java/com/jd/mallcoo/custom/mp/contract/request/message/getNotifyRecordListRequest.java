package com.jd.mallcoo.custom.mp.contract.request.message;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 17:07
 * @desc : 文件描述
 */
public class getNotifyRecordListRequest extends BasePageRequestV2 {

    /**
     * 配置id
     */
    @ApiModelProperty(value = "配置id")
    private Long settingId;
    /**
     * 通知对象
     */
    @ApiModelProperty(value = "通知对象")
    private String notifyAccount;

    /**
     * 渠道用户ID
     */
    @ApiModelProperty(value = "渠道用户ID")
    private String channelUserId;

    /**
     * 通知结果
     */
    @ApiModelProperty(value = "通知结果")
    private Integer sendResult;

    /**
     * 通知时间-开始
     */
    @ApiModelProperty(value = "通知时间-开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;

    /**
     * 通知时间-结束
     */
    @ApiModelProperty(value = "通知时间-结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime endTime;

    public String getNotifyAccount() {
        return notifyAccount;
    }

    public void setNotifyAccount(String notifyAccount) {
        this.notifyAccount = notifyAccount;
    }

    public String getChannelUserId() {
        return channelUserId;
    }

    public void setChannelUserId(String channelUserId) {
        this.channelUserId = channelUserId;
    }

    public Integer getSendResult() {
        return sendResult;
    }

    public void setSendResult(Integer sendResult) {
        this.sendResult = sendResult;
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

    public Long getSettingId() {
        return settingId;
    }

    public void setSettingId(Long settingId) {
        this.settingId = settingId;
    }
}
