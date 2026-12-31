package com.jd.mallcoo.custom.pojo.mongo.custom.wushang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "WSMISCouponConfig")
public class WSMISCouponConfig extends BaseMallIdEntity {
    @Field("CouponName")
    private String couponName;
    @Field("RuleNo")
    private String ruleNo;
    @Field("CouponId")
    private Long couponId;
    @Field("Type")
    private Integer type;
    @Field("TypeName")
    private String typeName;
    /**
     * 券面额
     */
    @Field("Amount")
    private Long amount;

    @Field("MisCouponId")
    private String misCouponId;
    @Field("MisCouponCode")
    private String misCouponCode;
    @Field("MisCouponName")
    private String misCouponName;
    @Field("MisCouponType")
    private String misCouponType;
    @Field("MisCouponAmount")
    private Double misCouponAmount;
    @Field("MisCouponFixed")
    private Boolean misCouponFixed;
    @Field("MisCouponValidity")
    private  String misCouponValidity;
    @Field("MisCouponEffectBegin")
    private LocalDateTime misCouponEffectBegin;
    @Field("MisCouponEffectEnd")
    private LocalDateTime misCouponEffectEnd;
    @Field("MisCouponOrgCode")
    private String misCouponOrgCode;
    @Field("MisCouponOrgName")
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

    public Long getAmount() {
        return amount;
    }

    public void setAmount(Long amount) {
        this.amount = amount;
    }

    public String getMisCouponId() {
        return misCouponId;
    }

    public void setMisCouponId(String misCouponId) {
        this.misCouponId = misCouponId;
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
