package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 捐赠证书
 * @author liuxiaoqing45
 * @date 2022-08-12
 */
@Document(collection = "DonationCertificate")
public class DonationCertificate extends BaseIDEntity {
    /**
     * 证书类型
     * 0:捐赠证书
     * 1：活动证书
     */
    @Field(value = "Type")
    private Integer type;
    /**
     * 用户昵称
     */
    @Field(value = "NickName")
    private String nickName;
    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 项目id
     */
    @Field(value = "ProjectId")
    private long projectId;
    /**
     * 项目id
     */
    @Field(value = "ProjectName")
    private String projectName;

    /**
     * 积分
     */
    @Field(value = "Integral")
    private long integral;
    /**
     * 证书
     */
    @Field(value = "Certificate")
    private String certificate;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public String getCertificate() {
        return certificate;
    }

    public void setCertificate(String certificate) {
        this.certificate = certificate;
    }
}
