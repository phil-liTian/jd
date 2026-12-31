package com.jd.mallcoo.sms.center.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.sms.center.mp.contract.base.BasePageRequest;

import java.time.LocalDateTime;

/**
 * @author lxq
 * @date 2023-05-26
 */
public class SmsSendThirdLogRequest extends BasePageRequest {
    /**
     * 商场id
     */
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 是否成功
     */
    @JsonProperty("IsSuccess")
    private Boolean hasSuccess;
    /**
     * 请求时间
     * 开始时间
     */
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    /**
     * 请求时间
     * 结束时间
     */
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 发送类型
     */
    @JsonProperty("SmsSendType")
    private String smsSendType;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Boolean getHasSuccess() {
        return hasSuccess;
    }

    public void setHasSuccess(Boolean hasSuccess) {
        this.hasSuccess = hasSuccess;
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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(String smsSendType) {
        this.smsSendType = smsSendType;
    }
}
