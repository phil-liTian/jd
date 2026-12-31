package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;

public class MisCouponRecordListResponse extends BaseDto {
    
    private String mallCouponName;
    
    private String ruleNo;
    
    private String vCode;
    
    private String mobile;
    
    private String refId;
    
    private String misCouponName;
    
    private String misCouponCode;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime sendTime;
    private String traceID;
    /**
     * 状态
     * 0：未发放
     * 1：发放成功
     * 2：发放失败
     */
    
    private Integer status;

    public String getMallCouponName() {
        return mallCouponName;
    }

    public void setMallCouponName(String mallCouponName) {
        this.mallCouponName = mallCouponName;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getMisCouponName() {
        return misCouponName;
    }

    public void setMisCouponName(String misCouponName) {
        this.misCouponName = misCouponName;
    }

    public String getMisCouponCode() {
        return misCouponCode;
    }

    public void setMisCouponCode(String misCouponCode) {
        this.misCouponCode = misCouponCode;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }

    public String getTraceID() {
        return traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
