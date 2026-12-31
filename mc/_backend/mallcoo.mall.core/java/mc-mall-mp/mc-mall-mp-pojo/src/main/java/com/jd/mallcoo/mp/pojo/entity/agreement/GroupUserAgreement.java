package com.jd.mallcoo.mp.pojo.entity.agreement;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 集团用户协议
 * 对应 .NET: Mc.ClientUser.Entity.GroupUserAgreement
 */
@Document(collection = "GroupUserAgreement")
public class GroupUserAgreement implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("GroupID")
    private Long groupId;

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

    @Field("IsPrivacy")
    private Boolean isPrivacy;

    @Field("PrivacyAgreementName")
    private String privacyAgreementName;

    @Field("PrivacyAgreementContent")
    private String privacyAgreementContent;

    @Field("Status")
    private Integer status;

    @Field("CreatorID")
    private Long creatorId;

    @Field("Creator")
    private String creator;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("UpdatorID")
    private Long updatorId;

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

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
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

    public Boolean getIsPrivacy() {
        return isPrivacy;
    }

    public void setIsPrivacy(Boolean isPrivacy) {
        this.isPrivacy = isPrivacy;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(Long creatorId) {
        this.creatorId = creatorId;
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

    public Long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(Long updatorId) {
        this.updatorId = updatorId;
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
