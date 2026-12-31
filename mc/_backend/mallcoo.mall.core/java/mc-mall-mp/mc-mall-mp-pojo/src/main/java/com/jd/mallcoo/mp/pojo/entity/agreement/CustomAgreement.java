package com.jd.mallcoo.mp.pojo.entity.agreement;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 自定义协议
 * 对应 .NET: Mc.ClientUser.Entity.CustomAgreement
 */
@Document(collection = "CustomAgreement")
public class CustomAgreement implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    @Field("AgreementVersionID")
    private Long agreementVersionID;

    @Field("AgreementName")
    private String agreementName;

    @Field("AgreementContent")
    private String agreementContent;

    @Field("TipsCopywritingPrefix")
    private String tipsCopywritingPrefix;

    @Field("IsAgreementContent")
    private Boolean isAgreementContent;

    @Field("IsForcedConfirmation")
    private Boolean isForcedConfirmation;

    @Field("IsDefultChecked")
    private Boolean isDefultChecked;

    @Field("IsPrivacy")
    private Boolean isPrivacy;

    @Field("Weight")
    private Integer weight;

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

    public Long getAgreementVersionID() {
        return agreementVersionID;
    }

    public void setAgreementVersionID(Long agreementVersionID) {
        this.agreementVersionID = agreementVersionID;
    }

    public String getAgreementName() {
        return agreementName;
    }

    public void setAgreementName(String agreementName) {
        this.agreementName = agreementName;
    }

    public String getAgreementContent() {
        return agreementContent;
    }

    public void setAgreementContent(String agreementContent) {
        this.agreementContent = agreementContent;
    }

    public String getTipsCopywritingPrefix() {
        return tipsCopywritingPrefix;
    }

    public void setTipsCopywritingPrefix(String tipsCopywritingPrefix) {
        this.tipsCopywritingPrefix = tipsCopywritingPrefix;
    }

    public Boolean getIsAgreementContent() {
        return isAgreementContent;
    }

    public void setIsAgreementContent(Boolean isAgreementContent) {
        this.isAgreementContent = isAgreementContent;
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

    public Integer getWeight() {
        return weight;
    }

    public void setWeight(Integer weight) {
        this.weight = weight;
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
