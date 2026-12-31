package com.jd.mallcoo.mp.pojo.entity.agreement;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 集团隐私协议授权历史
 */
@Document(collection = "GroupPrivacyAgreementAuthHistory")
public class GroupPrivacyAgreementAuthHistory implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("GroupID")
    private Long groupID;

    @Field("UserID")
    private Long userID;

    @Field("UserAgreementID")
    private Long userAgreementID;

    @Field("LightUserID")
    private String lightUserID;

    @Field("DataSource")
    private Integer dataSource;

    @Field("CreateTime")
    private LocalDateTime createTime;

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

    public String getLightUserID() {
        return lightUserID;
    }

    public void setLightUserID(String lightUserID) {
        this.lightUserID = lightUserID;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
