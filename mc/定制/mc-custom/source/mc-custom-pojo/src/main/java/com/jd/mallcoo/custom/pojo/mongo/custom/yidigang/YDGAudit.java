package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
@Document(collection = "YDGAudit")
@AutoRepository
public class YDGAudit extends BusinessLongEntity {
    @Field("MallName")
    private String mallName;
    @Field("UserId")
    private Long userId;
    @Field("Mobile")
    private String mobile;
    @Field("CardName")
    private String cardName;
    @Field("Email")
    private String email;
    @Field("AuditStatus")
    private Integer auditStatus;
    @Field("AuditWay")
    private Integer auditWay;
    @Field("AuditTime")
    private LocalDateTime auditTime;
    @Field("Reason")
    private YDGRejectReason reason;
    @Field("Company")
    private YDGCompany company;
    @Field("IsAwardMedal")
    private Boolean isAwardMedal;

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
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

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public Integer getAuditWay() {
        return auditWay;
    }

    public void setAuditWay(Integer auditWay) {
        this.auditWay = auditWay;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public YDGRejectReason getReason() {
        return reason;
    }

    public void setReason(YDGRejectReason reason) {
        this.reason = reason;
    }

    public YDGCompany getCompany() {
        return company;
    }

    public void setCompany(YDGCompany company) {
        this.company = company;
    }

    public Boolean getAwardMedal() {
        return isAwardMedal;
    }

    public void setAwardMedal(Boolean awardMedal) {
        isAwardMedal = awardMedal;
    }
}
