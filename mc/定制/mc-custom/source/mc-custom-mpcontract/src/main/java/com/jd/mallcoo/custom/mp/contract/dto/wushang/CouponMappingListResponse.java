package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;

public class CouponMappingListResponse extends BaseDto {
    private String couponName;
    
    private String ruleNo;
    
    private Long couponId;
    
    private Integer type;
    
    private String typeName;
    private Long amount;

    
    private String misCouponId;
    
    private String misCouponCode;
    
    private String misCouponName;
    
    private String misCouponType;
    
    private Double misCouponAmount;
    
    private Boolean misCouponFixed;
    
    private  String misCouponValidity;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime misCouponEffectBegin;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime misCouponEffectEnd;
    
    private String misCouponOrgCode;
    
    private String misCouponOrgName;


    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public Long getCouponId() {
        return couponId;
    }

    public void setCouponId(Long couponId) {
        this.couponId = couponId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public String getMisCouponId() {
        return misCouponId;
    }

    public void setMisCouponId(String misCouponId) {
        this.misCouponId = misCouponId;
    }

    public Long getAmount() {
        return amount;
    }

    public void setAmount(Long amount) {
        this.amount = amount;
    }

    public String getMisCouponCode() {
        return misCouponCode;
    }

    public void setMisCouponCode(String misCouponCode) {
        this.misCouponCode = misCouponCode;
    }

    public String getMisCouponName() {
        return misCouponName;
    }

    public void setMisCouponName(String misCouponName) {
        this.misCouponName = misCouponName;
    }

    public String getMisCouponType() {
        return misCouponType;
    }

    public void setMisCouponType(String misCouponType) {
        this.misCouponType = misCouponType;
    }

    public Double getMisCouponAmount() {
        return misCouponAmount;
    }

    public void setMisCouponAmount(Double misCouponAmount) {
        this.misCouponAmount = misCouponAmount;
    }

    public Boolean getMisCouponFixed() {
        return misCouponFixed;
    }

    public void setMisCouponFixed(Boolean misCouponFixed) {
        this.misCouponFixed = misCouponFixed;
    }

    public String getMisCouponValidity() {
        return misCouponValidity;
    }

    public void setMisCouponValidity(String misCouponValidity) {
        this.misCouponValidity = misCouponValidity;
    }

    public LocalDateTime getMisCouponEffectBegin() {
        return misCouponEffectBegin;
    }

    public void setMisCouponEffectBegin(LocalDateTime misCouponEffectBegin) {
        this.misCouponEffectBegin = misCouponEffectBegin;
    }

    public LocalDateTime getMisCouponEffectEnd() {
        return misCouponEffectEnd;
    }

    public void setMisCouponEffectEnd(LocalDateTime misCouponEffectEnd) {
        this.misCouponEffectEnd = misCouponEffectEnd;
    }

    public String getMisCouponOrgCode() {
        return misCouponOrgCode;
    }

    public void setMisCouponOrgCode(String misCouponOrgCode) {
        this.misCouponOrgCode = misCouponOrgCode;
    }

    public String getMisCouponOrgName() {
        return misCouponOrgName;
    }

    public void setMisCouponOrgName(String misCouponOrgName) {
        this.misCouponOrgName = misCouponOrgName;
    }
}
