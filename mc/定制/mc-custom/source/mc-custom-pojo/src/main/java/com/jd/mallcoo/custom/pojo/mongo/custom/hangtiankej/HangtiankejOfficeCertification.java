package com.jd.mallcoo.custom.pojo.mongo.custom.hangtiankej;

import java.time.LocalDateTime;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;

/**
 * 航天科技-写字楼认证记录
 * @author JoyCode
 * @date 2025-03-10
 */
@Document(collection = "HangtiankejOfficeCertification")
public class HangtiankejOfficeCertification extends BaseMallIdEntity {

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userId;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 用户姓名
     */
    @Field("UserName")
    private String userName;

    /**
     * 认证状态
     * 0:待审核
     * 2:已通过
     * 3:已拒绝
     */
    @Field("Status")
    private Integer status;

    /**
     * 申请时间
     */
    @Field("ApplyTime")
    private LocalDateTime applyTime;

    /**
     * 审核时间
     */
    @Field("AuditTime")
    private LocalDateTime auditTime;

    /**
     * 审核结果
     * 0:通过
     * 1:拒绝
     */
    @Field("AuditResult")
    private Integer auditResult;

    /**
     * 审核备注
     */
    @Field("AuditRemark")
    private String auditRemark;

    /**
     * 审核人ID
     */
    @Field("AuditorID")
    private Long auditorId;

    /**
     * 审核人姓名
     */
    @Field("Auditor")
    private String auditor;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public Integer getAuditResult() {
        return auditResult;
    }

    public void setAuditResult(Integer auditResult) {
        this.auditResult = auditResult;
    }

    public String getAuditRemark() {
        return auditRemark;
    }

    public void setAuditRemark(String auditRemark) {
        this.auditRemark = auditRemark;
    }

    public Long getAuditorId() {
        return auditorId;
    }

    public void setAuditorId(Long auditorId) {
        this.auditorId = auditorId;
    }

    public String getAuditor() {
        return auditor;
    }

    public void setAuditor(String auditor) {
        this.auditor = auditor;
    }
}