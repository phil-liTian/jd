package com.jd.mallcoo.mp.pojo.entity.agreement;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户协议确认
 * 对应 .NET: Mc.ClientUser.Entity.UserAgreementConfirmation
 */
@Document(collection = "UserAgreementConfirmation")
public class UserAgreementConfirmation implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    @Field("UserID")
    private Long userID;

    @Field("UserAgreementID")
    private Long userAgreementID;

    @Field("AgreementType")
    private Integer agreementType;

    @Field("CustomAgreementIDList")
    private List<Long> customAgreementIDList;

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

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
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

    public Integer getAgreementType() {
        return agreementType;
    }

    public void setAgreementType(Integer agreementType) {
        this.agreementType = agreementType;
    }

    public List<Long> getCustomAgreementIDList() {
        return customAgreementIDList;
    }

    public void setCustomAgreementIDList(List<Long> customAgreementIDList) {
        this.customAgreementIDList = customAgreementIDList;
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
