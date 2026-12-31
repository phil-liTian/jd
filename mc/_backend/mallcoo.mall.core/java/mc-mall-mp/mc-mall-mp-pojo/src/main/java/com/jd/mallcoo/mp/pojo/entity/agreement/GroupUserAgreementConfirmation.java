package com.jd.mallcoo.mp.pojo.entity.agreement;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 集团用户协议确认
 */
@Document(collection = "GroupUserAgreementConfirmation")
public class GroupUserAgreementConfirmation implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("GroupID")
    private Long groupID;

    @Field("UserID")
    private Long userID;

    @Field("UserAgreementID")
    private Long userAgreementID;

    @Field("CustomAgreementIDList")
    private List<Long> customAgreementIDList;

    @Field("AgreementType")
    private Integer agreementType;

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

    public Long getGroupID() {
        return groupID;
    }

    public void setGroupID(Long groupID) {
        this.groupID = groupID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public Long getUserAgreementID() {
        return userAgreementID;
    }

    public void setUserAgreementID(Long userAgreementID) {
        this.userAgreementID = userAgreementID;
    }

    public List<Long> getCustomAgreementIDList() {
        return customAgreementIDList;
    }

    public void setCustomAgreementIDList(List<Long> customAgreementIDList) {
        this.customAgreementIDList = customAgreementIDList;
    }

    public Integer getAgreementType() {
        return agreementType;
    }

    public void setAgreementType(Integer agreementType) {
        this.agreementType = agreementType;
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
