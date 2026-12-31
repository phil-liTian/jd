package com.jd.mallcoo.custom.pojo.mongo.custom.henglong;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员变更历史记录
 */
@Document(collection = "HLMembershipChangeHistory")
public class HLMembershipChangeHistory extends BaseIDEntity {


    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 申请Id
     */
    @Field(value = "ApplyId")
    private String applyId;

    /**
     * 申请时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @Field(value = "ApplyTime")
    private String applyTime;

    /**
     * 审核状态（状态  1待审批 2审批通过 3已驳回 4 无需审批）
     */
    @Field(value = "AuditStatus")
    private Integer auditStatus;

    /**
     * 执行状态（0：待执行  100：执行中  200：执行成功 300：执行失败）
     */
    @Field(value = "ExecuteStatus")
    private Integer executeStatus;

    /**
     * 执行时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @Field(value = "ExecuteTime")
    private String executeTime;

    /**
     * 变更前商场编号
     */
    @Field(value = "MallCode")
    private String mallCode;

    /**
     * 变更前商场名称
     */
    @Field(value = "MallName")
    private String mallName;

    /**
     * 变更后商场ID
     */
    @Field(value = "TargetMallId")
    private Long targetMallId;

    /**
     * 变更后商场编号
     */
    @Field(value = "TargetMallCode")
    private String targetMallCode;

    /**
     * 变更后商场名称
     */
    @Field(value = "TargetMallName")
    private String targetMallName;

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

    public String getApplyId() {
        return applyId;
    }

    public void setApplyId(String applyId) {
        this.applyId = applyId;
    }

    public String getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(String applyTime) {
        this.applyTime = applyTime;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public Integer getExecuteStatus() {
        return executeStatus;
    }

    public void setExecuteStatus(Integer executeStatus) {
        this.executeStatus = executeStatus;
    }

    public String getExecuteTime() {
        return executeTime;
    }

    public void setExecuteTime(String executeTime) {
        this.executeTime = executeTime;
    }

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getTargetMallId() {
        return targetMallId;
    }

    public void setTargetMallId(Long targetMallId) {
        this.targetMallId = targetMallId;
    }

    public String getTargetMallCode() {
        return targetMallCode;
    }

    public void setTargetMallCode(String targetMallCode) {
        this.targetMallCode = targetMallCode;
    }

    public String getTargetMallName() {
        return targetMallName;
    }

    public void setTargetMallName(String targetMallName) {
        this.targetMallName = targetMallName;
    }
}