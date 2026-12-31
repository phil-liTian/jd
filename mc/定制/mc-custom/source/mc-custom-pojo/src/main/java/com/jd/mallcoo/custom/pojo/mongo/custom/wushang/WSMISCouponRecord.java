package com.jd.mallcoo.custom.pojo.mongo.custom.wushang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

public class WSMISCouponRecord extends BaseMallIdEntity {

    @Field("MallCouponName")
    private String mallCouponName;
    @Field("RuleNo")
    private String ruleNo;
    @Field("VCode")
    private String vCode;
    @Field("Mobile")
    private String mobile;
    @Field("RefId")
    private String refId;
    @Field("MisCouponName")
    private String misCouponName;
    @Field("MisCouponCode")
    private String misCouponCode;
    @Field("SendTime")
    private LocalDateTime sendTime;
    private String traceID;
    /**
     * 状态
     * 0：未发放
     * 1：发放成功
     * 2：发放失败
     */
    @Field("Status")
    private Integer status;

    public String getTraceID() {
        return traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
