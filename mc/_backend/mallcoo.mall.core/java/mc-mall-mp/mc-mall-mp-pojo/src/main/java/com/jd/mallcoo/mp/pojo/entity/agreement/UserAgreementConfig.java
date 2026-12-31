package com.jd.mallcoo.mp.pojo.entity.agreement;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用户协议配置
 * 对应 .NET: Mc.ClientUser.Entity.UserAgreementConfig
 */
@Document(collection = "UserAgreementConfig")
public class UserAgreementConfig implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    @Field("IsOpenUserAgreement")
    private Boolean isOpenUserAgreement;

    @Field("IsUseGroupUserAgreement")
    private Boolean isUseGroupUserAgreement;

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

    public Boolean getIsOpenUserAgreement() {
        return isOpenUserAgreement;
    }

    public void setIsOpenUserAgreement(Boolean isOpenUserAgreement) {
        this.isOpenUserAgreement = isOpenUserAgreement;
    }

    public Boolean getIsUseGroupUserAgreement() {
        return isUseGroupUserAgreement;
    }

    public void setIsUseGroupUserAgreement(Boolean isUseGroupUserAgreement) {
        this.isUseGroupUserAgreement = isUseGroupUserAgreement;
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
