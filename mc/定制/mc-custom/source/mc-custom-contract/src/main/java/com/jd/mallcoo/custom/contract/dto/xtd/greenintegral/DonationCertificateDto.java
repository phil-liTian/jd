package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
public class DonationCertificateDto {
    /**
     * 用户昵称
     */
    @JsonProperty(value = "NickName")
    private String nickName;
    /**
     * 用户id
     */
    @JsonProperty(value = "UserId")
    private long userId;
    /**
     * 项目id
     */
    @JsonProperty(value = "ProjectId")
    private long projectId;
    /**
     * 项目id
     */
    @JsonProperty(value = "ProjectName")
    private String projectName;

    /**
     * 积分
     */
    @JsonProperty(value = "Integral")
    private long integral;
    /**
     * 累计人数
     */
    @JsonProperty(value = "Certificate")
    private String certificate;
    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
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

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }
}
