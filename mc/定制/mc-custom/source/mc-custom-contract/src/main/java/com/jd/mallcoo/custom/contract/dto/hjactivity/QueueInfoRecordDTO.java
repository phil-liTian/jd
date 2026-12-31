package com.jd.mallcoo.custom.contract.dto.hjactivity;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class QueueInfoRecordDTO {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private Long id;

    @ApiModelProperty(value = "排队记录编号")
    private String recordNo;

    @ApiModelProperty(value = "排队状态")
    private Integer status;

    @ApiModelProperty(value = "活动标题")
    private String activityTitle;

    @ApiModelProperty(value = "排队号码")
    private String signNo;

    @ApiModelProperty(value = "排队时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime queueTime;

    @ApiModelProperty(value = "超时过号时效")
    private int callAheadTime; // 提前叫号时间，即顾客被叫到号后的等待时间（分钟）

    @ApiModelProperty(value = "首次叫号时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime callTime;

    @ApiModelProperty(value = "叫号等待时长")
    private long callWaitTime;

    @ApiModelProperty(value = "参与人数")
    private Integer number;

    @ApiModelProperty(value = "是否待叫号")
    private boolean callWaiting;

    @ApiModelProperty(value = "排队手机号")
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public boolean isCallWaiting() {
        return callWaiting;
    }

    public void setCallWaiting(boolean callWaiting) {
        this.callWaiting = callWaiting;
    }

    public Integer getNumber() {
        return number;
    }

    public void setNumber(Integer number) {
        this.number = number;
    }

    public long getCallWaitTime() {
        return callWaitTime;
    }

    public void setCallWaitTime(long callWaitTime) {
        this.callWaitTime = callWaitTime;
    }


    public LocalDateTime getCallTime() {
        return callTime;
    }

    public void setCallTime(LocalDateTime callTime) {
        this.callTime = callTime;
    }

    public LocalDateTime getQueueTime() {
        return queueTime;
    }

    public void setQueueTime(LocalDateTime queueTime) {
        this.queueTime = queueTime;
    }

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getActivityTitle() {
        return activityTitle;
    }

    public void setActivityTitle(String activityTitle) {
        this.activityTitle = activityTitle;
    }

    public String getSignNo() {
        return signNo;
    }

    public void setSignNo(String signNo) {
        this.signNo = signNo;
    }

    public int getCallAheadTime() {
        return callAheadTime;
    }

    public void setCallAheadTime(int callAheadTime) {
        this.callAheadTime = callAheadTime;
    }
}
