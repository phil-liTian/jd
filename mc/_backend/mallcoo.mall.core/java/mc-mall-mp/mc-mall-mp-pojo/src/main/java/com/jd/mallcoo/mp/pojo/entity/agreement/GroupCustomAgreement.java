package com.jd.mallcoo.mp.pojo.entity.agreement;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 集团自定义协议
 */
@Document(collection = "GroupCustomAgreement")
public class GroupCustomAgreement implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("GroupID")
    private Long groupId;

    @Field("AgreementVersionID")
    private Long agreementVersionId;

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

    @Field("Title")
    private String title;

    @Field("Content")
    private String content;

    @Field("Status")
    private Integer status;

    @Field("CreatorID")
    private Long creatorId;

    @Field("Creator")
    private String creator;

    @Field("UpdatorID")
    private Long updatorId;

    @Field("Updator")
    private String updator;

    @Field("CreateTime")
    private LocalDateTime createTime;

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

    public Long getAgreementVersionId() {
        return agreementVersionId;
    }

    public void setAgreementVersionId(Long agreementVersionId) {
        this.agreementVersionId = agreementVersionId;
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

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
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

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
