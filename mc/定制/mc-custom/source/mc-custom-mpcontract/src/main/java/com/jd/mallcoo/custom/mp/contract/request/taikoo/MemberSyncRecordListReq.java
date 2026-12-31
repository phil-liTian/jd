package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class MemberSyncRecordListReq extends BasePageRequest {

    @ApiModelProperty(value = "手机号")
    private String mobile;

    /**
     * 同步时间
     */
    @ApiModelProperty(value = "同步时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    /**
     * 同步时间
     */
    @ApiModelProperty(value = "同步时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    /**
     * 规则状态
     * 1：成功
     * 0：失败
     */
    @ApiModelProperty(value = "规则状态")
    private Integer status;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
