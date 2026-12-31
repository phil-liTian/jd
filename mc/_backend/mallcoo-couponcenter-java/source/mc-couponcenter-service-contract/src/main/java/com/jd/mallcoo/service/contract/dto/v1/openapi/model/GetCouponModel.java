package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * [多券领取接口]返回结果
 */
@ApiModel("[多券领取接口]返回结果")
public class GetCouponModel {

    @ApiModelProperty(value = "事务ID", required = false)
    private String BussinessID;

    @ApiModelProperty(value = "追踪ID", required = false)
    private String TraceID;

    @ApiModelProperty(value = "用户ID", required = false)
    private String OpenUserID;

    @ApiModelProperty(value = "手机号码", required = false)
    private String Mobile;

    @ApiModelProperty(value = "投放ID", required = false)
    private String PICMID;

    @ApiModelProperty(value = "领券返回状态", required = false)
    private int Code;

    @ApiModelProperty(value = "券是否领取成功", required = false)
    private boolean IsSuccess;

    @ApiModelProperty(value = "失败原因", required = false)
    private String FailReason;

    @ApiModelProperty(value = "验证码", required = false)
    private String VCode;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String bussinessID) {
        BussinessID = bussinessID;
    }

    public String getTraceID() {
        return TraceID;
    }

    public void setTraceID(String traceID) {
        TraceID = traceID;
    }

    public String getOpenUserID() {
        return OpenUserID;
    }

    public void setOpenUserID(String openUserID) {
        OpenUserID = openUserID;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public String getPICMID() {
        return PICMID;
    }

    public void setPICMID(String PICMID) {
        this.PICMID = PICMID;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public boolean getIsSuccess() {
        return this.IsSuccess;
    }

    public void setIsSuccess(boolean success) {
        this.IsSuccess = success;
    }

    public String getFailReason() {
        return FailReason;
    }

    public void setFailReason(String failReason) {
        FailReason = failReason;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public LocalDateTime getEnableTime() {
        return EnableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        EnableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return OverdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        OverdueTime = overdueTime;
    }
}
