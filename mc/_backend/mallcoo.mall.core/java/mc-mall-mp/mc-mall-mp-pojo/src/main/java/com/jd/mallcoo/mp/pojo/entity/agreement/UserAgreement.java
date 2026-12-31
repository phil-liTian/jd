package com.jd.mallcoo.mp.pojo.entity.agreement;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用户协议
 * 对应 .NET: Mc.ClientUser.Entity.UserAgreement
 */
@Document(collection = "UserAgreement")
public class UserAgreement implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    @Field("AgreementName")
    private String agreementName;

    @Field("AgreementVersionName")
    private String agreementVersionName;

    @Field("AgreementShowType")
    private Integer agreementShowType;

    @Field("AgreementContent")
    private String agreementContent;

    @Field("IsEnable")
    private Boolean isEnable;

    @Field("AgreementDiyContent")
    private String agreementDiyContent;

    @Field("IsForcedConfirmation")
    private Boolean isForcedConfirmation;

    @Field("IsDefultChecked")
    private Boolean isDefultChecked;

    @Field("PrivacyAgreementName")
    private String privacyAgreementName;

    @Field("PrivacyAgreementContent")
    private String privacyAgreementContent;

    @Field("IsPrivacy")
    private Boolean isPrivacy;

    @Field("PrivacyTipsContent")
    private String privacyTipsContent;

    @Field("Status")
    private Integer status;

    @Field("CreatorID")
    private Long creatorID;

    @Field("Creator")
    private String creator;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("UpdatorID")
    private Long updatorID;

    @Field("Updator")
    private String updator;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    // Getters and Setters
    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getAgreementName() {
        return agreementName;
    }

    public void setAgreementName(String agreementName) {
        this.agreementName = agreementName;
    }

    public String getAgreementVersionName() {
        return agreementVersionName;
    }

    public void setAgreementVersionName(String agreementVersionName) {
        this.agreementVersionName = agreementVersionName;
    }

    public Integer getAgreementShowType() {
        return agreementShowType;
    }

    public void setAgreementShowType(Integer agreementShowType) {
        this.agreementShowType = agreementShowType;
    }

    public String getAgreementContent() {
        return agreementContent;
    }

    public void setAgreementContent(String agreementContent) {
        this.agreementContent = agreementContent;
    }

    public Boolean getIsEnable() {
        return isEnable;
    }

    public void setIsEnable(Boolean isEnable) {
        this.isEnable = isEnable;
    }

    public String getAgreementDiyContent() {
        return agreementDiyContent;
    }

    public void setAgreementDiyContent(String agreementDiyContent) {
        this.agreementDiyContent = agreementDiyContent;
    }

    public Boolean getIsForcedConfirmation() {
        return isForcedConfirmation;
    }

    public void setIsForcedConfirmation(Boolean isForcedConfirmation) {
        this.isForcedConfirmation = isForcedConfirmation;
    }

    public Boolean getIsDefultChecked() {
        return isDefultChecked;
    }

    public void setIsDefultChecked(Boolean isDefultChecked) {
        this.isDefultChecked = isDefultChecked;
    }

    public String getPrivacyAgreementName() {
        return privacyAgreementName;
    }

    public void setPrivacyAgreementName(String privacyAgreementName) {
        this.privacyAgreementName = privacyAgreementName;
    }

    public String getPrivacyAgreementContent() {
        return privacyAgreementContent;
    }

    public void setPrivacyAgreementContent(String privacyAgreementContent) {
        this.privacyAgreementContent = privacyAgreementContent;
    }

    public Boolean getIsPrivacy() {
        return isPrivacy;
    }

    public void setIsPrivacy(Boolean isPrivacy) {
        this.isPrivacy = isPrivacy;
    }

    public String getPrivacyTipsContent() {
        return privacyTipsContent;
    }

    public void setPrivacyTipsContent(String privacyTipsContent) {
        this.privacyTipsContent = privacyTipsContent;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getCreatorID() {
        return creatorID;
    }

    public void setCreatorID(Long creatorID) {
        this.creatorID = creatorID;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdatorID() {
        return updatorID;
    }

    public void setUpdatorID(Long updatorID) {
        this.updatorID = updatorID;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
